using UnityEngine;



/// <summary>
/// 输入分发：监听数字键，决定是"使用"还是"丢弃"，本身不改背包数据。
/// 按住修改键 + 数字 = 丢弃；单独数字 = 使用。
/// </summary>
[RequireComponent(typeof(InventoryManager))]
public class InventoryInput : MonoBehaviour
{
    [Header("按键设置")]
    public KeyCode dropModifierKey = KeyCode.Tab;  //公开字段，允许在Inspector面板中设置修改键，默认是Tab键
    public ShopOpen shopOpen; //公开字段，允许在Inspector面板中设置商店打开组件
    private InventoryManager inventory;
    private InventoryDropper dropper;
  
    public static ShopManager activeShop;//用于在商店界面持有物品，方便把购买的道具加入背包



    private void Awake()
    {
        inventory = GetComponent<InventoryManager>();//自动获取 InventoryManager 组件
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
        bool modifierHeld = Input.GetKey(dropModifierKey);//检测修改键是否按下
        ItemSlot[] slots = inventory.itemSlots;
        //数字键 1-7 依次对应物品栏的 7 个槽位，主键盘和小键盘都支持
        for (int i = 0; i < slots.Length && i < 7; i++)
        {
            bool alphaPressed = Input.GetKeyDown(KeyCode.Alpha1 + i);
            bool keypadPressed = Input.GetKeyDown(KeyCode.Keypad1 + i);//检测小键盘数字键是否按下
            bool numberPressed = alphaPressed || keypadPressed;
            if (numberPressed)
                Debug.Log($"检测到数字键 {i + 1}：主键盘={alphaPressed}, 小键盘={keypadPressed}, 修改键({dropModifierKey})={modifierHeld}");

            if (numberPressed && modifierHeld)
            {
                dropper.DropItem(slots[i]);//修改键 + 数字：丢弃对应槽位
            }
            else if (numberPressed&&activeShop==null)
            {
                inventory.UseItem(slots[i]);//单独数字：使用物品
              
            }
            else if (numberPressed&&activeShop != null)
            {

                if (activeShop != null)
                {
                    activeShop.SellItem(slots[i].itemSo);//单独数字：出售物品，价格由 ShopManager 从 ItemSo 读取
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
