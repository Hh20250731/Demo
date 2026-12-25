using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
public class ShopInfo : MonoBehaviour
{
   public CanvasGroup canvasGroup;
    public TMP_Text shopName;
    public TMP_Text shopDescription;
    [Header("属性")]
    public TMP_Text[] stats;
    private RectTransform rectTransform;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void ShowItemInfo(ItemSo itemSo)
    {
        canvasGroup.alpha = 1;
        shopName.text = itemSo.itemName;
        shopDescription.text = itemSo.itemDescription;
        List<string> statList = new List<string>();
        if(itemSo.CurrentHealth>0)
        {
            statList.Add("当前生命值:+" + itemSo.CurrentHealth);
        }
        if(itemSo.MaxHealth>0)
        {
            statList.Add("最大生命值:+ "+ itemSo.MaxHealth);
        }
        if(itemSo.Speed>0)
        {
            statList.Add("移动速度:+ "+ itemSo.Speed);
        }
        if(itemSo.Attack>0)
        {
            statList.Add("攻击力:+ "+ itemSo.Attack);
        }
        if(itemSo.AttackSpeed>0)
        {
            statList.Add("攻击冷却减免:+ " + itemSo.AttackSpeed);
        }
        if(itemSo.duration> 0)
        {
            statList.Add("增益持续时间:+" + itemSo.duration + "秒");
        }
        if (statList.Count <= 0)
        {
            return;
        }
        for(int i = 0; i < stats.Length; i++)
        {
            if (i < statList.Count)
            {
                stats[i].text = statList[i];
                stats[i].gameObject.SetActive(true);
            }
            else
            {
                stats[i].gameObject.SetActive(false);
            }
        }
    }
    public void HideItemInfo()
    {
        canvasGroup.alpha = 0;
    }
    public void FollowMouse()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 offset = new Vector3(-150f, -10f, 0f);// 浮窗相对鼠标偏移，避免遮挡指针
        rectTransform.position = mousePosition + offset;
    }

}
