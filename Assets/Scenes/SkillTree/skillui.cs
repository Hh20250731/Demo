using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillui : MonoBehaviour
{
    public bool isSkillOpen;
    public CanvasGroup canvasGroup;
    public StarsUi statsUi;
    public ShopOpen shopOpen;

    private void Start()
    {

        isSkillOpen = false;

        if (statsUi == null)
        {
            statsUi = FindObjectOfType<StarsUi>(true);
        }
    }
    private void Update()
    {

        if (Input.GetButtonDown("openSkill"))
        {
            if(statsUi.isStatsOpen == true)
                return;
            if (shopOpen.isShopOpen == true)
                return;

            if (isSkillOpen == false )
            {
                Time.timeScale = 0f;
                canvasGroup.alpha = 1f;
                isSkillOpen = true;
                canvasGroup.blocksRaycasts = true;
            }
            else if (isSkillOpen == true)
            {

                canvasGroup.alpha = 0f;
                isSkillOpen = false;
                Time.timeScale = 1f;
                canvasGroup.blocksRaycasts = false;
            }

        }

    }

}
