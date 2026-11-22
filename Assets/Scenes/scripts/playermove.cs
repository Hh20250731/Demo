using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class playermove : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public float horizontal;
    public float vertical;
    private bool isknockback;
    public float stunTime=0.5f;
    public player_combat player_combat;//引用攻击脚本
    private void Update()
    {
        if (Input.GetButtonDown("slash"))
            player_combat.Attack();
    }
    void FixedUpdate()
    {
        if (isknockback==false)//非击退
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
            anim.SetFloat("horizontal", Mathf.Abs(horizontal));
            anim.SetFloat("vertical", Mathf.Abs(vertical));
            Vector2 move = new Vector2(horizontal, vertical);

            rb.velocity = move.normalized * StarsManager.Instance.playerSpeed;
        }
        if (horizontal <0&&transform.localScale.x>0||horizontal >0&&transform.localScale.x<0)

        {
            Flip();
        }        
    }
        public void Flip()//翻转函数
    {
       
        Vector3 scale = transform.localScale;//获取当前物体的缩放值
        scale.x *= -1;
        transform.localScale = scale;//将缩放值赋给物体，实现翻转
    }
     public void knockback(Transform enemy, float Force, float stunTime)//击退函数
     {
         isknockback = true;
         Vector2 difference = (transform.position - enemy.position).normalized;
         rb.velocity = difference * Force;
         StartCoroutine(knockbackcounter(stunTime));
     }
    IEnumerator knockbackcounter(float stunTime)//协程
         { 
          yield return new WaitForSeconds(stunTime);
         rb.velocity = Vector2.zero;
         isknockback = false;
          }



}
