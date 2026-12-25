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
    public FindBox DetectionBox; // 引用子物体上的DetectionBox脚本（攻击范围检测）

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // 没有手动指定时，自动在子物体上查找DetectionBox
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

        // 玩家是否在检测圈内（由子物体上的DetectionBox触发器检测）
        bool inRange = DetectionBox != null && DetectionBox.isPlayerInRange;

        switch (enemyState)
        {
            case EnemyState.Idle:
                // Idle状态下不移动，等待玩家进入检测圈
                rb.velocity = Vector2.zero;

                // 玩家进入检测圈，开始追击
                if (inRange)
                {
                    ChangeState(EnemyState.move);
                }
                break;

            case EnemyState.move:
                // 追击玩家
                chasePlayer();
                break;

            case EnemyState.Attack:
                // 攻击状态下停止移动
                rb.velocity = Vector2.zero;

                // 攻击未完成时不能切换状态
                if (isAttacking) break;

                // 玩家离开检测圈，回到待机
                if (!inRange)
                {
                    ChangeState(EnemyState.Idle);
                }
                // 玩家还在圈内、但超出攻击距离，继续追击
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

        // 玩家离开检测圈，回到待机（由DetectionBox触发器检测）
        if (DetectionBox == null || !DetectionBox.isPlayerInRange)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        // 求出与玩家的距离
        float distanceToPlayer = Vector2.Distance(player.position, transform.position);

        // 进入攻击距离，开始攻击
        if (distanceToPlayer <= StarsManager.Instance.enemyAttackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        // 翻转朝向玩家（只在需要朝向改变时翻转）
        if ((player.transform.position.x < transform.position.x && transform.localScale.x > 0) ||
            (player.transform.position.x > transform.position.x && transform.localScale.x < 0))
        {
            Flip();
        }

        // 向玩家移动
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * StarsManager.Instance.enemySpeed;
    }

    public void Flip()//翻转
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // 动画事件调用：攻击动画播完时解除锁定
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
