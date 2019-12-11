using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gazeController : MonoBehaviour {
    // this script controlls the camera by left and right arrows, calculates acceleration/speed of the camera
    //!! the acc/velocity part should be added to the head in the later versions.
    public float rotationSpeed = 50f;
    public float translationSpeed = 5f;
    Vector3 initPos;
    Vector3 initRot;
    //public GameObject blankScreen;
    //private float refAngle;

    void Start()
    {
       
        initRot = transform.eulerAngles;
        initPos = transform.position;
        //blankScreen.SetActive(false);

    }


    void Update()
    {
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed;
        float translation = Input.GetAxis("Vertical") * translationSpeed;
        rotation *= Time.deltaTime;
        translation *= Time.deltaTime;
        transform.Translate(0, 0, rotation);
        transform.Translate(0, translation, 0);
        //Debug.Log(transform.eulerAngles.y);
        //float yaw = transform.eulerAngles.y;
        //float angleChange = yaw - refAngle;
        //refAngle = yaw;
        //Debug.Log("yaw: " + yaw);
        //Debug.Log("refAngle: " + refAngle);
        //Debug.Log("angleChange: " + angleChange);


    }
}
