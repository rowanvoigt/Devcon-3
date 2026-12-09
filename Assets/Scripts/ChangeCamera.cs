using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCamera : MonoBehaviour
{

    public Camera overviewCamera;


    // Start is called before the first frame update
    void Start()
    {
        overviewCamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {

            overviewCamera.depth = 11;
                

        }
        if (Input.GetKeyUp(KeyCode.C)) { overviewCamera.depth = 0; }
    }
}
