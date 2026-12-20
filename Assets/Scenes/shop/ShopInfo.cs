using System.Collections;
using System.Collections.Generic;
using System.Linq;//TextMeshPro
using TMPro;
using UnityEngine;
public class ShopInfo : MonoBehaviour
{
   public CanvasGroup canvasGroup;
    public TMP_Text shopName;
    public TMP_Text shopDescription;//描述
    [Header("属性")]
    public TMP_Text[] stats;
    private RectTransform rectTransform;//RectTransform是比普通Transform更多可控制的属性，一般常用于canvas UI元素的控制
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void ShowItemInfo(ItemSo itemSo)//展示
    {
        canvasGroup.alpha = 1;
        shopName.text = itemSo.itemName;
        shopDescription.text = itemSo.itemDescription;
        List<string> statList = new List<string>();//动态扩容，方便展示不同数量属性
        if(itemSo.CurrentHealth>0)
        {
            statList.Add("当前生命值:+" + itemSo.CurrentHealth);//自动转换为字符串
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
            if (i < statList.Count)//把两个遍历合成一个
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
    public void HideItemInfo()//隐藏
    {
        canvasGroup.alpha = 0;
    }
    public void FollowMouse()//跟随鼠标
    {
        Vector3 mousePosition = Input.mousePosition;//获取鼠标位置
        Vector3 offset = new Vector3(-150f, -10f, 0f);//偏移量，避免遮挡
        rectTransform.position = mousePosition + offset;//设置位置
    }

}
