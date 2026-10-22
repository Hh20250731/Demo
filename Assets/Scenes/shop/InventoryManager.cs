using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class InventoryManager : MonoBehaviour
{
    public ItemSlot[] itemSlots;  
    public int gold;
    public TMP_Text goldText;
    private void OnEnable()
    {
        Loot.OnItemLooted += AddItem;//Loot是静态类，OnItemLooted是静态事件，AddItem是实例方法，使用+=订阅事件，当事件触发时调用AddItem方法
    }

    private void OnDisable()
    {
        Loot.OnItemLooted -= AddItem;
    }

    private void AddItem(ItemSo itemSo, int quantity)
    {
        if (itemSo.isGold)
        {
            gold += quantity;
            goldText.text =  gold.ToString();
        }
       else
       {
            foreach(var slot in itemSlots)
            {
                if (slot.itemSo == null)
                {
                    slot.itemSo = itemSo;
                    slot.quantity = quantity;
                    slot.UpdateUI();
                    
                }
            }
       }
    }
}
