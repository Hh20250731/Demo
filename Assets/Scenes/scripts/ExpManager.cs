using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ExpManager : MonoBehaviour
{
    public int currentExp;
    public int Level;
    public int expToNextLevel=10;
    public float expToLevelSpeed=1.5f;
    public Slider ExpSlider;
    public TMP_Text currentExpText;
    public int points=0;
    public static event Action<int> OnLevelUp;


    private void Start()
    {
        UpdateExpUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            GainExp(10);
        }
    }
    public void GainExp(int amount)
    {
        currentExp += amount;
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
            points++;

        }
        UpdateExpUI();
    }
    private void LevelUp()
    {
        Level++;
        currentExp -= expToNextLevel;
        expToNextLevel=Mathf.RoundToInt(expToNextLevel * expToLevelSpeed);
        OnLevelUp?.Invoke(1);//发出广播，方便其他脚本监听升级事件做出相应的处理
    }
    public void UpdateExpUI()
    {
        ExpSlider.maxValue = expToNextLevel;
        ExpSlider.value = currentExp;
        currentExpText.text = "Level:" + Level;
    }
}
