using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

public class StarsUi : MonoBehaviour
{
    [FormerlySerializedAs("startslot")]
    public GameObject[] StatSlots;//存放所有属性槽位的数组
    public CanvasGroup canvasGroup;
    public bool isStatsOpen;
    public SkillUI SkillUI;
    public ShopOpen shopOpen;

    private void Start()
    {
        UpdateAllStats();
        isStatsOpen = false;

        if (SkillUI == null)
        {
            SkillUI = FindObjectOfType<SkillUI>(true);
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("openStats"))
        {
            if ( SkillUI.isSkillOpen == true)
                return;
            if(shopOpen.isShopOpen == true)
                return;
            if (isStatsOpen == false)
            {
                Time.timeScale = 0f;
                canvasGroup.alpha = 1f;
                isStatsOpen = true;
                canvasGroup.blocksRaycasts = true;
            }
            else if (isStatsOpen == true)
            {
                canvasGroup.alpha = 0f;
                isStatsOpen = false;
                canvasGroup.blocksRaycasts = false;
                Time.timeScale = 1f;
            }
        }
    }

    public void UpdateDamage()
    {
        StatSlots[0].GetComponentInChildren<TMP_Text>().text = "攻击力:" + StarsManager.Instance.playerAttackDamage;//拿到子类，TMP_Text组件，修改文本内容
    }

    public void UpdateSpeed()
    {
        StatSlots[1].GetComponentInChildren<TMP_Text>().text = "速度:" + StarsManager.Instance.playerSpeed;
    }
    public void UpdateplayerAttackRange()
    {
        StatSlots[2].GetComponentInChildren<TMP_Text>().text = "攻击范围:" + StarsManager.Instance.playerAttackRange;
    }

    public void UpdateAttakSpeed()
    {
        StatSlots[3].GetComponentInChildren<TMP_Text>().text = "近战攻速:" + (1.1f -StarsManager.Instance.playerAttackCooldown);
    }

    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
        UpdateplayerAttackRange();
        UpdateAttakSpeed();
    }
}
