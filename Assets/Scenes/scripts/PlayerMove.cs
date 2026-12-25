using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMove : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public float horizontal;
    public float vertical;
    private bool isknockback;
    public float stunTime=0.5f;
    [FormerlySerializedAs("player_combat")]
    public PlayerCombat playerCombat;
    private void Update()
    {
        if (Input.GetButtonDown("slash"))
            playerCombat.Attack();
    }
    void FixedUpdate()
    {
        if (isknockback==false)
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
        public void Flip()
    {

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
     public void Knockback(Transform enemy, float Force, float stunTime)
     {
         isknockback = true;
         Vector2 difference = (transform.position - enemy.position).normalized;
         rb.velocity = difference * Force;
         StartCoroutine(KnockbackCounter(stunTime));
     }
    IEnumerator KnockbackCounter(float stunTime)
         {
          yield return new WaitForSeconds(stunTime);
         rb.velocity = Vector2.zero;
         isknockback = false;
          }

}
