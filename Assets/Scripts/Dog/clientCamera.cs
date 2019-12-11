using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clientCamera : MonoBehaviour {

    public GameObject cat;
    private bool rayHit;
    public long hitCount;

	
	void FixedUpdate () {
        //Debug.Log("position: " + GameObject.FindWithTag("InFront").transform.position);
        //Debug.Log("Local position: " + GameObject.FindWithTag("InFront").transform.localPosition);

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward) , out hit)) {

            if (hit.collider.name == "cat")
            {
                hitCount++;
            }
        }
        Vector3 forward = transform.TransformDirection(Vector3.forward)*10;
       //Debug.DrawRay(transform.position, forward, Color.green);
    }
}
