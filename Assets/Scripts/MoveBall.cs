using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MoveBall : MonoBehaviour
{

    float speed = 10;
    public float baseAcceleration; //This can be changed in unity
    float acceleration;
    bool isPressed = false;
    bool isJumping = false;

    public float JumpHeight;

    //Score in golf
    public float stroke;

    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        acceleration = baseAcceleration;
        rb = GetComponent<Rigidbody>();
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

        //Used to slighly roll ball forward after press. Increase stroke count
        if (Input.GetKeyUp(KeyCode.W)){ isPressed = true; stroke++; }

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

        //Jump physics
        //Help from https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/transform/translate
        // and https://stackoverflow.com/questions/58377170/how-to-jump-in-unity-3d
        if ((Input.GetKey(KeyCode.Space)) && (isJumping == false))
        {
            Debug.Log("Space was pressed");
            rb.AddForce(Vector3.up * JumpHeight, ForceMode.Impulse);
            isJumping = true;
        }

        //Increase stroke count on jump
        if (Input.GetKeyUp(KeyCode.Space)) {stroke++; }

        RollForward();
        SetSpeed();
        
        
    }

    /// <summary>
    /// This will roll the ball slightly forward to create a sense of speed to slow down instead of coming to dead stop
    /// </summary>
    void RollForward(){
        if(isPressed == true && acceleration > 0)
        {
            transform.Translate(Vector3.forward * acceleration * Time.deltaTime);
            acceleration -= 0.1f;
        }
        else if (acceleration <= 0){ isPressed = false; acceleration = baseAcceleration; }
    }

    /// <summary>
    /// Allows the player to set their speed
    /// </summary>
    void SetSpeed(){
        if (Input.GetKey(KeyCode.E))
        {
            Debug.Log("E was pressed");
            if (speed == 3){ speed = 1; }
            if (speed == 2){ speed = 3; }
            if (speed == 1) { speed = 2; }
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        isJumping = false;
    }
}
