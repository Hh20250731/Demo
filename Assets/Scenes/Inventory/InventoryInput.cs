using UnityEngine;

/// <summary>
/// 输入分发：监听数字键，决定是"使用"还是"丢弃"，本身不改背包数据。
/// 按住修改键 + 数字 = 丢弃；单独数字 = 使用。
/// </summary>
[RequireComponent(typeof(InventoryManager))]
public class InventoryInput : MonoBehaviour
{
    [Header("按键设置")]
    public KeyCode dropModifierKey = KeyCode.Tab;
    public ShopOpen shopOpen;
    private InventoryManager inventory;
    private InventoryDropper dropper;

    public static ShopManager activeShop;// 商店打开时由 ShopOpen 事件写入，用于切换数字键行为

    private void Awake()
    {
        inventory = GetComponent<InventoryManager>();
        dropper = GetComponent<InventoryDropper>();
    }
    private void OnEnable()
    {
        ShopOpen.shopChanged += HandleShopChanged;
    }
    private void OnDisable()
    {
        ShopOpen.shopChanged -= HandleShopChanged;
    }
    public void HandleShopChanged(ShopManager shopManager, bool isOpen)
    {
        activeShop = isOpen ? shopManager : null;
    }

    private void Update()
    {
        bool modifierHeld = Input.GetKey(dropModifierKey);
        ItemSlot[] slots = inventory.itemSlots;
        // 数字键 1-7 对应 7 个槽位，主键盘与小键盘均可
        for (int i = 0; i < slots.Length && i < 7; i++)
        {
            bool alphaPressed = Input.GetKeyDown(KeyCode.Alpha1 + i);
            bool keypadPressed = Input.GetKeyDown(KeyCode.Keypad1 + i);
            bool numberPressed = alphaPressed || keypadPressed;
            if (numberPressed)
                Debug.Log($"检测到数字键 {i + 1}：主键盘={alphaPressed}, 小键盘={keypadPressed}, 修改键({dropModifierKey})={modifierHeld}");

            if (numberPressed && modifierHeld)
            {
                dropper.DropItem(slots[i]);// 修改键 + 数字 = 丢弃
            }
            else if (numberPressed&&activeShop==null)
            {
                inventory.UseItem(slots[i]);

            }
            else if (numberPressed&&activeShop != null)
            {

                if (activeShop != null)
                {
                    activeShop.SellItem(slots[i].itemSo);
                    slots[i].quantity--;
                    slots[i].UpdateUI();
                    if (slots[i].quantity <= 0)
                    {
                        slots[i].itemSo = null;
                        slots[i].UpdateUI();
                    }
                }
            }

        }
    }

}
