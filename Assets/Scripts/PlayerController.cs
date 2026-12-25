using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour

{
    public PlayerInput input;
    public Vector2 moveInput;
    public float moveSpeed;
    public Animator anim;
    public bool isGrounded;
    public LayerMask groundLayer;
    public Transform hixboxPosition;
    public Rigidbody2D rb;
    public float jumpForce;
    public bool isAttacking;

    public float playerHealth;
    public float playerMaxHealth = 100f;
    public GameObject projectilePrefab;
    public Image hpBar;
    public TMP_Text hpText;
    public bool isAlive = true;
    public GameObject projectileExplosionPrefab;
    public ProjectileSpawner spawner;
    public UIManager manager;

    private void Start()
    {
        playerHealth = playerMaxHealth;
    }
    private void OnEnable()
    {
        input.Enable();
    }
    private void OnDisable()
    {
        input.Disable();
    }

    void Awake()
    {
        input = new PlayerInput();
    }

    // Update is called once per frame
    void Update()
    {
        MoveInputHandler();
        JumpInput();
        Attack();
    }

    public void Hurt()
    {
        playerHealth -= 20;
        playerHealth = Mathf.Clamp(playerHealth, 0, playerMaxHealth);
        hpBar.fillAmount = playerHealth / playerMaxHealth;
        hpText.text = playerHealth.ToString();
        if (playerHealth <= 0)
        {
            isAlive = false;
            anim.SetTrigger("Death");
            manager.gameMusic.SetActive(false);
        }
        else
        {
            anim.SetTrigger("Hurt");
        }
    }

    public void Attack()
    {
        if (isGrounded && !isAttacking && input.Player.Attack.WasPressedThisFrame())
        {
            isAttacking = true;
            anim.SetTrigger("Attack");
        }
    }
    public void SpawnHitBox(GameObject hitBox)
    {
        GameObject spawned = Instantiate(hitBox, hixboxPosition.position, Quaternion.identity, gameObject.transform);
        Destroy(spawned, 0.1f);
    }
    public void EndAttack()
    {
        isAttacking = false;
    }
    public void JumpInput()
    {
        if (input.Player.Jump.WasPressedThisFrame() && isGrounded)
        {
            anim.SetTrigger("Jump");
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);   
        }
    }
    public void MoveInputHandler()
    {
        if (!isAttacking)
        {
            moveInput = input.Player.Move.ReadValue<Vector2>();
            FlipPlayer();
            anim.SetFloat("Speed", Mathf.Abs(moveInput.x));
            rb.linearVelocityX = moveInput.x * moveSpeed;
        }



    }
    public void FlipPlayer()
    {
        if (moveInput.x > 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else if (moveInput.x < 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("Grounded", true);
        }
        
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            anim.SetBool("Grounded", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Projectile"))
        {
            Hurt();
            Destroy(other.gameObject);
            GameObject spawnedExplosion = Instantiate(projectileExplosionPrefab, other.transform.position, Quaternion.identity);
            anim.SetTrigger("Explosion_Anim");
            Destroy(spawnedExplosion, 0.5f);
        }
    }

    public void FreezeTime()
    {
        Time.timeScale = 0f;
    }

   
}

