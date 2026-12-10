using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayScore : MonoBehaviour
{
    private TextMeshProUGUI PlayerScore;

    public MoveBall player;
    public float finalScore;
    // Start is called before the first frame update
    void Start()
    {
        PlayerScore = transform.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerScore.text = "Strokes: " + player.stroke;

        if(player.IsGameWon() == true){     
            PlayerScore.text = "YOU HAVE WON - Stroke Count: " + player.finalStrokeCount;
        }
    }
}
