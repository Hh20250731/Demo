using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 为了不和其他碰撞重合，给玩家攻击范围圈加了一个触发器碰撞器
/// </summary>
public class FindBox : MonoBehaviour
{
    public bool isPlayerInRange { get; private set; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
