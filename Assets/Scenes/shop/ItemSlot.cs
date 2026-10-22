using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlot : MonoBehaviour
{
   public ItemSo itemSo;
   public int quantity;
   public Image itemImage;
   public TMP_Text quantityText;
   

public void UpdateUI()
    {
        if(itemSo != null)
        {
            itemImage.sprite = itemSo.itemIcon;
            itemImage.gameObject.SetActive(true);//enable和disable 只能控制组件的启用和禁用，而SetActive可以控制整个游戏对象的启用和禁用
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }

    }
}
