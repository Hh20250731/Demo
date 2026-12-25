using System.Collections.Generic;
using UnityEngine;
using System;
public class ShopManager : MonoBehaviour
{
   
    [SerializeField] private  List<ShopItem> shopItems;//serrializefield 是显示private变量在inspector面板的，private是为了防止其他类访问这个变量，List是一个泛型集合类，可以存储任意类型的对象，这里存储的是ShopItem类型的对象
    [SerializeField] private ShopSlot[] shopSlots;
    [SerializeField] private InventoryManager inventoryManager;
     public ShopOpen shopOpen;
   
    private void Start()
    {
        populateshopitems();//在游戏开始时调用这个方法来填充商店物品
       
    }
    //Update 事件
    public void populateshopitems()//初始
    {
        for(int i = 0; i <shopItems.Count&& i < shopSlots.Length; i++)//遍历商店物品列表和商店槽位数组，确保不会超出数组的范围
        {
            ShopItem shopItem = shopItems[i];//获取当前的商店物品
            shopSlots[i].Initialize(shopItem.itemSo);//调用商店槽位的初始化方法，价格已写进 ItemSo，不再单独传入
            shopSlots[i].gameObject.SetActive(true);//槽位本身不能被激活，所以要激活槽位的游戏对象
        }
        for (int i = shopItems.Count; i < shopSlots.Length ; i++)//如果商店物品列表的数量小于商店槽位数组的长度，那么将多余的槽位隐藏起来
        {
            shopSlots[i].gameObject.SetActive(false);
        }
    }

    public void BuyItem(ItemSo itemSo)//根据点击传入的物品信息购买物品，价格从 ItemSo 中读取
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
        return inventoryManager.CanAddItem(itemSo, 1);//调用背包管理器的检查是否可以添加物品的方法，传入物品信息和数量，这里数量为1
    }

    public void SellItem(ItemSo itemSo)//出售物品，价格从 ItemSo 中读取
    {
        if (itemSo==null || inventoryManager == null)
            return;
        foreach (var slot in shopSlots)
        {
            if (slot.itemSo == itemSo && itemSo.price > 0)
            {              
                inventoryManager.gold += itemSo.price/2;
                break;//break跳出循环,而return是直接结束方法的执行
            }
        }
    }

}


[Serializable]//说明这个类可以被序列化 ，序列化是指将对象的状态信息转化为可以存储或传输的形式的过程
public class ShopItem
{
    public ItemSo itemSo;
    // price 已迁移到 ItemSo 资源中，此处不再定义外部价格
}
