using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager01 : MonoBehaviour
{
    public static int score;

    Text Scoretext;

    private void Awake()
    {
        score = 0;
        Scoretext = GetComponent<Text>();
    }

    private void Update()
    {
       Scoretext.text = "Score:" + score;
    }

}
