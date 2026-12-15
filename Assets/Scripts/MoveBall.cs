using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class MoveBall : MonoBehaviour
{

    float speed = 10;
    public float baseAcceleration; //This can be changed in unity
    float acceleration;
    bool isPressed = false;
    bool isJumping = false;

    bool gameWon = false;

    //Default values for reset
    Vector3 defaultPos = new Vector3(6.98999977f, 2.35599995f, 0.200000003f);
    Quaternion defaultRot = new Quaternion(0, -0.705402792f, 0, 0.708806694f);

    public float JumpHeight;

    //Used to move ball around
    float moveDistance = 0.04f;

    //Score in golf
    public float stroke;
    public float finalStrokeCount;
    Rigidbody rb;    
    
    //AudioSource Variable
    private AudioSource audioSource;

    public AudioClip golfballHit;
    public AudioClip hurt;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = baseAcceleration;
        rb = GetComponent<Rigidbody>();

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {


        //Should send the ball forward
        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("W was pressed");
            //transform.Translate(Vector3.forward * speed * Time.deltaTime);
            transform.position = new Vector3(transform.position.x - moveDistance, transform.position.y, transform.position.z);
        }
        //Used to slighly roll ball forward after press. Increase stroke count
        if (Input.GetKeyUp(KeyCode.W)){  stroke++; }


        //Will turn the ball left
        if (Input.GetKey(KeyCode.A)){
            Debug.Log("A was pressed");
            transform.position = new Vector3(transform.position.x, transform.position.y , transform.position.z - moveDistance);
        }
        if (Input.GetKeyUp(KeyCode.A)) { stroke++; }


        //Will turn the ball right
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("D was pressed");
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + moveDistance);
        }
        if (Input.GetKeyUp(KeyCode.D)) { stroke++; }


        //Should send the ball forward
        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("S was pressed");
            transform.position = new Vector3(transform.position.x + moveDistance, transform.position.y, transform.position.z);
        }
        if (Input.GetKeyUp(KeyCode.S)) { isPressed = true; stroke++; }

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
        if (Input.GetKeyUp(KeyCode.Space)) {stroke++;  }


        //Will reset the rotation
        if (Input.GetKey(KeyCode.E))
        {
            transform.rotation = defaultRot;
            rb.freezeRotation = true;
            
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            rb.freezeRotation = false;
            stroke += 1;      
        }

        //Will close the game
        if ((Input.GetKey(KeyCode.Escape))||(Input.GetKey(KeyCode.P)))
        {
            Application.Quit();
        }

        //Will reset the game
        if (Input.GetKey(KeyCode.R))
        {
            Debug.Log("R was pressed");
            rb.freezeRotation = false;
            transform.position = defaultPos;
            transform.rotation = defaultRot;
            stroke = 0;   
            gameWon = false;
        }
        if (Input.GetKeyUp(KeyCode.R))
        {
            rb.freezeRotation = false;
        }

        //Will count all to final score
        if (gameWon == false){ finalStrokeCount = stroke; }
        RollForward();        
        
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


    void OnCollisionEnter(Collision collision)
    {
        isJumping = false;
        if (collision.gameObject.CompareTag("FinalSpot"))
        {
            gameWon = true;
            audioSource.PlayOneShot(golfballHit);
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            
            audioSource.PlayOneShot(hurt);
        }
    }

    public bool IsGameWon(){
        return gameWon;
    }
}
