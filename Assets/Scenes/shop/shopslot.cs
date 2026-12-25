using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ShopSlot : MonoBehaviour, IPointerEnterHandler,IPointerExitHandler,IPointerMoveHandler
{
    public ItemSo itemSo;
    public TMP_Text itemNameText;
    public TMP_Text itemPriceText;
    public Image itemImage;
    [SerializeField]private ShopManager shopManager;
    public int Price;//保留以兼容场景序列化，运行时由 ItemSo.price 赋值
    public ShopInfo shopInfo;//用于在商店界面展示物品信息
    public void Initialize(ItemSo itemSo)//初始化商店物品栏位，价格从 ItemSo 中读取
    {
        this.itemSo = itemSo;
        itemImage.sprite = itemSo.itemIcon;
        itemNameText.text = itemSo.itemName;
        this.Price = itemSo.price;
        itemPriceText.text = itemSo.price.ToString();
        
    }
    public void BuyItem()//购买物品的方法
    {
        if (shopManager != null && itemSo != null)
        {
            shopManager.BuyItem(itemSo);//调用商店管理器的购买物品方法，价格由 BuyItem 内部从 ItemSo 读取
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        shopInfo.ShowItemInfo(itemSo);//鼠标悬停时显示物品信息
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        shopInfo.HideItemInfo();//鼠标离开时隐藏物品信息
    }

    public void OnPointerMove(PointerEventData eventData)
    {
       shopInfo.FollowMouse();//鼠标移动时让物品信息跟随鼠标
    }
}
