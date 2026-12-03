using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBall : MonoBehaviour
{

    float speed = 10;

    public  
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
        //Should send the ball forward
        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("W was pressed");
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }

        //Will turn the ball left
        if (Input.GetKey(KeyCode.A)){
            Debug.Log("A was pressed");
            transform.Rotate(0f, -1f, 0f);
        }

        //Will turn the ball right
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("D was pressed");
            transform.Rotate(0f, 1f, 0f);

        }


        
    }
}
