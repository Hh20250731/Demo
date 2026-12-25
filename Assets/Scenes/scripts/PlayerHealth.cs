using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthanimotion;
    private float timer;

    public void Start()
    {
        //当前生命值统一由 StarsManager 管理，出生时回满
        StarsManager.Instance.playerCurrentHealth = StarsManager.Instance.playerMaxHealth;
        healthText.text="PH"+StarsManager.Instance.playerCurrentHealth+ "/" + StarsManager.Instance.playerMaxHealth;
    }
    public void ChangeHealth(int amount)// amount 为负表示扣血，为正表示回血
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
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        if (timer <= 0)
        {
            if (Input.GetButtonDown("zhiliao"))
            {
                ChangeHealth(StarsManager.Instance.HealAmount);
                timer = StarsManager.Instance.HealCooldown;
            }
        }

    }

}
