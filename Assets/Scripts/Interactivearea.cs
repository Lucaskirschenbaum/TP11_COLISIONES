using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactivearea : MonoBehaviour
{
    public ScoreUIManager scoreUIMgr;
    public HealthUIManager healthUIMgr;
    
    void OnCollisionEnter(Collision col)
    {
    if(col.gameObject.CompareTag("Pickable"))
    {
            Destroy(col.gameObject);
            scoreUIMgr.AddPointAndupdateScore();
    }
    if(col.gameObject.CompareTag("Hurt"))
    {
        Destroy(col.gameObject);
        healthUIMgr.ReducePointAndUpdateHealth();

    }
    }
}
