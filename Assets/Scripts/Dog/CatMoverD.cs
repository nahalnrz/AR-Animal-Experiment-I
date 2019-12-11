using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatMoverD : MonoBehaviour
{ 
    public float horizontalSpeed = 2.0F;
    public float verticalSpeed = 2.0F;
    private bool check;

    void Update()
    {
        if (check) {
            float h = horizontalSpeed * Input.GetAxis("Mouse X");
            float v = verticalSpeed * Input.GetAxis("Mouse Y");
            transform.Rotate(v, h, 0);
        }
    }
    public void OnMouseDown()
    {
        //Debug.Log("in here");
        check = true;
    }
    public void OnMouseExit()
    {
        check = false;
        transform.eulerAngles = new Vector3 (0, 200, 0);
    }

}

