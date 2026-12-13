using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private PlayerInput controllerInput;
    private Rigidbody2D playerRigid;
    private Animator animator;


    [SerializeField] private float speedX = 3;
    [SerializeField] private float attackSpeed = 5;

    [Header("ジャンプ設定")]
    [SerializeField] private float jumpPower = 5;
    [SerializeField] private int jumpCount = 2;

    [Header("ジャンプの重力調整")]
    [SerializeField] private float lowJumpGravity = 2.5f;
    [SerializeField] private float fallGravity = 2.2f;
    [SerializeField] private float fallSpeed = 14f;

    [SerializeField] private Conversation conversation;

    [SerializeField] private PlayerMoveActiver activer;

    private bool isGrounded = false;

    private int currentJumpCount;
    void Start()
    {
        playerRigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currentJumpCount = jumpCount;
    }

    void Update()
    {
        if (!activer.isPlayerMove)
        {
            return;
        }

        if (controllerInput.jump && currentJumpCount > 0)
        {
            // 横方向の速度を維持してジャンプ
            playerRigid.velocity = new Vector2(
                playerRigid.velocity.x,
                jumpPower
            );

            currentJumpCount--;
        }
    }

    void FixedUpdate()
    {
        bool wasGrounded = isGrounded;
        isGrounded = false;

        if (!activer.isPlayerMove)
            return;

        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        bool isAttacking =
            stateInfo.IsName("MitihimeDashAttack_Clip");

        float currentSpeed = isAttacking ? attackSpeed : speedX;

        Vector2 velocity = playerRigid.velocity;

        // 横移動
        velocity.x = controllerInput.moveX * currentSpeed;

        if (!wasGrounded)
        {
            float gravityMultiplier = 1f;

            // 上昇中にジャンプボタンを離した場合
            if (velocity.y > 0f && !controllerInput.jumpHeld)
            {
                gravityMultiplier = lowJumpGravity;
            }
            // 落下中
            else if (velocity.y < 0f)
            {
                gravityMultiplier = fallGravity;
            }

            // 重力を追加してジャンプの軌道を調整
            velocity.y += Physics2D.gravity.y
                * playerRigid.gravityScale
                * (gravityMultiplier - 1f)
                * Time.fixedDeltaTime;

            // 落下速度の上限
            velocity.y = Mathf.Max(velocity.y, -fallSpeed);
        }

        playerRigid.velocity = velocity;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                currentJumpCount = jumpCount;
                isGrounded = true;
                return;
            }
        }
    }
}