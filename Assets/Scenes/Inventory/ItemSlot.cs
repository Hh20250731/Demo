using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour
{
   public ItemSo itemSo;
    public int quantity;
   public Image itemImage;
   public TMP_Text quantityText;
   public InventoryManager inventoryManager;//用于在背包界面持有物品，方便把拾取的道具加入背包
    


    private void Awake()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();
       
        UpdateUI();//空槽位在开始时隐藏图标
    }
  

    public void UpdateUI()
    {
        bool hasItem = itemSo != null;//通过判断itemSo是否为null，确定槽位是否有物品
        if (hasItem)
        {
            itemImage.sprite = itemSo.itemIcon;
            itemImage.gameObject.SetActive(hasItem);//enable和disable只能控制组件的启用和禁用，而SetActive可以控制整个游戏对象的启用和禁用
        }
        if(quantityText != null)
        {
            quantityText.text = hasItem ? quantity.ToString() : "";
        }
        if (!hasItem && itemImage != null)
        {
            // 物品用完(itemSo为null)后必须隐藏图标并清空 sprite，否则格子会一直显示旧图标
            itemImage.sprite = null;
            itemImage.gameObject.SetActive(false);
        }
    }

    
}
