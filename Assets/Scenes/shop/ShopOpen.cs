using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
/// <summary>
/// 靠近商店触发区时开关面板，并广播开关状态
/// </summary>
public class ShopOpen : MonoBehaviour
{

    public static event Action<ShopManager, bool> shopChanged;
    public CanvasGroup canvasGroup;
    public bool isShopOpen=false;
    private bool isPlayerInRange;
    public SkillUI SkillUI;
    public StarsUi statsUi;
    public ShopManager shopManager;

    public void Update()
    {
       if (SkillUI.isSkillOpen == true)
             return;
       if(statsUi.isStatsOpen == true)
            return;

        if (isPlayerInRange && Input.GetButtonDown("openShop")&& !isShopOpen)
        {
            Time.timeScale = 0f;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            isShopOpen = true;
            shopChanged?.Invoke(shopManager, true);
        }
        else if(isPlayerInRange && Input.GetButtonDown("openShop")&& isShopOpen)
        {
            Time.timeScale = 1f;
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            isShopOpen = false;
            shopChanged?.Invoke(shopManager, false);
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
