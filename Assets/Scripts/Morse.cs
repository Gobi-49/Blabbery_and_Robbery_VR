using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Morse : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI morseCodeText;
    [SerializeField] GameObject seifDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        morseCodeText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PressButton(Button button)
    {
        morseCodeText.text = morseCodeText.text + button.GetComponentInChildren<TextMeshProUGUI>().text;

        if (morseCodeText.text.Length == 4)
        {
            if (morseCodeText.text == "1234")
            {
                OpenSeifDoor();
            }
            else
            {
                morseCodeText.text = "";
            }
        }
    }

    private void OpenSeifDoor()
    {
        seifDoor.transform.localPosition = new Vector3(-0.283f, 0.1f, 0.14f);
    }
}
