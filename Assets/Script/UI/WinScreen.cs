using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text timerT;
    [SerializeField] private TMP_Text hitT;
    [SerializeField] private TMP_Text killedT;
    [SerializeField] private TMP_Text boughtT;

    [SerializeField] private float numberRunDuration;

    private double timey = 0;
    private float hit = 0;
    private float kill = 0;
    private float bought = 0;

    void OnEnable()
    {
        timey = 0;
        hit = 0;
        kill = 0;
        bought = 0;
        hitT.text = GameState.HitCount.ToString();
        killedT.text = GameState.EnemyKilled.ToString();
        boughtT.text = GameState.UpgradeBought.ToString();

        StartCoroutine(RunningNumber());
    }

    void OnDisable()
    {
    }

    private IEnumerator RunningNumber()
    {
        yield return new WaitForSeconds(0.5f);
        float timeLeft = numberRunDuration;
        while (timeLeft > 0)
        {
            timey = Mathf.MoveTowards((float)timey, (float)GameState.elapsedTime, numberRunDuration * Time.deltaTime);
            hit = Mathf.MoveTowards(hit, GameState.HitCount, numberRunDuration * Time.deltaTime);
            kill = Mathf.MoveTowards(kill, GameState.EnemyKilled, numberRunDuration * Time.deltaTime);
            bought = Mathf.MoveTowards(bought, GameState.UpgradeBought, numberRunDuration * Time.deltaTime);
            timeLeft -= Time.deltaTime;
            DisplayUI();
            yield return null;
        }
        timey = GameState.elapsedTime;
        DisplayUI();
    }

    private void DisplayUI()
    {
        if (timey < 0) timey = 0;

        int hours = (int)(timey / 3600);
        int minutes = (int)(timey % 3600 / 60);
        int seconds = (int)(timey % 60);
        int milliseconds = (int)(timey * 1000 % 1000);

        timerT.text = string.Format("{0:00}:{1:00}:{2:00}.{3:03}", hours, minutes, seconds, milliseconds);
    }

    public void ResetButton()
    {
        SceneManager.LoadScene("Game");
        GameState.Clear();
    }

    public void Exit()
    {
        Application.Quit();
    }
}