using UnityEngine;

/// <summary>
/// 丢弃功能：从槽位扣减物品，并在玩家脚边生成一个可再次拾取的地面掉落物。
/// 掉落物的结构复刻场景里预放的 Loot，保证拾取动画和判定区一致。
/// </summary>
[RequireComponent(typeof(InventoryManager))]//挂载此脚本的物体必须有 InventoryManager 组件，如果没有则自动添加
public class InventoryDropper : MonoBehaviour
{
    [Header("丢弃设置")]
    public Transform player;          // 玩家 Transform；留空则运行时按 Player 标签自动查找
    public float dropOffset = 1f;     // 掉落物相对玩家的横向偏移
    public RuntimeAnimatorController lootAnimatorController;  // 拾取动画控制器；留空则自动从场景现有掉落物复制

    // 拾取动画 axe.anim 把 Circle 子物体的局部坐标写死了，动态生成时必须复刻这些值，否则图标会瞬移错位
    private static readonly Vector3 LOOT_ICON_LOCAL_POS = new Vector3(2.88f, 0.34f, 4.46804f);
    private static readonly Vector2 LOOT_COLLIDER_OFFSET = new Vector2(2.9265f, 0.287f);
    private static readonly float LOOT_COLLIDER_RADIUS = 0.335f;

    private void Awake()
    {
        EnsureLootAnimatorController();
    }

    /// <summary>
    /// 没有手动指定动画控制器时，从场景里第一个带 Animator 的 Loot 那里借用，
    /// 这样丢弃生成的掉落物能播和原掉落物一样的拾取动画，不用手动拖引用。
    /// </summary>
    private void EnsureLootAnimatorController()
    {
        if (lootAnimatorController != null)
            return;

        Loot[] loots = FindObjectsOfType<Loot>();
        foreach (Loot loot in loots)
        {
            if (loot.animator != null && loot.animator.runtimeAnimatorController != null)
            {
                lootAnimatorController = loot.animator.runtimeAnimatorController;
                Debug.Log($"拾取动画控制器已从场景掉落物借用: {lootAnimatorController.name}");
                return;
            }
        }
        Debug.LogWarning("没找到拾取动画控制器（axe.controller），丢弃物将没有拾取动画。可在 InventoryDropper 的 lootAnimatorController 字段手动指定。");
    }

    /// <summary>
    /// 丢弃一个物品：先在玩家脚边生成地面掉落物，再从背包扣除。
    /// 先生成再扣除，保证物品不会凭空消失；如果生成失败（没找到玩家）则直接返回。
    /// </summary>
    public void DropItem(ItemSlot slot)
    {
        Debug.Log($"DropItem 触发：slot={(slot == null ? "null" : slot.name)}, 物品={(slot == null || slot.itemSo == null ? "空" : slot.itemSo.itemName)}");

        if (slot == null || slot.itemSo == null || slot.quantity <= 0)
            return;

        if (player == null)
        {
            GameObject playerGo = GameObject.FindWithTag("Player");
            if (playerGo != null)
                player = playerGo.transform;
        }
        if (player == null)
        {
            Debug.LogWarning("丢弃失败：场景里找不到 Player 标签的物体，请在 InventoryDropper 的 player 字段手动指定。");
            return;
        }

        ItemSo item = slot.itemSo;
        SpawnLoot(item, 1);

        slot.quantity--;
        if (slot.quantity <= 0)
            slot.itemSo = null;
        slot.UpdateUI();
    }

    /// <summary>
    /// 动态生成一个地面掉落物，结构和场景里预放的 Loot 一致：
    /// 父物体挂 Loot 组件 + Trigger 碰撞体，子物体负责显示图标。
    /// </summary>
    private void SpawnLoot(ItemSo itemSo, int quantity)
    {
        // 目标：让"图标"落在玩家脚边。但图标是子物体，相对父物体有固定偏移，
        // 所以父物体要反向补偿这个偏移，图标才不会跑到别处。
        Vector3 iconWorldPos = player.position + new Vector3(dropOffset, 0f, 0f);
        Vector3 parentPos = iconWorldPos - LOOT_ICON_LOCAL_POS;

        GameObject lootGo = new GameObject(itemSo.itemName);
        lootGo.transform.position = parentPos;

        // 子物体：显示图标。名字必须是 "Circle"（动画绑定路径），局部坐标必须是动画写死的值
        GameObject icon = new GameObject("Circle");
        icon.transform.SetParent(lootGo.transform, false);
        icon.transform.localPosition = LOOT_ICON_LOCAL_POS;
        SpriteRenderer sr = icon.AddComponent<SpriteRenderer>();
        sr.sprite = itemSo.itemIcon;

        // 父物体：Trigger 碰撞体，偏移和半径复刻原掉落物，保证判定区和图标重合
        CircleCollider2D col = lootGo.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.offset = LOOT_COLLIDER_OFFSET;
        col.radius = LOOT_COLLIDER_RADIUS;

        // 父物体：Animator，挂上拾取动画控制器（axe.controller）
        Animator anim = null;
        if (lootAnimatorController != null)
        {
            anim = lootGo.AddComponent<Animator>();
            anim.runtimeAnimatorController = lootAnimatorController;
        }

        // 父物体：Loot 组件，负责发拾取事件
        Loot loot = lootGo.AddComponent<Loot>();
        loot.itemSo = itemSo;
        loot.quantity = quantity;
        loot.spriteRenderer = sr;
        loot.animator = anim;        // 挂上动画，重拾时会播 axe 动画
        loot.pickupDelay = 1f;       // 1 秒内不可捡，等玩家走开
    }
}
