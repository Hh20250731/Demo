using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    private void OnEnable()
    {
        SkillSlot.OnAbilityPOintSpent += HandleAbilitypointSpent;
       
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPOintSpent -= HandleAbilitypointSpent;

    }
    private void HandleAbilitypointSpent(SkillSlot skillSlot)
    {
        string skillName = skillSlot.skillSo.skillName;

        switch (skillName)
        {
            case "Maxhealth":
                StarsManager.Instance.UpdateMaxHealthText(1);
                break;
            case "Attack":
                StarsManager.Instance.UpdateAttack(1);
                break;
            case "zhiliaoshu":
                StarsManager.Instance.Updatezhiliaoshuliang(1);
                break;
            default:
                Debug.Log("No effect for skill: " + skillName);
                break;
        }
    }
}
