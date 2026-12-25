using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKnockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private EnemyMove enemyMove;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<EnemyMove>();
    }

    public void Knockback(Transform enemy, float Force, float stunTime)
    {

        if (enemyMove != null)
            enemyMove.enabled = false;
        Vector2 difference = (transform.position - enemy.position).normalized;
        rb.velocity = difference * Force;
        StartCoroutine(KnockbackCounter(stunTime));
    }

    IEnumerator KnockbackCounter(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);
        rb.velocity = Vector2.zero;
        if (enemyMove != null)
            enemyMove.enabled = true;
    }
}
