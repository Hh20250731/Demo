using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseItem : MonoBehaviour
{
    public void ApplyItem(ItemSo itemSo)
    {
        if (itemSo != null)
        {
            if (itemSo.MaxHealth > 0)
            {
                StarsManager.Instance.UpdateMaxHealthText(itemSo.MaxHealth);
            }
            if (itemSo.CurrentHealth > 0)
            {
                StarsManager.Instance.UpdateCurrentHealthText(itemSo.CurrentHealth);
            }
            if (itemSo.Speed > 0)
            {
                StarsManager.Instance.UpdateSpeed(itemSo.Speed);
            }
            if (itemSo.Attack > 0)
            {
                StarsManager.Instance.UpdateAttack(itemSo.Attack);
            }
            if (itemSo.AttackSpeed > 0)
            {
                StarsManager.Instance.UpdateAttackCooldown(itemSo.AttackSpeed);//攻击冷却,传负数
            }
            if (itemSo.duration > 0)//冷却时间
            {
                StartCoroutine(Duration(itemSo,itemSo.duration));
            }
        }        
    }
    private IEnumerator Duration(ItemSo itemSo, float duration)//itemSo是为读取物品的属性（时效），duration是持续时间
    {
        yield return new WaitForSeconds(duration);
        if (itemSo.MaxHealth > 0)
        {
            StarsManager.Instance.UpdateMaxHealthText(-itemSo.MaxHealth);
        }
        if (itemSo.CurrentHealth > 0)
        {
            StarsManager.Instance.UpdateCurrentHealthText(-itemSo.CurrentHealth);
        }
        if (itemSo.Speed > 0)
        {
            StarsManager.Instance.UpdateSpeed(-itemSo.Speed);
        }
        if (itemSo.Attack > 0)
        {
            StarsManager.Instance.UpdateAttack(-itemSo.Attack);
        }
        if (itemSo.AttackSpeed > 0)
        {
            StarsManager.Instance.UpdateAttackCooldown(-itemSo.AttackSpeed);//攻击冷却,传负数
        }
    }

}
