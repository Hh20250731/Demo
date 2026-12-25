using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SkillTreeManager : MonoBehaviour
{
    public List<SkillSlot> skillSlots;
    public TMP_Text pointsText;
    public int availablePoints;

    private void OnEnable()
    {
        SkillSlot.OnAbilityPOintSpent += HandleAbilitypointSpent;
        SkillSlot.OnSkillMaxed += HandleSkillMaxed;
        ExpManager.OnLevelUp += AddPoints;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPOintSpent -= HandleAbilitypointSpent;
        SkillSlot.OnSkillMaxed -= HandleSkillMaxed;
        ExpManager.OnLevelUp -= AddPoints;
    }
    private void Start()
    {
       foreach (SkillSlot slot in skillSlots)
        {
            slot.skillButton.onClick.AddListener(() =>CheckPoints(slot));
        }
       AddPoints(0);
    }
    private void CheckPoints(SkillSlot skillSlot)
    {
        if (availablePoints > 0)
        {
            skillSlot.UpgradeSkill();
        }
    }
    public void AddPoints(int points)
    {
        availablePoints += points;
        pointsText.text = " Points:" + availablePoints.ToString();
    }
    private void HandleAbilitypointSpent(SkillSlot skillSlot)
    {
       if(availablePoints > 0)
       {
           AddPoints(-1);
        }
    }
    private void HandleSkillMaxed(SkillSlot skillSlot)
    {
        foreach (SkillSlot slot in skillSlots)
        {
            if(!slot.isUnlocked&&slot.CanUnlock())
            slot.Unlock();
        }
    }

}
