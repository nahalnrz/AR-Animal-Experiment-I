using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class onPlaneScript : MonoBehaviour {

    //private Animator anim;
    //public GameObject cat;

    //public bool onPlane;


    void Start () {
        //anim = cat.GetComponent<Animator>();
    }

    void update() {

        Vector3 pos = GameObject.FindGameObjectWithTag("MainCamera").transform.position;
        Quaternion rot = GameObject.FindGameObjectWithTag("MainCamera").transform.rotation;

        this.gameObject.transform.position = pos;
        this.gameObject.transform.rotation = rot;

    }

    //public void OnTriggerStay(Collider other)
    //{

    //    onPlane = true;
    //    anim.SetBool("onPlane", true);

    //}
    //public void OnTriggerExit(Collider other)
    //{
    //    onPlane = false;
    //    anim.SetBool("onPlane", false);
    //}
}
