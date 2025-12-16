using System;
using TMPro;
using UnityEngine;

public class CodeManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text codeField;

    [Header("Settings")]
    [SerializeField] private string placeholder = "Insert code...";
    [SerializeField] private int maxLength = 6;

    private string code = "";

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

    public string GetCode() => code;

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
