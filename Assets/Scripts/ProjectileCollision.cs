using TMPro;
using UnityEngine;

public class ProjectileCollision : MonoBehaviour
{
    public GameObject endPanel;
    public PlayerController player;
    public BossController boss;
    public TextMeshProUGUI endText;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            endPanel.SetActive(true);

            boss.enabled = false;

            player.gameObject.SetActive(false);
            endText.text += "\n" + "Death by projectile" + "\n\n\n\n\n";
        }

        if (collision.gameObject.CompareTag("Block"))
        {
            this.GetComponent<Rigidbody2D>().linearVelocity *= -1;
            this.gameObject.tag = "PlayerProjectile";
        }
    }
}
