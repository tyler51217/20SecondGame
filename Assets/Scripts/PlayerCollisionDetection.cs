using UnityEngine;

public class PlayerCollisionDetection : MonoBehaviour
{
    public Rigidbody2D playerCharacter;
    public bool grounded = true;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            PlayerController.numberOfAttacksAvailable = 3;
            grounded = true;
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = false;
        }
    }


}
