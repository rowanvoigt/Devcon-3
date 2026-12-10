using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraReset : MonoBehaviour
{
    //Resets the camera so the player does not get nauseous   
    public GameObject ball;
    public Vector3 offset;
    private Quaternion startingRotation;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //Camera Vector3(8.98157597,3.20698595,0.285427034)
        //Ball Vector3(6.98999977,2.35599995,0.200000003)

        //Difference Vector3(1.9915762f, 0.850986f, 0.08542703f)
        offset = ball.transform.position + new Vector3(1.9915762f, 0.850986f, 0.08542703f);

        transform.position = offset;


    }
}
