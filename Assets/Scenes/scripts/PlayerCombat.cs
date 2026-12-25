using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animo;
    private float timer;
    public Transform Attackpoint;
    public LayerMask enemyLayers;

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }

    public void Attack()
    {
        if (timer <= 0)
        {
            animo.SetBool("isAttacking", true);
            timer = StarsManager.Instance.playerAttackCooldown;
        }
    }
    public void AttackHitEvent()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(Attackpoint.position, StarsManager.Instance.playerAttackRange, enemyLayers);
        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<EnemyHealth>().ChangeHealth(-StarsManager.Instance.playerAttackDamage);
            enemies[0].GetComponent<EnemyKnockback>().Knockback(transform, StarsManager.Instance.playerAttackForce, StarsManager.Instance.playerStunTime);
        }
    }

// 由攻击动画事件调用，解除攻击状态
       public void AttackEnd()
    {
        animo.SetBool("isAttacking", false);
    }
   // 在 Scene 视图绘制攻击范围 Gizmo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Attackpoint.position, StarsManager.Instance.playerAttackRange);
    }
}
