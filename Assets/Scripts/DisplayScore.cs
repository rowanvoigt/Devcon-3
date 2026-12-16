using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayScore : MonoBehaviour
{
    private TextMeshProUGUI PlayerScore;

    public MoveBall player;
    public float finalScore;
    bool showControls = true;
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

        if (showControls == true)
        {
            PlayerScore.text = "Controls \n A - Move left \n W - Move forwards  \n D - Move Right \n S - Move Back \n Space - Jump \n R - Reset Game \n C - View whole course \n ESC - Exit \n PRESS C TO BEGIN";
        }
        if (Input.GetKeyUp(KeyCode.C)) { showControls = false; }




    }
}
