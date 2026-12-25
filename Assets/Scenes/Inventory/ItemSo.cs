using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]//CreateAssetMenu  用于在Unity中创建自定义的ScriptableObject资产
public class ItemSo :ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    [TextArea]public string itemDescription;//TextArea  专门用于在Inspector中显示多行文本
    [Header("Item Properties")]
    public bool isGold;
    public int stackSize=3;
    public int price;      // 商店价格（卖出价为价格的一半）

    [Header("属性加成")]
    public int MaxHealth;      // 最大生命值变化量
    public int CurrentHealth;  // 当前生命值变化量
    public int Speed;          // 移动速度变化量
    public int Attack;         // 攻击力变化量
    public int AttackSpeed;    // 攻击冷却减免变化量（秒）
    public float duration;     // 增益持续时间（秒），0 表示永久生效
}
  

