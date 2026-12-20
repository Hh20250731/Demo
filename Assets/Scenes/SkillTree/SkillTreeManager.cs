using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SkillTreeManager : MonoBehaviour
{
    public List<SkillSlot> skillSlots;//技能槽列表
    public TMP_Text pointsText;//点数文本
    public int availablePoints;//可用点数

    private void OnEnable()//订阅事件
    {
        SkillSlot.OnAbilityPOintSpent += HandleAbilitypointSpent;
        SkillSlot.OnSkillMaxed += HandleSkillMaxed;
        ExpManager.OnLevelUp += AddPoints;//加点文本调用
    }
    private void OnDisable()//取消订阅事件
    {
        SkillSlot.OnAbilityPOintSpent -= HandleAbilitypointSpent;
        SkillSlot.OnSkillMaxed -= HandleSkillMaxed;
        ExpManager.OnLevelUp -= AddPoints;
    }
    private void Start()
    {
       foreach (SkillSlot slot in skillSlots)
        {
            slot.skillButton.onClick.AddListener(() =>CheckPoints(slot));//为每个技能槽的按钮添加点击事件监听器
        }
       AddPoints(0);//初始化点数文本
    }
    private void CheckPoints(SkillSlot skillSlot)//检查点数是否足够
    {
        if (availablePoints > 0)
        {
            skillSlot.UpgradeSkill();
        }
    }
    public void AddPoints(int points)//通过事件广播来传入参数
    {
        availablePoints += points;
        pointsText.text = " Points:" + availablePoints.ToString();
    }
    private void HandleAbilitypointSpent(SkillSlot skillSlot)//处理技能点数消耗事件
    {
       if(availablePoints > 0)
       {
           AddPoints(-1);//减少可用点数
        }
    }
    private void HandleSkillMaxed(SkillSlot skillSlot)//处理技能升级完成事件
    {
        foreach (SkillSlot slot in skillSlots)
        {
            if(!slot.isUnlocked&&slot.CanUnlock())
            slot.Unlock();
        }
    }
   
}
