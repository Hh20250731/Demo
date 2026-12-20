
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy_combat : MonoBehaviour
{
    public Transform attackPoint;
    public LayerMask playerLayer;

   //private void OnCollisionEnter2D(Collision2D collision)//碰撞扣血

   //{
   //    if (collision.transform.tag == "Player")
   //    {
   //        collision.gameObject.GetComponent<playerhealth>().changeHealth(-damage);
   //    }


   // }
    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, StarsManager.Instance.enemyWeaponRange, playerLayer);//检测攻击范围内的玩家，

        if (hits.Length > 0)
        {                                                                                            
            hits[0].GetComponent<playerhealth>().changeHealth(-StarsManager.Instance.enemyDamage);//扣血
            hits[0].GetComponent<playermove>().knockback(transform, StarsManager.Instance.enemyKnockbackForce, StarsManager.Instance.enemyStunTime);//击退
        }
    }
    //private void OnDrawGizmosSelected()//显示攻击范围
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(attackPoint.position, StarsManager.Instance.enemyWeaponRange);
    //}


}
