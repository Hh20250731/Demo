using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class FloorTransition : MonoBehaviour
{
    [FormerlySerializedAs("bianjiemontens")]
    public Collider2D[] VerticalBoundaryColliders;
    [FormerlySerializedAs("bianjiemontenx")]
    public Collider2D[] HorizontalBoundaryColliders;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" )
        {
            foreach (Collider2D s in VerticalBoundaryColliders)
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
            
             foreach (Collider2D x in HorizontalBoundaryColliders)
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