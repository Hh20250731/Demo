using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerBow : MonoBehaviour
{
    [FormerlySerializedAs("lanchPoint")]
    public Transform LaunchPoint;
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
       float horizontal = Input.GetAxis("Horizontal");
       float vertical = Input.GetAxis("Vertical");
       if (horizontal != 0 || vertical != 0)
       {
           arrowDirection = new Vector2(horizontal, vertical).normalized;
       }
   }
    public void shoot()
    {
       Arrow arrow = Instantiate(arrowPrefab, LaunchPoint.position, Quaternion.identity).GetComponent<Arrow>();
        arrow.direction = arrowDirection;
    }

}
