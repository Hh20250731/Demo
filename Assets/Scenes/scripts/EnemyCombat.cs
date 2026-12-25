
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    public Transform attackPoint;
    public LayerMask playerLayer;

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, StarsManager.Instance.enemyWeaponRange, playerLayer);

        if (hits.Length > 0)
        {
            hits[0].GetComponent<PlayerHealth>().ChangeHealth(-StarsManager.Instance.enemyDamage);
            hits[0].GetComponent<PlayerMove>().Knockback(transform, StarsManager.Instance.enemyKnockbackForce, StarsManager.Instance.enemyStunTime);
        }
    }

}
