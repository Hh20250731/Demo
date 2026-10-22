using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_Bow : MonoBehaviour//monoBehavioir继承object
{
    public Transform lanchPoint;
    public GameObject arrowPrefab;
    private Vector2 arrowDirection;
    public float arrowCooldown;
    private float timer;
    public LayerMask enemyLayers;
   




    void Update()
    {
        timer -= Time.deltaTime;
        HandleAiming();
        if (Input.GetButtonDown("shoot") && timer <= 0)
        {
            shoot();
            timer = arrowCooldown;
        }
    }
   private void HandleAiming()
   {
       float hourizontal = Input.GetAxis("Horizontal");
       float vertical = Input.GetAxis("Vertical"); 
       if (hourizontal != 0 || vertical != 0)
       {
           arrowDirection = new Vector2(hourizontal, vertical).normalized;
       }
   }
    public void shoot()
    {
       arrow arrow = Instantiate(arrowPrefab, lanchPoint.position, Quaternion.identity).GetComponent<arrow>();//实例化箭矢,发射点，旋转恒定,拿到箭矢脚本
        arrow.direction = arrowDirection;      
    }
    
}

