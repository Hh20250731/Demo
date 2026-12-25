using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animo;
    private float timer ;
    public Transform Attackpoint;
    public LayerMask enemyLayers;
    
    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;//倒计时
        }
    }


    public void Attack()
    {
        if (timer <= 0)//攻击冷却时间到
        {
            animo.SetBool("isAttacking", true);
            timer = StarsManager.Instance.playerAttackCooldown;//重置攻击冷却时间
        }
    }
    public void AttackHitEvent()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(Attackpoint.position, StarsManager.Instance.playerAttackRange, enemyLayers);//检测攻击范围内的敌人
        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<EnemyHealth>().changeHealth(-StarsManager.Instance.playerAttackDamage);//对敌人造成伤害
            enemies[0].GetComponent<EnemyKnockback>().knockback(transform, StarsManager.Instance.playerAttackForce, StarsManager.Instance.playerStunTime);//对敌人造成击退
        }
    }


// 动画事件调用：攻击动画播完时解除攻击状态
       public void AttackEnd()
    {
        animo.SetBool("isAttacking", false);
    }
   // 显示范围
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;   
        Gizmos.DrawWireSphere(Attackpoint.position, StarsManager.Instance.playerAttackRange);
    }
}
