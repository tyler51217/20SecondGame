using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public static float bossHealth = 10;
    public ObjectPoolManager pool;

    private float timeUntilAttack = 1f;
    public static float bossCooldown = 1f;
    public static float finalScore;
    public GameOverScreen gos;
    public PlayerController player;
    public TextMeshProUGUI bossHealthString;
    public Animator bossAnimator;
    private bool bossDied = true;


    // Update is called once per frame
    void Update()
    {
        bossHealthString.text = "Boss Health: " + bossHealth;
        if (bossHealthString.text.Length > 16)
        {
            bossHealthString.text = bossHealthString.text.Substring(0, 16);
        }
        
        
        if (bossHealth <= 0)
        {
            //you win and shit
            if (bossDied)
                bossAnimator.SetTrigger("isDying");
            bossDied = false;

            finalScore = PlayerController.timeRemaining;
            gos.YouWin();
        }

        if (timeUntilAttack <= 0)
        {
            StartCoroutine(pool.BossAttack(1f));
            bossAnimator.SetTrigger("isAttacking");
            timeUntilAttack = bossCooldown;
        }
        else
        {
            timeUntilAttack -= Time.deltaTime;
        }
        


    }

    
}
