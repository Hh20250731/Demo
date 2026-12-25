using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthanimotion;
    private float Timer;


    public void Start()
    {
        //当前生命值统一由 StarsManager 管理，出生时回满
        StarsManager.Instance.playerCurrentHealth = StarsManager.Instance.playerMaxHealth;
        healthText.text="PH"+StarsManager.Instance.playerCurrentHealth+ "/" + StarsManager.Instance.playerMaxHealth;
    }
    public void changeHealth(int amount)//玩家扣血或回血，amount为负数表示扣血，为正数表示回血
    {
        if(StarsManager.Instance.playerCurrentHealth + amount > StarsManager.Instance.playerMaxHealth)
        {
            StarsManager.Instance.playerCurrentHealth = StarsManager.Instance.playerMaxHealth;
        }
        else
        {
            StarsManager.Instance.playerCurrentHealth += amount;
        }
        healthanimotion.Play("health");
        healthText.text = "PH" + StarsManager.Instance.playerCurrentHealth + "/" + StarsManager.Instance.playerMaxHealth;
        if (StarsManager.Instance.playerCurrentHealth<=0)
        {
            gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;//倒计时
        }
        if (Timer <= 0)//治疗冷却时间到
        {
            if (Input.GetButtonDown("zhiliao"))
            {
                changeHealth(StarsManager.Instance.zhiliaoshuliang);
                Timer = StarsManager.Instance.zhiliaocooldown;//重置治疗冷却时间
            }
        }
        
   
    }
   
}


  

