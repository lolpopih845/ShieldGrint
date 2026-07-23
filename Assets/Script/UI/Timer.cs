using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    private bool isRunning = true;

    void Start()
    {
        StartTimer();
    }

    void Update()
    {
        if (!isRunning || GameState.GameEnd) return;

        GameState.elapsedTime += Time.unscaledDeltaTime;
        DisplayTime(GameState.elapsedTime);
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        GameState.elapsedTime = 0.0;
        DisplayTime(GameState.elapsedTime);
    }

    private void DisplayTime(double timeToDisplay)
    {
        if (timeToDisplay < 0) timeToDisplay = 0;

        int hours = (int)(timeToDisplay / 3600);
        int minutes = (int)(timeToDisplay % 3600 / 60);
        int seconds = (int)(timeToDisplay % 60);
        int milliseconds = (int)(timeToDisplay * 1000 % 1000);

        timerText.text = string.Format("{0:00}:{1:00}:{2:00}.{3:03}", hours, minutes, seconds, milliseconds);
    }
}