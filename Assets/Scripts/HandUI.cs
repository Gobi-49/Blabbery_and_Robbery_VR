using TMPro;
using UnityEngine;

public class HandUI : MonoBehaviour
{
    public Backpack backpack;
    public TMP_Text valueText;

    private void OnEnable()
    {
        backpack.onValueChanged += UpdateValueText;
    }

    private void OnDisable()
    {
        backpack.onValueChanged -= UpdateValueText;
    }

    private void UpdateValueText(int newValue)
    {
        valueText.text = $"Value: \n{newValue}$";
    }
}
