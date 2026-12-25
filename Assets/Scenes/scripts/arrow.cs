using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Arrow : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 direction= new Vector2(1, 0);
    [FormerlySerializedAs("lifeSpawn")]
    public float Lifetime;
    public float speed;
    public int damage;
    public LayerMask enemyLayer;
    public LayerMask obstacleLayer;
    public SpriteRenderer spriteRenderer;
   // public Sprite arrowSprite;
    public float arrowForce;
    public float arrowStunTime;

    void Start()
    {
        rb.velocity=direction* speed;
        Destroy(gameObject, Lifetime);
        RotateArrow();
    }
   private void RotateArrow()//旋转箭矢
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation =Quaternion.Euler(new Vector3(0, 0, angle));
    }
    private void OnCollisionEnter2D(Collision2D colision)//碰撞检测
    {
        if ((enemyLayer.value & (1 << colision.gameObject.layer)) > 0)//把数字1二进制左移6位，得到64，enemyLayer.value是64，64&64=64>0,说明碰撞的物体是敌人
        {
            colision.gameObject.GetComponent<EnemyHealth>().changeHealth(-damage);
            colision.gameObject.GetComponent<EnemyKnockback>().knockback(transform,arrowForce,arrowStunTime );
            AttachToTarget(colision.gameObject.transform);
        }
        else if ((obstacleLayer.value & (1 << colision.gameObject.layer)) > 0)
        {
          AttachToTarget(colision.gameObject.transform);
        }
        
    }
    private void AttachToTarget(Transform target)
    {
        // 先停住物理、关掉碰撞器，否则箭矢会被碰撞冲量弹开、还会继续推挤目标
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;//停止物理模拟
        GetComponent<Collider2D>().enabled = false;//关闭碰撞器,防止箭矢之间碰撞
        //spriteRenderer.sprite = arrowSprite;
        transform.SetParent(target);
    }
}
