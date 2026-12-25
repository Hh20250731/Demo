using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorTransition : MonoBehaviour
{
    public Collider2D[] bianjiemontens;
    public Collider2D[] bianjiemontenx;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" )
        {
            foreach (Collider2D s in bianjiemontens)
            {
                if (s.enabled == true)
                {
                    s.enabled = false;
                }
                else if (s.enabled == false)
                {
                    s.enabled = true;
                }
            }
            
             foreach (Collider2D x in bianjiemontenx)
              {
                 if (x.enabled == false)
                 {
                        x.enabled = true;
                  }
                else if (x.enabled == true)
                {
                    x.enabled = false;
                }
              }            


            collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 15;
        }
    }
}