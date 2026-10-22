using System.Collections;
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
}
  

