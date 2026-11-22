using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy_knockback : MonoBehaviour//敌人受击击退脚本
{
    private Rigidbody2D rb;
    private enemy_move enemyMove;
   // private bool isknockback;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<enemy_move>();
    }

    public void knockback(Transform enemy, float Force, float stunTime)//敌人位置，击退力度，击退时间
    {
       
        if (enemyMove != null)
            enemyMove.enabled = false;//禁用敌人移动脚本
        Vector2 difference = (transform.position - enemy.position).normalized;//击退方向
        rb.velocity = difference * Force;//击退力度
        StartCoroutine(knockbackCounter(stunTime));//StartCoroutine是内置函数，用于启动协程。
    }

    IEnumerator knockbackCounter(float stunTime)//协程，等待击退时间结束
    {
        yield return new WaitForSeconds(stunTime);//等待击退时间结束
        rb.velocity = Vector2.zero;//停止击退
        if (enemyMove != null)
            enemyMove.enabled = true;//启用敌人移动脚本
    }
}