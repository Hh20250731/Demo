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
    public ShopInfo shopInfo;// 悬停时展示物品详情
    public void Initialize(ItemSo itemSo)
    {
        this.itemSo = itemSo;
        itemImage.sprite = itemSo.itemIcon;
        itemNameText.text = itemSo.itemName;
        this.Price = itemSo.price;
        itemPriceText.text = itemSo.price.ToString();

    }
    public void BuyItem()
    {
        if (shopManager != null && itemSo != null)
        {
            shopManager.BuyItem(itemSo);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        shopInfo.ShowItemInfo(itemSo);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        shopInfo.HideItemInfo();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
       shopInfo.FollowMouse();
    }
}
