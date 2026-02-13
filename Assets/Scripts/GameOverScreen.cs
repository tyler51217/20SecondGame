using System.Collections;
using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    public GameObject endPanel;
    public TextMeshProUGUI endText;

    public PlayerController player;
    public BossController boss;
    private bool playerWon = false;
    public TextMeshProUGUI clock;
    public TextMeshProUGUI bossHealth;

    
    public void GameOver()
    {
        endPanel.SetActive(true);
    }

    public void YouWin()
    {
        if (playerWon)
            return;

        player.playerWon = true;
        StartCoroutine(GameOverPanelDelay(1.1f));
        playerWon = true;
        
        clock.enabled = false;
        bossHealth.enabled = false;
    }

    private IEnumerator GameOverPanelDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        endPanel.SetActive(true);
        boss.gameObject.SetActive(false);
        endText.text = "You win!" + "\n" + "Final score: " + BossController.finalScore + "\n\n\n\n\n";
    }


}
