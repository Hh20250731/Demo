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
   public InventoryManager inventoryManager;

    private void Awake()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();

        UpdateUI();
    }

    public void UpdateUI()
    {
        bool hasItem = itemSo != null;
        if (hasItem)
        {
            itemImage.sprite = itemSo.itemIcon;
            itemImage.gameObject.SetActive(hasItem);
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
