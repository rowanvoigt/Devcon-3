using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraReset : MonoBehaviour
{
    //Resets the camera so the player does not get nauseous   
    public Transform ball;
    public Vector3 offset;
    private Quaternion startingRotation;

    // Start is called before the first frame update
    void Start()
    {
        startingRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = ball.position + offset;
        transform.rotation = startingRotation;
    }
}
