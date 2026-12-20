using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Loot : MonoBehaviour
{
   public ItemSo itemSo;
   public SpriteRenderer spriteRenderer;
   public Animator animator;
   public int quantity;

   public static event Action<ItemSo, int> OnItemLooted;//声明一个静态事件，传递物品信息和数量，Action是一个委托类型，表示无返回值的方法，可以传递参数
   private bool looted;

   [Header("拾取延迟（秒）")]
   public float pickupDelay;   // 丢弃生成的掉落物设为 1 秒，防止刚丢下就被站在原地的玩家立刻捡回

   private float spawnTime;
   private void Awake()
   {
       spawnTime = Time.time;
   }
    private void OnValidate()
    { 
        if (itemSo == null)
        {
            return;
        }
        spriteRenderer.sprite = itemSo.itemIcon;
        this.name = itemSo.itemName;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryLoot(collision);
    }

    // 背包满时物品留在地上；玩家腾出格子后即使还站在原地也能拾取
    private void OnTriggerStay2D(Collider2D collision)
    {
        TryLoot(collision);
    }

    private void TryLoot(Collider2D collision)
    {
        if (looted || !collision.CompareTag("Player"))
            return;

        // 拾取延迟：丢弃生成的物品短时间内不可捡，避免被站在原地的玩家立刻捡回
        if (Time.time - spawnTime < pickupDelay)
            return;

        // 背包已满时不消费地上的物品，也不播放拾取动画
        if (InventoryManager.Instance != null && !InventoryManager.Instance.CanAddItem(itemSo, quantity))
            return;

        looted = true;//防止玩家身上有多个碰撞体时重复拾取

        // 拾取成功后销毁地面物体，否则图标会一直留在地上
        // 有动画就播放拾取动画（原场景的掉落物），没有动画直接销毁（丢弃生成的）
        if (animator != null)
        {
            animator.Play("axe");
            Destroy(gameObject, .3f);  // axe.anim 实际时长 0.283 秒，等播完再销毁
        }
        else
        {
            Destroy(gameObject);
        }

        OnItemLooted?.Invoke(itemSo, quantity);//调用事件，传递物品信息和数量,？是空条件运算符，表示如果事件不为空则调用，否则不调用
    }
}
