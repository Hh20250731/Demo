using UnityEngine;
using TMPro;

public class StarsUi : MonoBehaviour
{
    public GameObject[] startslot;//存放所有属性槽位的数组
    public CanvasGroup canvasGroup;
    public bool isStatsOpen;
    public skillui skillui;
    public ShopOpen shopOpen;

    private void Start()
    {
        UpdateAllsarts();
        isStatsOpen = false;

        if (skillui == null)
        {
            skillui = FindObjectOfType<skillui>(true);
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("openStats"))
        {
            if ( skillui.isSkillOpen == true)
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
        startslot[0].GetComponentInChildren<TMP_Text>().text = "攻击力:" + StarsManager.Instance.playerAttackDamage;//拿到子类，TMP_Text组件，修改文本内容
    }

    public void UpdateSpeed()
    {
        startslot[1].GetComponentInChildren<TMP_Text>().text = "速度:" + StarsManager.Instance.playerSpeed;
    }
    public void UpdateplayerAttackRange()
    {
        startslot[2].GetComponentInChildren<TMP_Text>().text = "攻击范围:" + StarsManager.Instance.playerAttackRange;
    }

    public void UpdateAttakSpeed()
    {
        startslot[3].GetComponentInChildren<TMP_Text>().text = "近战攻速:" + (1.1f -StarsManager.Instance.playerAttackCooldown);
    }

    public void UpdateAllsarts()
    {
        UpdateDamage();
        UpdateSpeed();
        UpdateplayerAttackRange();
        UpdateAttakSpeed();
    }
}
