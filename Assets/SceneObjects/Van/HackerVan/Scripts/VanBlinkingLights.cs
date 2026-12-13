using UnityEngine;

/// <summary>
/// Aprinde și stinge aleator becurile (LED-uri, antene). Dacă lista e goală,
/// ia automat toate Renderer-ele din copiii obiectului.
/// </summary>
public class VanBlinkingLights : MonoBehaviour
{
    [SerializeField] private Renderer[] lights;
    [Tooltip("Cât stă un bec într-o stare, în secunde (minim, maxim).")]
    [SerializeField] private Vector2 interval = new Vector2(0.15f, 1.2f);
    [Range(0f, 1f)]
    [Tooltip("Șansa ca becul să fie aprins după fiecare schimbare.")]
    [SerializeField] private float onChance = 0.7f;

    private float[] nextSwitch;

    private void Start()
    {
        if (lights == null || lights.Length == 0)
            lights = GetComponentsInChildren<Renderer>(true);

        nextSwitch = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
            nextSwitch[i] = Time.time + Random.Range(0f, interval.y);
    }

    private void Update()
    {
        float now = Time.time;
        for (int i = 0; i < lights.Length; i++)
        {
            if (now < nextSwitch[i] || lights[i] == null) continue;
            lights[i].enabled = Random.value < onChance;
            nextSwitch[i] = now + Random.Range(interval.x, interval.y);
        }
    }
}
