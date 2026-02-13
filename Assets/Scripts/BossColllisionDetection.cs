using TMPro;
using UnityEngine;

public class BossColllisionDetection : MonoBehaviour
{
    public Rigidbody2D bossCharacter;
    public GameObject endPanel;

    public PlayerController player;
    public BossController boss;
    public TextMeshProUGUI endText;
    public Animator bossAnimator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Damage")) 
        {
            collision.enabled = false;
            BossController.bossHealth -= 1;
            bossAnimator.SetTrigger("isTakingDamage");
        }

        if (collision.gameObject.CompareTag("PlayerProjectile"))
        {
            collision.enabled = false;
            BossController.bossHealth -= 0.1f;
            bossAnimator.SetTrigger("isTakingDamage");
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            endPanel.SetActive(true);

            boss.enabled = false;
            player.gameObject.SetActive(false);
            endText.text += "\n" + "Death by boss";
        }

    }

}
