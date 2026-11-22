using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public ItemSlot[] itemSlots;
    public int gold;
    public TMP_Text goldText;
    public UseItem useItem;

    private void OnEnable()
    {
        Loot.OnItemLooted += AddItem;//Loot是静态类，OnItemLooted是静态事件，AddItem是实例方法，使用+=订阅事件，当事件触发时调用AddItem方法
    }

    private void OnDisable()
    {
        Loot.OnItemLooted -= AddItem;
    }

    private void Awake()
    {
        // 场景里没挂 UseItem 组件时自动补一个，确保 useItem 永不为 null
        if (useItem == null)
            useItem = GetComponentInChildren<UseItem>();
        if (useItem == null)
            useItem = gameObject.AddComponent<UseItem>();
    }

    private void Update()
    {
        //数字键 1-7 依次对应物品栏的 7 个槽位，主键盘和小键盘都支持
        for (int i = 0; i < itemSlots.Length && i < 7; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))//Alpha1是主键盘的1，Keypad1是小键盘的1，依次类推.底层是将KeyCode.Alpha1的枚举值加上i，得到对应的KeyCode枚举值
            {
                ItemSlot slot = itemSlots[i];//获取对应的槽位
                UseItem(slot);//调用 InventoryManager 自身的 UseItem 方法，传入槽位作为参数
            }
        }
    }

    private void AddItem(ItemSo itemSo, int quantity)
    {

        if (itemSo.isGold)
        {
            gold += quantity;
            if (goldText != null)
            {
                goldText.text = gold.ToString();
            }
            return;
        }

        //先找已有的同类物品叠加数量
        foreach (var slot in itemSlots)
        {
            if (slot.itemSo == itemSo&&slot.quantity < slot.itemSo.stackSize)//如果槽位的物品和拾取的物品相同且数量未达到最大堆叠数
            {
                slot.quantity += quantity;
                slot.UpdateUI();
                return;
            }

        }
        //再找第一个空槽位
        foreach (var slot in itemSlots)
        {
            if (slot.itemSo == null)//如果槽位的物品为空
            {
                slot.itemSo = itemSo;
                slot.quantity = quantity;
                slot.UpdateUI();
                return;
            }
        }

    }
    public void UseItem(ItemSlot slot)
    {
      
      if (slot != null && slot.quantity > 0)
      {
         useItem.ApplyItem(slot.itemSo);
            slot.quantity--;
            if (slot.quantity <= 0)
            {
                slot.itemSo = null;
            }
            slot.UpdateUI();
        }
      
    }

}
