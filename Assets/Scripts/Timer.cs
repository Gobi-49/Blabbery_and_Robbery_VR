using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float time = 5 * 60;
    private TMP_Text timerText;

    public Action timerFinished;

    void Start()
    {
        if (time == 0)
        {
            Debug.Log("No time set yet");
        }
        timerText = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if (time <= 0)
        {
            time = 0;
            timerFinished?.Invoke();
            enabled = false; // Stop updating once the timer is finished
        }
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time - minutes * 60);
        timerText.text = $"Time remaining:\n{minutes}:{seconds}";
    }
}
