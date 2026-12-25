using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

public class StarsManager : MonoBehaviour
{
    public static StarsManager Instance { get; private set; }
    public TMP_Text healthText;
    public StarsUi statsUi;

    [Header("敌人战斗参数")]
    public int enemyDamage = 1;
    public float enemyWeaponRange = 0.5f;
    public float enemyKnockbackForce = 5f;
    public float enemyStunTime = 0.5f;

    [Header("玩家战斗参数")]
    public float playerAttackCooldown = 2.1f;
    public float playerAttackRange = 1f;
    public int playerAttackDamage = 1;
    public float playerAttackForce = 5f;
    public float playerStunTime = 0.5f;

    [Header("生命值")]
    public int playerMaxHealth = 3;
    public int enemyMaxHealth = 3;

    [Header("运行时状态")]
    public int playerCurrentHealth = 3;//玩家当前生命值（运行时变化）

    [Header("移动参数")]
    public float playerSpeed = 20f;
    public float enemySpeed = 3f;
    public float enemyAttackRange = 2f;

    [Header("玩家技能参数")]
    [FormerlySerializedAs("zhiliaoshuliang")]
    public int HealAmount = 0;
    [FormerlySerializedAs("zhiliaocooldown")]
    public float HealCooldown = 3f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;//把自己赋值给静态属性 Instance，这样其他类就可以通过 StarsManager.Instance 访问这个实例
        }
        else
            Destroy(gameObject);//
    }
    public void UpdateMaxHealthText(int amount)
    {
        playerMaxHealth += amount;
        healthText.text = "HP" + playerCurrentHealth + "/" + playerMaxHealth;
        RefreshStatsUi();
    }
    public void UpdateAttack(int amount)
    {
        playerAttackDamage += amount;
        RefreshStatsUi();
    }
    public void UpdateHealAmount(int amount)
    {
        HealAmount += amount;
    }
    public void UpdateCurrentHealthText(int amount)
    {
        playerCurrentHealth += amount;
        if (playerCurrentHealth >= playerMaxHealth)
            playerCurrentHealth = playerMaxHealth;
        healthText.text = "HP" + playerCurrentHealth + "/" + playerMaxHealth;
       
    }
    public void UpdateSpeed(int amount)
    {
        playerSpeed += amount;
        RefreshStatsUi();
    }
    public void UpdateAttackCooldown(int amount)
    {
        playerAttackCooldown -= amount;
        RefreshStatsUi();
    }

    private void RefreshStatsUi()
    {
        if (statsUi != null)
            statsUi.UpdateAllStats();
    }
}
