using UnityEngine;
using TMPro;

/// <summary>
/// 背包核心：只负责数据存储、拾取入包、使用物品。
/// 输入交给 InventoryInput，丢弃交给 InventoryDropper。
/// </summary>
[RequireComponent(typeof(InventoryInput))]
[RequireComponent(typeof(InventoryDropper))]//RequireComponent 是一个特性，表示这个类依赖于 InventoryInput 和 InventoryDropper 组件，如果挂载这个脚本的 GameObject 没有这两个组件，Unity 会自动添加它们
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }//单例模式，确保全局只有一个 InventoryManager 实例，方便其他脚本访问背包数据

    // ===== 以下 4 个字段在场景里已序列化，字段名和类型不能改，否则引用丢失 =====
    public ItemSlot[] itemSlots;
    public int gold;
    public TMP_Text goldText;
    public UseItem useItem;
    private static ShopManager activeShop;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // RequireComponent 通常会自动补上，这里再兜底一次，防止旧场景没挂全导致空引用
        if (GetComponent<InventoryInput>() == null)
            gameObject.AddComponent<InventoryInput>();
        if (GetComponent<InventoryDropper>() == null)
            gameObject.AddComponent<InventoryDropper>();

        EnsureUseItem();
    }
    public void Update()
    {
        if (goldText != null)
        {
            goldText.text = gold.ToString();
        }
    }

    private void OnEnable()
    {
       

        Loot.OnItemLooted += AddItem;//Loot是静态类，OnItemLooted是静态事件，AddItem是实例方法，使用+=订阅事件，当事件触发时调用AddItem方法
    }

    private void OnDisable()
    {
      
        Loot.OnItemLooted -= AddItem;
    }
    

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>
    /// 确保 useItem 一定可用：场景里没手动挂就自动补一个。
    /// </summary>
    private void EnsureUseItem()
    {
        if (useItem != null)
            return;

        useItem = GetComponentInChildren<UseItem>();
        if (useItem == null)
            useItem = gameObject.AddComponent<UseItem>();
    }

    /// <summary>
    /// 背包是否还能放下这份物品。金币不占格子，所以始终可以拾取。
    /// </summary>
    public bool CanAddItem(ItemSo itemSo, int quantity)
    {
        if (itemSo == null)
            return false;

        if (itemSo.isGold)
            return true;

        foreach (var slot in itemSlots)
        {
            if (slot == null)
                continue;
            // 有空槽位，或者同种物品还能继续堆叠，就还能拾取
            if (slot.itemSo == null || (slot.itemSo == itemSo && slot.quantity < slot.itemSo.stackSize))
                return true;
        }
        return false;
    }

    /// <summary>
    /// 拾取入包：先找同类堆叠，再找空槽位。金币直接加到 gold。
    /// </summary>
    public void AddItem(ItemSo itemSo, int quantity)
    {
        if (!CanAddItem(itemSo, quantity))//防御性编程，防止事件被触发时背包已满，导致物品丢失
            return;

        if (itemSo.isGold)
        {
            gold += quantity;
  
            return;
        }

        //先找已有的同类物品叠加数量
        foreach (var slot in itemSlots)
        {
            if (slot.itemSo == itemSo && slot.quantity < slot.itemSo.stackSize)//如果槽位的物品和拾取的物品相同且数量未达到最大堆叠数
            {
                slot.quantity += quantity;
                slot.UpdateUI();
                return;
            }
        }
        //再找第一个空槽位
        foreach (var slot in itemSlots)
        {
            if (slot.itemSo == null)//如果槽位的物品为空
            {
                slot.itemSo = itemSo;
                slot.quantity = quantity;
                slot.UpdateUI();
                return;
            }
        }
    }

    /// <summary>
    /// 使用物品：把槽位数据交给 UseItem 执行效果，然后扣减数量。
    /// </summary>
    public void UseItem(ItemSlot slot)
    {
        EnsureUseItem();

        if (slot != null && slot.quantity > 0)
        {
            useItem.ApplyItem(slot.itemSo);
            slot.quantity--;
            if (slot.quantity <= 0)
            {
                slot.itemSo = null;
            }
            slot.UpdateUI();
        }
    }
}
