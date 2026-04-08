using UnityEngine;
using TMPro;

public class TimeTracker : MonoBehaviour
{
    public TMP_Text timeText;

    // ⭐ ADD THIS
    public TMP_Text finalTimeText;

    private float elapsedTime = 0f;
    private bool isRunning = true;

    void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimeUI();
    }

    void UpdateTimeUI()
    {
        timeText.text = FormatTime(elapsedTime);
    }

    // ⭐ COMMON FORMAT FUNCTION
    string FormatTime(float time)
    {
        int hours = Mathf.FloorToInt(time / 3600);
        int minutes = Mathf.FloorToInt((time % 3600) / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        return string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    // ⭐ GET FORMATTED TIME
    public string GetFormattedTime()
    {
        return FormatTime(elapsedTime);
    }
}