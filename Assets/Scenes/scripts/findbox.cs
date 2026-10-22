using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class findbox : MonoBehaviour
{
    // 玩家是否在攻击范围内（由触发器检测）
    public bool isPlayerInRange { get; private set; }

    private void OnTriggerEnter2D(Collider2D collision)//玩家进入攻击范围
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)//玩家离开攻击范围
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
