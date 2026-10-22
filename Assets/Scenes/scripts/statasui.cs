using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class statasui : MonoBehaviour
{
    public GameObject[] startslot;
    public CanvasGroup canvasGroup;
    public bool isStatsOpen ;
    public skillui skillui;


    private void Start()
    {
        UpdateAllsarts();
        isStatsOpen = false;

    }
    private void Update()
    {
       
        if(Input.GetButtonDown("openStats"))
        {
           
            if (isStatsOpen == false&&skillui.isSkillOpen == false)
            {
                Time.timeScale = 0f;   
                canvasGroup.alpha = 1f;
                isStatsOpen = true;
            }
            else if (isStatsOpen == true)
            {

                canvasGroup.alpha = 0f;
                isStatsOpen = false;
                Time.timeScale = 1f;
            }

        }
       
    }

    public void UpdateDamage()
    {
        startslot[0].GetComponentInChildren<TMP_Text>().text = "Damage:" + StarsManager.Instance.playerAttackDamage;

    }
    public void UpdateSpeed()
    {
        startslot[1].GetComponentInChildren<TMP_Text>().text = "Speed:" + StarsManager.Instance.playerSpeed;
    }
    public void UpdateAllsarts()
    {
        UpdateDamage();
        UpdateSpeed();
    }

}
