using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Ecranul de pe masa din duba. La pornire se leaga singur de CodeManager-ul din scena:
/// afiseaza codul tastat si timpul ramas, iar tastele lui trimit cifrele catre CodeManager.
/// Daca scena nu are CodeManager, merge singur, cu usile din "Fallback Doors".
/// </summary>
public class VanCodeTerminal : MonoBehaviour
{
    [Header("Legături din scenă (rămân goale = se găsesc automat)")]
    [Tooltip("CodeManager-ul din DesktopUI. Gol = se caută automat la pornire.")]
    [SerializeField] private CodeManager codeManager;
    [Tooltip("Camera care dă click pe ecran. Gol = camera de pe DesktopUI, altfel Camera.main.")]
    [SerializeField] private Camera eventCamera;

    [Header("Elementele ecranului (deja legate în prefab)")]
    [SerializeField] private Canvas screenCanvas;
    [SerializeField] private TMP_Text codeText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject timeUpPanel;

    [Header("Jucătorul de pe desktop stă în dubă (opțional)")]
    [Tooltip("Bifat = la pornire, camera de desktop se mută la DesktopCameraPoint, în fața ecranului, iar vechiul UI de desktop se ascunde (timer-ul merge în continuare).")]
    [SerializeField] private bool moveDesktopCameraHere = false;
    [SerializeField] private Transform desktopCameraPoint;

    [Header("Privit stânga-dreapta (doar cu camera mutată în dubă)")]
    [Tooltip("A/D sau săgețile stânga/dreapta rotesc camera; la fel și tragerea cu mouse-ul ținând click dreapta.")]
    [SerializeField] private bool allowLookAround = true;
    [Tooltip("Cât se poate roti camera în fiecare parte față de ecran, în grade.")]
    [Range(0f, 180f)]
    [SerializeField] private float maxLookAngle = 80f;
    [Tooltip("Viteza de rotire cu tastele, în grade pe secundă.")]
    [SerializeField] private float keyTurnSpeed = 90f;
    [Tooltip("Grade de rotire pentru fiecare pixel tras cu click dreapta apăsat.")]
    [SerializeField] private float mouseDragSensitivity = 0.2f;

    [Header("Zoom cu rotița mouse-ului (doar cu camera mutată în dubă)")]
    [SerializeField] private bool allowZoom = true;
    [Tooltip("Field of View-ul la zoom maxim (mai mic = mai aproape). Zoom-ul minim e Field of View-ul normal al camerei.")]
    [Range(5f, 60f)]
    [SerializeField] private float minFieldOfView = 25f;
    [Tooltip("Cu câte grade se schimbă Field of View-ul la fiecare pas de rotiță.")]
    [SerializeField] private float zoomStep = 5f;
    [Tooltip("Cât de repede ajunge camera la zoom-ul dorit (mai mare = mai rapid).")]
    [SerializeField] private float zoomSmoothing = 10f;

    [Header("Doar dacă scena nu are CodeManager")]
    [SerializeField] private string placeholder = "Insert code...";
    [SerializeField] private int maxLength = 6;
    [SerializeField] private Door[] fallbackDoors;

    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly FieldInfo CodeFieldInfo = typeof(CodeManager).GetField("codeField", Private);
    private static readonly FieldInfo CodeInfo = typeof(CodeManager).GetField("code", Private);
    private static readonly FieldInfo DoorsInfo = typeof(CodeManager).GetField("doors", Private);

    private static readonly Color GrantedColor = new Color(0.35f, 1f, 0.45f);
    private static readonly Color DeniedColor = new Color(1f, 0.3f, 0.25f);
    private static readonly Color WarningColor = new Color(1f, 0.25f, 0.2f);

    private TMP_Text sourceCodeText;
    private Timer timer;
    private string localCode = "";
    private string statusMessage = "";
    private float statusUntil;
    private bool timeUp;
    private Color statusDefaultColor = Color.green;
    private Color timerDefaultColor = Color.white;

    private Transform lookCamera;
    private float lookYaw;
    private Vector2 lastMousePosition;
    private bool dragging;

    private Camera zoomCamera;
    private float defaultFieldOfView;
    private float targetFieldOfView;

    private void Awake()
    {
        if (codeManager == null)
            codeManager = FindAnyObjectByType<CodeManager>(FindObjectsInactive.Include);

        if (codeManager != null)
        {
            if (CodeFieldInfo != null) sourceCodeText = CodeFieldInfo.GetValue(codeManager) as TMP_Text;
            timer = codeManager.timer;
        }
        if (timer == null)
            timer = FindAnyObjectByType<Timer>(FindObjectsInactive.Include);

        if (statusText != null) statusDefaultColor = statusText.color;
        if (timerText != null) timerDefaultColor = timerText.color;
    }

    private void OnEnable()
    {
        if (timer != null) timer.timerFinished += OnTimeUp;
    }

    private void OnDisable()
    {
        if (timer != null) timer.timerFinished -= OnTimeUp;
    }

    private void Start()
    {
        Camera desktopCamera = FindDesktopCamera();
        if (eventCamera == null) eventCamera = desktopCamera != null ? desktopCamera : Camera.main;
        if (screenCanvas != null) screenCanvas.worldCamera = eventCamera;

        if (moveDesktopCameraHere) MoveDesktopCameraIntoVan(desktopCamera);

        if (mainPanel != null) mainPanel.SetActive(true);
        if (timeUpPanel != null) timeUpPanel.SetActive(false);

        if (codeManager == null)
            Debug.Log("[VanCodeTerminal] Nu există CodeManager în scenă: ecranul merge singur, cu Fallback Doors.", this);

        Refresh();
    }

    private void Update()
    {
        Refresh();
        UpdateLook();
        UpdateZoom();
    }

    // ---------- Butoanele de pe ecran ----------

    public void PressDigit(string digit)
    {
        if (timeUp) return;
        if (codeManager != null)
        {
            codeManager.InsertDigit(digit);
            return;
        }
        if (localCode.Length >= maxLength) return;
        if (digit.Length != 1 || digit[0] < '0' || digit[0] > '9') return;
        localCode += digit;
    }

    public void DeleteLast()
    {
        if (timeUp) return;
        if (codeManager != null)
        {
            codeManager.DeleteLast();
            return;
        }
        if (localCode.Length > 0) localCode = localCode.Substring(0, localCode.Length - 1);
    }

    public void Hack()
    {
        if (timeUp) return;

        string code;
        Door[] doors;
        if (codeManager != null)
        {
            code = CodeInfo != null ? CodeInfo.GetValue(codeManager) as string : null;
            doors = DoorsInfo != null ? DoorsInfo.GetValue(codeManager) as Door[] : null;
        }
        else
        {
            code = localCode;
            doors = fallbackDoors;
        }

        Door match = FindDoor(code, doors);

        if (codeManager != null)
        {
            codeManager.TryCode();
        }
        else
        {
            if (match != null) match.OpenDoor();
            localCode = "";
        }

        if (match != null) ShowStatus("> ACCESS GRANTED - door unlocked", GrantedColor);
        else ShowStatus("> ACCESS DENIED", DeniedColor);
    }

    public void PlayAgain()
    {
        if (codeManager != null) codeManager.RestartGame();
        else SceneManager.LoadScene("MainMenu");
    }

    // ---------- Intern ----------

    private static Door FindDoor(string code, Door[] doors)
    {
        if (code == null || doors == null) return null;
        foreach (Door door in doors)
        {
            if (door != null && door.doorPassword == code) return door;
        }
        return null;
    }

    private void OnTimeUp()
    {
        timeUp = true;
        if (mainPanel != null) mainPanel.SetActive(false);
        if (timeUpPanel != null) timeUpPanel.SetActive(true);
    }

    private void ShowStatus(string message, Color color)
    {
        statusMessage = message;
        statusUntil = Time.time + 2.5f;
        if (statusText != null) statusText.color = color;
    }

    private void Refresh()
    {
        if (codeText != null)
        {
            string shown;
            if (sourceCodeText != null) shown = sourceCodeText.text;
            else shown = string.IsNullOrEmpty(localCode) ? placeholder : localCode;
            if (codeText.text != shown) codeText.text = shown;
        }

        if (timerText != null)
        {
            string shown = "--:--";
            Color color = timerDefaultColor;
            if (timer != null)
            {
                float t = Mathf.Max(0f, timer.time);
                int minutes = Mathf.FloorToInt(t / 60f);
                int seconds = Mathf.FloorToInt(t - minutes * 60);
                shown = $"{minutes:00}:{seconds:00}";
                if (t <= 30f && Mathf.Repeat(Time.time, 1f) < 0.5f) color = WarningColor;
            }
            if (timerText.text != shown) timerText.text = shown;
            if (timerText.color != color) timerText.color = color;
        }

        if (statusText != null)
        {
            string shown;
            if (Time.time < statusUntil)
            {
                shown = statusMessage;
            }
            else
            {
                if (statusText.color != statusDefaultColor) statusText.color = statusDefaultColor;
                string cursor = Mathf.Repeat(Time.time, 1f) < 0.5f ? "_" : " ";
                shown = (codeManager != null ? "> LINK OK - waiting for code" : "> OFFLINE MODE") + cursor;
            }
            if (statusText.text != shown) statusText.text = shown;
        }
    }

    // ---------- Privit stânga-dreapta ----------

    private void UpdateLook()
    {
        if (!allowLookAround || lookCamera == null) return;

        float delta = ReadLookInput();
        if (delta == 0f) return;

        // Cu zoom, camera se rotește mai fin, ca să nu „sară” imaginea.
        if (zoomCamera != null && defaultFieldOfView > 0f) delta *= zoomCamera.fieldOfView / defaultFieldOfView;

        lookYaw = Mathf.Clamp(lookYaw + delta, -maxLookAngle, maxLookAngle);
        lookCamera.localRotation = Quaternion.Euler(0f, lookYaw, 0f);
    }

    private float ReadLookInput()
    {
        float keys = 0f;
        bool rightButtonHeld;
        Vector2 mousePosition;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) keys -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) keys += 1f;
        }
        Mouse mouse = Mouse.current;
        rightButtonHeld = mouse != null && mouse.rightButton.isPressed;
        mousePosition = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
#else
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) keys -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) keys += 1f;
        rightButtonHeld = Input.GetMouseButton(1);
        mousePosition = Input.mousePosition;
#endif

        float drag = 0f;
        if (rightButtonHeld)
        {
            if (dragging) drag = (mousePosition.x - lastMousePosition.x) * mouseDragSensitivity;
            dragging = true;
        }
        else
        {
            dragging = false;
        }
        lastMousePosition = mousePosition;

        return keys * keyTurnSpeed * Time.deltaTime + drag;
    }

    // ---------- Zoom cu rotița ----------

    private void UpdateZoom()
    {
        if (!allowZoom || zoomCamera == null) return;

        float scroll = ReadScrollSteps();
        if (scroll != 0f)
        {
            float closest = Mathf.Min(minFieldOfView, defaultFieldOfView);
            targetFieldOfView = Mathf.Clamp(targetFieldOfView - scroll * zoomStep, closest, defaultFieldOfView);
        }

        float blend = 1f - Mathf.Exp(-zoomSmoothing * Time.deltaTime);
        zoomCamera.fieldOfView = Mathf.Lerp(zoomCamera.fieldOfView, targetFieldOfView, blend);
    }

    // +1 = rotița în față (zoom in), -1 = rotița în spate (zoom out), 0 = nimic.
    private static float ReadScrollSteps()
    {
#if ENABLE_INPUT_SYSTEM
        Mouse mouse = Mouse.current;
        float y = mouse != null ? mouse.scroll.ReadValue().y : 0f;
#else
        float y = Input.mouseScrollDelta.y;
#endif
        if (y > 0f) return 1f;
        if (y < 0f) return -1f;
        return 0f;
    }

    private Camera FindDesktopCamera()
    {
        Canvas desktopCanvas = FindDesktopCanvas();
        if (desktopCanvas == null || desktopCanvas.renderMode == RenderMode.ScreenSpaceOverlay) return null;
        return desktopCanvas.worldCamera;
    }

    private Canvas FindDesktopCanvas()
    {
        if (codeManager == null) return null;
        Canvas canvas = codeManager.GetComponentInParent<Canvas>(true);
        return canvas != null ? canvas.rootCanvas : null;
    }

    private void MoveDesktopCameraIntoVan(Camera desktopCamera)
    {
        if (desktopCamera == null || desktopCameraPoint == null)
        {
            Debug.LogWarning("[VanCodeTerminal] Nu am găsit camera de desktop sau DesktopCameraPoint; camera rămâne unde era.", this);
            return;
        }

        Transform camTransform = desktopCamera.transform;
        camTransform.SetParent(desktopCameraPoint, false);
        camTransform.localPosition = Vector3.zero;
        camTransform.localRotation = Quaternion.identity;
        desktopCamera.nearClipPlane = Mathf.Min(desktopCamera.nearClipPlane, 0.05f);

        // Camera de desktop vedea doar layer-ul DesktopUI; acum trebuie să vadă și duba.
        int mask = 1 << gameObject.layer;
        if (screenCanvas != null) mask |= 1 << screenCanvas.gameObject.layer;
        desktopCamera.cullingMask |= mask | (1 << 0);

        // Vechiul UI rămâne activ (timer-ul și CodeManager-ul merg), dar nu se mai vede și nu mai primește click-uri.
        Canvas desktopCanvas = FindDesktopCanvas();
        if (desktopCanvas != null)
        {
            desktopCanvas.enabled = false;
            GraphicRaycaster raycaster = desktopCanvas.GetComponent<GraphicRaycaster>();
            if (raycaster != null) raycaster.enabled = false;
        }

        if (screenCanvas != null) screenCanvas.worldCamera = desktopCamera;
        eventCamera = desktopCamera;

        // De aici încolo camera se poate roti stânga-dreapta (vezi UpdateLook).
        lookCamera = camTransform;
        lookYaw = 0f;

        // Și zoom cu rotița mouse-ului (vezi UpdateZoom).
        zoomCamera = desktopCamera;
        defaultFieldOfView = desktopCamera.fieldOfView;
        targetFieldOfView = defaultFieldOfView;
    }
}