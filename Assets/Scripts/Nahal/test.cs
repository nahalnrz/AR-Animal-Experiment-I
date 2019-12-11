using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour {



    private Vector3 pos1;
    private Vector3 pos2;
    public float vel;
	void Start () {
        pos1 = transform.position;
	}
	

	void FixedUpdate () {

        pos2 = transform.position;
        vel = Mathf.Abs(Vector3.Distance(pos2,pos1)/Time.deltaTime);
        pos1 = pos2;
	}
}
