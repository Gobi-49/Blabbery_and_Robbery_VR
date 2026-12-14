using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Redă în Morse cifrele unui cod. Butonul "Button_01" redă prima cifră din cod,
/// "Button_02" a doua și tot așa. PlayWholeCode() redă tot codul, cifră cu cifră.
/// </summary>
public class PlayAudioMorse : MonoBehaviour
{
    [SerializeField] private AudioSource m_Source;

    [Header("Morse Code")]
    [SerializeField] private int[] code = { 1, 2, 3, 4 };

    [Header("0-9 Morse Sound")]
    [SerializeField] private AudioClip morse0;
    [SerializeField] private AudioClip morse1;
    [SerializeField] private AudioClip morse2;
    [SerializeField] private AudioClip morse3;
    [SerializeField] private AudioClip morse4;
    [SerializeField] private AudioClip morse5;
    [SerializeField] private AudioClip morse6;
    [SerializeField] private AudioClip morse7;
    [SerializeField] private AudioClip morse8;
    [SerializeField] private AudioClip morse9;

    private AudioClip[] morseClips;
    private Coroutine playingCode;

    private void Awake()
    {
        morseClips = new[] { morse0, morse1, morse2, morse3, morse4, morse5, morse6, morse7, morse8, morse9 };
    }

    public void PlayAudioButton(Button button)
    {
        string buttonName = button.gameObject.name;
        Debug.Log("Button " + buttonName + " pressed.");

        switch (buttonName)
        {
            case "Button_01": PlayCodeDigit(0); break;
            case "Button_02": PlayCodeDigit(1); break;
            case "Button_03": PlayCodeDigit(2); break;
            case "Button_04": PlayCodeDigit(3); break;
            default: break;
        }
    }

    private void PlayCodeDigit(int position)
    {
        m_Source.Stop();
        m_Source.clip = morseClips[code[position]];
        m_Source.Play();
    }
}