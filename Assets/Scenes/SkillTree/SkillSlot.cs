using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;   

public class SkillSlot : MonoBehaviour
{
    public List<SkillSlot> prerequisiteSkillSlots; //前置技能槽列表
    public SkillSo skillSo;
    public Image SkillIcon;
    public int currentLevel;
    public bool isUnlocked;
    public TMP_Text levelText;
    public Button skillButton;
    public static event Action<SkillSlot> OnAbilityPOintSpent;//技能点数消耗事件
    public static event Action<SkillSlot> OnSkillMaxed;//技能升级完成事件

    private void OnValidate()  //在编辑器中验证数据
    {
      if (skillSo != null&& SkillIcon != null&& levelText != null)
      {
            
            UpdateUI();
      }
  }
    public void UpgradeSkill()//升级技能
    {
       
        if (isUnlocked && currentLevel < skillSo.maxLevel)
        {
            currentLevel++;
            if(currentLevel >= skillSo.maxLevel)
            {
                OnSkillMaxed?.Invoke(this);//触发技能升级完成事件
            }
            UpdateUI();
            OnAbilityPOintSpent?.Invoke(this);//触发技能点数消耗事件
        }
    }
    
    public void UpdateUI()
    {
        SkillIcon.sprite = skillSo.skillIcon;//SkullIcon是图像是框
        if (isUnlocked)
        {
            Unlocked();
        }
        else
        {
            Locked();
        }
    }
    public bool CanUnlock()//检查是否可以解锁技能槽
    {
        foreach (SkillSlot slot in prerequisiteSkillSlots)
        {
            if (!slot.isUnlocked|| slot.currentLevel < slot.skillSo.maxLevel)//如果前置技能槽未解锁或未达到最大等级，则返回false
                return false;
        }
        return true;
    }
    public void Unlock()
    {
        isUnlocked = true;
        UpdateUI();
    }
    private void Unlocked()//解锁技能槽
    {
        skillButton.interactable = true;
        levelText.text = currentLevel.ToString() + "/" + skillSo.maxLevel.ToString();
        SkillIcon.color = Color.white;
        levelText.color = Color.white;
    }
    private void Locked()//锁定技能槽
    {
        skillButton.interactable = false;
        levelText.text = "Locked";
        SkillIcon.color = Color.gray;
        levelText.color = Color.gray;
    }

}


