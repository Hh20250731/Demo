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

    public float arrowForce;
    public float arrowStunTime;

    void Start()
    {
        rb.velocity=direction* speed;
        Destroy(gameObject, Lifetime);
        RotateArrow();
    }
   private void RotateArrow()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation =Quaternion.Euler(new Vector3(0, 0, angle));
    }
    private void OnCollisionEnter2D(Collision2D colision)
    {
        if ((enemyLayer.value & (1 << colision.gameObject.layer)) > 0)// 位运算判断碰撞对象是否属于敌人层
        {
            colision.gameObject.GetComponent<EnemyHealth>().ChangeHealth(-damage);
            colision.gameObject.GetComponent<EnemyKnockback>().Knockback(transform,arrowForce,arrowStunTime );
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
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;

        transform.SetParent(target);
    }
}
