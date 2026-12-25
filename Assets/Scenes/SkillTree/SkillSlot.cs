using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SkillSlot : MonoBehaviour
{
    public List<SkillSlot> prerequisiteSkillSlots;
    public SkillSo skillSo;
    public Image SkillIcon;
    public int currentLevel;
    public bool isUnlocked;
    public TMP_Text levelText;
    public Button skillButton;
    public static event Action<SkillSlot> OnAbilityPOintSpent;
    public static event Action<SkillSlot> OnSkillMaxed;

    private void OnValidate()
    {
      if (skillSo != null&& SkillIcon != null&& levelText != null)
      {

            UpdateUI();
      }
  }
    public void UpgradeSkill()
    {

        if (isUnlocked && currentLevel < skillSo.maxLevel)
        {
            currentLevel++;
            if(currentLevel >= skillSo.maxLevel)
            {
                OnSkillMaxed?.Invoke(this);
            }
            UpdateUI();
            OnAbilityPOintSpent?.Invoke(this);
        }
    }

    public void UpdateUI()
    {
        SkillIcon.sprite = skillSo.skillIcon;
        if (isUnlocked)
        {
            Unlocked();
        }
        else
        {
            Locked();
        }
    }
    public bool CanUnlock()
    {
        foreach (SkillSlot slot in prerequisiteSkillSlots)
        {
            if (!slot.isUnlocked|| slot.currentLevel < slot.skillSo.maxLevel)// 前置技能必须全部解锁且满级
                return false;
        }
        return true;
    }
    public void Unlock()
    {
        isUnlocked = true;
        UpdateUI();
    }
    private void Unlocked()
    {
        skillButton.interactable = true;
        levelText.text = currentLevel.ToString() + "/" + skillSo.maxLevel.ToString();
        SkillIcon.color = Color.white;
        levelText.color = Color.white;
    }
    private void Locked()
    {
        skillButton.interactable = false;
        levelText.text = "Locked";
        SkillIcon.color = Color.gray;
        levelText.color = Color.gray;
    }

}
