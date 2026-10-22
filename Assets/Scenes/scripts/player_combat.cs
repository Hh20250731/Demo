using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_combat : MonoBehaviour
{
    public Animator animo;
    private float Timer ;
    public Transform Attackpoint;
    public LayerMask enemyLayers;
    
    private void Update()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;//倒计时
        }
    }


    public void Attack()
    {
        if (Timer <= 0)//攻击冷却时间到
        {
            animo.SetBool("isAttacking", true);
            Timer = StarsManager.Instance.playerAttackCooldown;//重置攻击冷却时间
        }
    }
    public void AttackHitEvent()
    {
        Collider2D[] enemys = Physics2D.OverlapCircleAll(Attackpoint.position, StarsManager.Instance.playerAttackRange, enemyLayers);//检测攻击范围内的敌人
        if (enemys.Length > 0)
        {
            enemys[0].GetComponent<enemy_health>().changeHealth(-StarsManager.Instance.playerAttackDamage);//对敌人造成伤害
            enemys[0].GetComponent<enemy_knockback>().knockback(transform, StarsManager.Instance.playerAttackForce, StarsManager.Instance.playerStunTime);//对敌人造成击退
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
