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
        if (looted)
        {
            return;
        }
        if (collision.CompareTag("Player"))
        {
            looted = true;//防止玩家身上有多个碰撞体时重复拾取
            if (animator != null)
            {
                animator.Play("axe");
            }
            OnItemLooted?.Invoke(itemSo, quantity);//调用事件，传递物品信息和数量
            Destroy(gameObject,.15f);    
        }
    }
}
