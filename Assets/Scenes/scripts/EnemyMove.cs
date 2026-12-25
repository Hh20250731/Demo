using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyMove : MonoBehaviour
{
    private Rigidbody2D rb;
    public Transform player;
    private EnemyState enemyState;
    private Animator anim;
    private bool isAttacking = false;
    [FormerlySerializedAs("findbox")]
    public FindBox DetectionBox; // 子物体上的感知触发器，留空时自动查找

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (DetectionBox == null)
        {
            DetectionBox = GetComponentInChildren<FindBox>();
        }

        if (DetectionBox == null)
        {
            Debug.LogWarning("EnemyMove: 没有找到DetectionBox，请把 FindBox 脚本挂到敌人子物体的检测碰撞器上");
        }

        ChangeState(EnemyState.Idle);
    }

    void FixedUpdate()
    {
        if (player == null) return;

        bool inRange = DetectionBox != null && DetectionBox.isPlayerInRange;

        switch (enemyState)
        {
            case EnemyState.Idle:

                rb.velocity = Vector2.zero;

                if (inRange)
                {
                    ChangeState(EnemyState.move);
                }
                break;

            case EnemyState.move:

                chasePlayer();
                break;

            case EnemyState.Attack:

                rb.velocity = Vector2.zero;

                // 攻击动画未结束时锁定状态，避免打断
                if (isAttacking) break;

                if (!inRange)
                {
                    ChangeState(EnemyState.Idle);
                }

                else if (Vector2.Distance(player.position, transform.position)
                         > StarsManager.Instance.enemyAttackRange)
                {
                    ChangeState(EnemyState.move);
                }
                break;
        }
    }

    public void chasePlayer()
    {
        if (player == null) return;

        if (DetectionBox == null || !DetectionBox.isPlayerInRange)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        float distanceToPlayer = Vector2.Distance(player.position, transform.position);

        if (distanceToPlayer <= StarsManager.Instance.enemyAttackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        if ((player.transform.position.x < transform.position.x && transform.localScale.x > 0) ||
            (player.transform.position.x > transform.position.x && transform.localScale.x < 0))
        {
            Flip();
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * StarsManager.Instance.enemySpeed;
    }

    public void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // 由攻击动画事件调用，解除攻击状态锁定
    public void AttackEnd()
    {
        isAttacking = false;
    }

    public enum EnemyState
    {
        Idle,
        move,
        Attack,
    }

    void ChangeState(EnemyState newstate)
    {
        if (enemyState == newstate) return; // 避免重复设置相同状态

        enemyState = newstate;

        if (enemyState == EnemyState.Idle)
        {
            anim.SetBool("ldle", true);
            anim.SetBool("move", false);
            anim.SetBool("Attack", false);
        }
        else if (enemyState == EnemyState.move)
        {
            anim.SetBool("move", true);
            anim.SetBool("ldle", false);
            anim.SetBool("Attack", false);
        }
        else if (enemyState == EnemyState.Attack)
        {
            anim.SetBool("Attack", true);
            anim.SetBool("move", false);
            anim.SetBool("ldle", false);
            isAttacking = true;
        }
    }
}
