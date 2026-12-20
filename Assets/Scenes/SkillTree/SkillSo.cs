using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "newSkill", menuName = "SkillTree/Skill")]
public class SkillSo : ScriptableObject
{
    public string skillName;
    public int maxLevel;
    public Sprite skillIcon;
}
