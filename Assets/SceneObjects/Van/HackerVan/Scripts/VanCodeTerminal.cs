using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
    }
}
