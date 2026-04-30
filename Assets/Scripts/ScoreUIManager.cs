using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUIManager : MonoBehaviour
{
    public TextMeshProUGUI txtScore;

    public int score;

    // Start is called before the first frame update
    void Start()
    {
        txtScore.text = score.ToString();
    }
    public void AddPointAndupdateScore()
    {
        score ++;
        txtScore.text = score.ToString();
        if(score == 3){
            txtScore.text = "Ganaste";
        }
    }

}

   
