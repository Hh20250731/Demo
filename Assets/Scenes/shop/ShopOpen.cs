using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
/// <summary>
///打开商店
/// </summary>
public class ShopOpen : MonoBehaviour
{

    public static event Action<ShopManager, bool> shopChanged;//Action是一个委托类型，表示一个没有返回值的方法,
    public CanvasGroup canvasGroup;
    public bool isShopOpen=false;
    private bool isPlayerInRange;
    public skillui skillui;
    public StarsUi statsUi;
    public ShopManager shopManager;

    public void Update()
    {              
       if (skillui.isSkillOpen == true)
             return;
       if(statsUi.isStatsOpen == true)
            return;
      
        if (isPlayerInRange && Input.GetButtonDown("openShop")&& !isShopOpen)
        {
            Time.timeScale = 0f;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            isShopOpen = true;
            shopChanged?.Invoke(shopManager, true);//this表示当前的ShopManager对象，true表示商店已经打开
        }
        else if(isPlayerInRange && Input.GetButtonDown("openShop")&& isShopOpen)
        {
            Time.timeScale = 1f;
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            isShopOpen = false;
            shopChanged?.Invoke(shopManager, false);//this表示当前的ShopManager对象，false表示商店已经关闭
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        isPlayerInRange=true;
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        isPlayerInRange=false;        
    }
}
