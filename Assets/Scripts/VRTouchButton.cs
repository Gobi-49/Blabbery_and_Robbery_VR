using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valve.VR.InteractionSystem;

/// <summary>
/// Apasă butonul de UI când mâna din VR îl atinge (fără trăgaci).
/// Pune-l pe același obiect cu Button, alături de un BoxCollider.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class VRTouchButton : MonoBehaviour
{
    [Tooltip("Timp minim între două apăsări, ca să nu se apese de mai multe ori la o singură atingere.")]
    [SerializeField] private float cooldown = 0.5f;

    [Tooltip("Vibrația controller-ului la apăsare, în microsecunde (0 = fără vibrație).")]
    [SerializeField] private ushort hapticMicroseconds = 1500;

    private Button button;
    private float lastPressTime = -10f;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    // SteamVR trimite mesajul ăsta când mâna începe să atingă collider-ul butonului.
    private void OnHandHoverBegin(Hand hand)
    {
        if (button == null || !button.IsInteractable()) return;
        if (Time.time - lastPressTime < cooldown) return;
        lastPressTime = Time.time;

        // "Submit" apasă butonul ca un click: rulează OnClick și arată culoarea de apăsat.
        ExecuteEvents.Execute(gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);

        if (hapticMicroseconds > 0) hand.TriggerHapticPulse(hapticMicroseconds);
    }
}
