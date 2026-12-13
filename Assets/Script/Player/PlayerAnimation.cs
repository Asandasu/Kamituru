using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private PlayerInput controllerInput;
    [SerializeField] private Transform attackHitbox;
    [SerializeField] private SpriteRenderer hitboxSprite;

    [SerializeField] private Conversation conversation;

    [SerializeField] private PlayerMoveActiver activer;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D playerRigid;

    private float hitboxPositionX;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerRigid = GetComponent<Rigidbody2D>();

        // 最初のHitBoxのX座標を保存
        hitboxPositionX = Mathf.Abs(attackHitbox.localPosition.x);
    }

    // Update is called once per frame
    void Update()
    {
        if (!activer.isPlayerMove)
        {
            return;
        }

        // 歩行
        bool isWalking = Mathf.Abs(controllerInput.moveX) > 0.01f;

        animator.SetBool("walk", isWalking);

        // ジャンプ中
        bool isJumping = playerRigid.velocity.y > 0.1f;
        animator.SetBool("jump", isJumping);

        // 落下しているか
        bool isFalling = playerRigid.velocity.y < -0.1f;
        animator.SetBool("fall", isFalling);

        //下ボタンを入力中か
        bool isUnderKey = controllerInput.moveY < 0f;
        animator.SetBool("underKey", isUnderKey);

        // 攻撃
        if (controllerInput.attack) 
        {
            animator.SetTrigger("attack");
        }

        if (controllerInput.moveX > 0)
        {
            spriteRenderer.flipX = false;

            // 右側にHitBox
            attackHitbox.localPosition = new Vector3( hitboxPositionX, attackHitbox.localPosition.y, attackHitbox.localPosition.z );
            hitboxSprite.flipX = false;
        }
        else if(controllerInput.moveX < 0)
        {
            spriteRenderer.flipX = true;

            // 左側にHitBox
            attackHitbox.localPosition = new Vector3( -hitboxPositionX, attackHitbox.localPosition.y, attackHitbox.localPosition.z );
            hitboxSprite.flipX = true;
        }
    }

    public void WaitMode()
    {
        animator.SetBool("jump", false);
        animator.SetBool("fall", false);
        animator.SetBool("walk", false);
    }
    public void WalkMode()
    {
        animator.SetBool("walk", true);
    }
}
