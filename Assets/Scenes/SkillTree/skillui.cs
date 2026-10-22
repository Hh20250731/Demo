using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillui : MonoBehaviour
{
    public bool isSkillOpen;
    public CanvasGroup canvasGroup;
    public statasui statasui;

    private void Start()
    {
    
        isSkillOpen = false;

    }
    private void Update()
    {

        if (Input.GetButtonDown("openSkill"))
        {

            if (isSkillOpen == false&&statasui.isStatsOpen == false)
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
