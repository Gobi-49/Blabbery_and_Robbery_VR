using System;
using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CodeManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text codeField;
    [SerializeField] private GameObject UI;
    [SerializeField] private GameObject playAgainUI;

    [Header("Settings")]
    [SerializeField] private string placeholder = "Insert code...";
    [SerializeField] private int maxLength = 6;

    [Header("Doors")]
    [SerializeField] private Door[] doors;

    private string code = "";

    public Timer timer;

    private void OnEnable()
    {
        timer.timerFinished += DisablePlay;
    }

    private void DisablePlay()
    {
        UI.SetActive(false);
        playAgainUI.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Level");
    }

    private void Start()
    {
        RefreshUI();
    }

    // Call from buttons
    public void InsertDigit(string digit)
    {
        if (code.Length >= maxLength) return;
        if (digit.Length != 1 || digit[0] < '0' || digit[0] > '9') return;

        code += digit;
        RefreshUI();
    }

    public void DeleteLast()
    {
        if (code.Length == 0) return;

        code = code[..^1];
        RefreshUI();
    }

    public void TryCode()
    {
        for (int i = 0; i < doors.Length; i++)
        {
            if (doors[i].doorPassword == code)
            {
                doors[i].OpenDoor();
                break;
            }
        }

        code = "";
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (codeField == null) return;

        if (string.IsNullOrEmpty(code))
        {
            codeField.text = placeholder;
            return;
        }

        codeField.text = code;
    }
}
