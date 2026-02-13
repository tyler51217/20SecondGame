using TMPro;
using UnityEngine;

public class MainMenuBossCollision : MonoBehaviour
{
    public Rigidbody2D bossCharacter;
    public Animator bossAnimator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Damage"))
        {
            collision.enabled = false;
            bossAnimator.SetTrigger("isTakingDamage");
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.position = new Vector3(-13, -6, 0);
            collision.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 0);
        }

    }

}
