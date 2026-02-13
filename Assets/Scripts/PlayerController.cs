using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //player variables
    public Rigidbody2D playerCharacter;
    public Camera mainCam;

    public PlayerCollisionDetection pcd;

    public static float timeRemaining = 20f;
    public TextMeshProUGUI clock;
    public Animator playerAnimator;

    //constant variables, are serializefields becuase testing for fluidity in editor
    [SerializeField] private float smashForce;
    [SerializeField] private float jumpForce;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float smashCooldown;
    [SerializeField] private float attackCooldown;
    [SerializeField] private float blockCooldown;

    //input system variables
    private InputAction playerMovement;
    private InputAction playerJump;
    private InputAction playerSmash;
    private InputAction playerAttack;
    private InputAction playerBlock;
    private InputSystem_Actions inputActionMap;

    private Vector2 moveDirection;
    private float jump;
    private float smash;
    private float attack;
    private float block;
    private float smashIsAvailable;
    private float attackIsAvailable;
    public static int numberOfAttacksAvailable;
    private float blockIsAvailable;

    public LineRenderer lineRenderer;
    public PolygonCollider2D damageCollider;
    public GameOverScreen gos;
    public BossController boss;

    public TextMeshProUGUI endText;

    public SpriteRenderer playerSprite;
    public bool playerWon = false;

    private void OnDisable()
    {
        playerMovement.Disable();
        playerJump.Disable();
        playerSmash.Disable();
        playerAttack.Disable();
        playerBlock.Disable();
    }

    void Start()
    {
        Application.targetFrameRate = 60;

        inputActionMap = new InputSystem_Actions();
        playerMovement = inputActionMap.Player.Move;
        playerJump = inputActionMap.Player.Jump;
        playerSmash = inputActionMap.Player.Smash;
        playerAttack = inputActionMap.Player.Attack;
        playerBlock = inputActionMap.Player.Block;

        playerMovement.Enable();
        playerJump.Enable();
        playerSmash.Enable();
        playerAttack.Enable();
        playerBlock.Enable();
    }

    void Update()
    {
        InputUpdates();
        ClockUpdates();
    }

    private void FixedUpdate()
    {
        AnimationUpdates();
        PhysicsUpdates();
    }

    private void InputUpdates()
    {
        moveDirection = playerMovement.ReadValue<Vector2>(); //0,0 if not pressed. -1,0 if left 1,0 if right. 0,1 if up. 0,-1 if down


        if (moveDirection != Vector2.zero)
            playerAnimator.SetBool("isRunning", true);
        else
            playerAnimator.SetBool("isRunning", false);

        jump = playerJump.ReadValue<float>(); //0 if key is not pressed, 1 if is
        smash = playerSmash.ReadValue<float>();
        attack = playerAttack.ReadValue<float>();
        block = playerBlock.ReadValue<float>();
    }

    private void ClockUpdates()
    {
        clock.text = "Time Remaining: " + timeRemaining;

        if (clock.text.Length > 20)
        {
            clock.text = clock.text.Substring(0, 20);
        }

        if (!playerWon)
        {
            timeRemaining -= Time.deltaTime;
        }

        if (timeRemaining <= 0)
        {
            Debug.Log("you lose");
            gos.GameOver();

            this.gameObject.SetActive(false);
            boss.gameObject.SetActive(false);
            endText.text += "\n" + "Death by Time";
        }
    }

    private void AnimationUpdates()
    {
        if (playerCharacter.linearVelocityX > 0)
            this.transform.localScale = new Vector3(9, 9, 0);
        else if (playerCharacter.linearVelocityX < 0)
            this.transform.localScale = new Vector3(-9, 9, 0);


        if (moveDirection.x == 1)
            this.transform.localScale = new Vector3(9, 9, 0);
        else if (moveDirection.x == -1)
            this.transform.localScale = new Vector3(-9, 9, 0);

        if (pcd.grounded == false)
            playerAnimator.SetBool("isJumping", true);
        else
            playerAnimator.SetBool("isJumping", false);
    }

    private void PhysicsUpdates()
    {
        playerCharacter.AddForceX(moveDirection.x * movementSpeed);

        if (smash == 1f && smashIsAvailable < 0)
        {
            playerCharacter.AddForceY(smashForce);
            smashIsAvailable = smashCooldown;
        }
        smashIsAvailable -= Time.deltaTime;

        if (jump == 1f && pcd.grounded)
            playerCharacter.AddForceY(jumpForce);


        if (attack == 1f && attackIsAvailable < 0 && numberOfAttacksAvailable > 0)
        {
            attackIsAvailable = attackCooldown;
            numberOfAttacksAvailable--;

            Vector2 previousPosition = playerCharacter.position;
            Vector2 mousePosition = mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            playerCharacter.linearVelocity = (previousPosition * -1) + mousePosition;//might change this to 0,0 because it doesnt feel too great

            lineRenderer.enabled = true;
            lineRenderer.startWidth = 0.3f;
            lineRenderer.endWidth = 0.3f;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, previousPosition);
            lineRenderer.SetPosition(1, mousePosition);
            lineRenderer.startColor = Color.red;
            lineRenderer.endColor = Color.red;

            List<Vector2> damageLine = new List<Vector2>();

            damageLine.Add(previousPosition);
            damageLine.Add(damageLine[0] + new Vector2(0.1f, 0.1f));
            damageLine.Add(mousePosition);
            damageLine.Add(damageLine[2] + new Vector2(0.1f, 0.1f));

            damageCollider.pathCount = 1;
            damageCollider.SetPath(0, damageLine);
            damageCollider.enabled = true;

            StartCoroutine(MoveAttack(attackCooldown));

            playerCharacter.position = mousePosition;
        }
        
        if(block == 1 && blockIsAvailable <= 0)
        {
            StartCoroutine(Block(1f));
            blockIsAvailable = blockCooldown;
        }

        attackIsAvailable -= Time.deltaTime;
        blockIsAvailable -= Time.deltaTime;
    }


    private IEnumerator MoveAttack(float waitTime) //despawn the collider if not touching boss after x seconds
    {
        playerAnimator.SetTrigger("isAttacking");
        yield return new WaitForSeconds(waitTime);
        damageCollider.enabled = false;
        lineRenderer.enabled = false;
        
    }

    private IEnumerator Block(float waitTime)
    {
        playerAnimator.SetTrigger("isBlocking");
        playerCharacter.gameObject.tag = "Block";
        playerCharacter.linearVelocity = Vector2.zero;
        playerCharacter.constraints = RigidbodyConstraints2D.FreezeAll;
        
        yield return new WaitForSeconds(waitTime);

        playerCharacter.gameObject.tag = "Player";
        playerCharacter.constraints = RigidbodyConstraints2D.None;
        playerCharacter.constraints = RigidbodyConstraints2D.FreezeRotation;
    }


}
