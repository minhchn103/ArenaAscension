using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool GameEnded;

    public PlayerHealth player1;
    public PlayerHealth player2;

    public TMP_Text timerText;
    public TMP_Text winnerText;

    private float matchTime = 30f;
    private float damageTimer;

    void Start()
    {
        GameEnded = false;

        if (winnerText != null)
        {
            winnerText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (GameEnded)
            return;

        matchTime -= Time.deltaTime;

        if (matchTime < 0)
            matchTime = 0;

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(matchTime / 60);

            int seconds = Mathf.CeilToInt(matchTime % 60);

            timerText.text =
                string.Format("{0}:{1:00}",
                              minutes,
                              seconds);
        }

        damageTimer += Time.deltaTime;

        if (damageTimer >= 1f)
        {
            damageTimer = 0f;

            BurnPlayers();
        }

        if (player1.currentHP <= 0 &&player2.currentHP <= 0)
        {
            ShowWinner("DRAW");
        }
        else if (player1.currentHP <= 0)
        {
            ShowWinner("PLAYER 2 WINS");
        }
        else if (player2.currentHP <= 0)
        {
            ShowWinner("PLAYER 1 WINS");
        }
    }

    void BurnPlayers()
    {
        int burnDamage = 50;

        if (matchTime <= 20)
        {
            burnDamage = 100;
        }

        if (matchTime <= 10)
        {
            burnDamage = 200;
        }

        if (player1 != null)
        {
            player1.TakeDamage(burnDamage);
        }

        if (player2 != null)
        {
            player2.TakeDamage(burnDamage);
        }
    }

    void EndByTime()
    {
        if (player1 == null || player2 == null)
            return;

        if (player1.currentHP > player2.currentHP)
        {
            ShowWinner("PLAYER 1 WINS");
        }
        else if (player2.currentHP > player1.currentHP)
        {
            ShowWinner("PLAYER 2 WINS");
        }
        else
        {
            ShowWinner("DRAW");
        }
    }

    void ShowWinner(string text)
    {
        GameEnded = true;

        if (winnerText != null)
        {
            winnerText.gameObject.SetActive(true);
            winnerText.text = text;
        }
    }
}