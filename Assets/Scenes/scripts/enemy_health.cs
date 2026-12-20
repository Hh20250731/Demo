using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;   

public class enemy_health : MonoBehaviour
{
    public int currentheath;
    public int expReward = 3;
  //  public delegate void enemyDefeated(int exp);
    public static event Action<int> OnEnemyDefeated;
    public ExpManager expManager; // Reference to the ExpManager script

   private void Start()
    {
        currentheath = StarsManager.Instance.enemyMaxHealth; 

    }
    private void OnEnable()
    {
        enemy_health.OnEnemyDefeated += expManager.GainExp;
    }

    private void OnDisable()
    {
        enemy_health.OnEnemyDefeated -= expManager.GainExp;//加减事件
    }
    public void changeHealth(int amount)
    {

        currentheath += amount;
        if (currentheath > StarsManager.Instance.enemyMaxHealth)
        {
            currentheath = StarsManager.Instance.enemyMaxHealth;
        }
        if (currentheath <= 0)
        {
            OnEnemyDefeated?.Invoke(expReward);
            gameObject.SetActive(false);
        }
    }
}
