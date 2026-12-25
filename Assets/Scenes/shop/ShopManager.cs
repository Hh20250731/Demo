using System.Collections.Generic;
using UnityEngine;
using System;
public class ShopManager : MonoBehaviour
{

    [SerializeField] private  List<ShopItem> shopItems;
    [SerializeField] private ShopSlot[] shopSlots;
    [SerializeField] private InventoryManager inventoryManager;
     public ShopOpen shopOpen;

    private void Start()
    {
        PopulateShopItems();

    }

    public void PopulateShopItems()
    {
        for(int i = 0; i <shopItems.Count&& i < shopSlots.Length; i++)
        {
            ShopItem shopItem = shopItems[i];
            shopSlots[i].Initialize(shopItem.itemSo);
            shopSlots[i].gameObject.SetActive(true);
        }
        for (int i = shopItems.Count; i < shopSlots.Length; i++)
        {
            shopSlots[i].gameObject.SetActive(false);
        }
    }

    public void BuyItem(ItemSo itemSo)
    {
        if (itemSo == null || inventoryManager == null)
            return;
        if(inventoryManager.gold < itemSo.price)
           return;
        if(!HasSpaceForItem(itemSo))
           return;

        inventoryManager.gold -= itemSo.price;
        inventoryManager.AddItem(itemSo, 1);
    }
    private bool HasSpaceForItem(ItemSo itemSo)
    {
        return inventoryManager.CanAddItem(itemSo, 1);
    }

    public void SellItem(ItemSo itemSo)
    {
        if (itemSo==null || inventoryManager == null)
            return;
        foreach (var slot in shopSlots)
        {
            if (slot.itemSo == itemSo && itemSo.price > 0)
            {
                inventoryManager.gold += itemSo.price/2;
                break;
            }
        }
    }

}

[Serializable]
public class ShopItem
{
    public ItemSo itemSo;
    // price 已迁移到 ItemSo 资源中，此处不再定义外部价格
}
