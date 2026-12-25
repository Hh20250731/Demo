using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using System;

public class EnemyHealth : MonoBehaviour
{
    [FormerlySerializedAs("currentheath")]
    public int CurrentHealth;
    public int expReward = 3;

    public static event Action<int> OnEnemyDefeated;
    public ExpManager expManager;

   private void Start()
    {
        CurrentHealth = StarsManager.Instance.enemyMaxHealth;

    }
    private void OnEnable()
    {
        EnemyHealth.OnEnemyDefeated += expManager.GainExp;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDefeated -= expManager.GainExp;
    }
    public void ChangeHealth(int amount)
    {

        CurrentHealth += amount;
        if (CurrentHealth > StarsManager.Instance.enemyMaxHealth)
        {
            CurrentHealth = StarsManager.Instance.enemyMaxHealth;
        }
        if (CurrentHealth <= 0)
        {
            OnEnemyDefeated?.Invoke(expReward);
            gameObject.SetActive(false);
        }
    }
}
