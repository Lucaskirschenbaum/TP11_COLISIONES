using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactivearea : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
    if(col.gameObject.CompareTag("Pickable"))
    {
            Destroy(col.gameObject);
    }
    }
}
