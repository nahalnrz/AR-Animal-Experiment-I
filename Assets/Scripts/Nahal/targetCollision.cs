using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class targetCollision : MonoBehaviour {

    private Animator anim;
    public bool reachedTarget;

    void Start () {
        anim = GetComponent<Animator>();
    }


    public void OnTriggerStay(Collider other)
    {
        if (other.tag == "MainCamera" || other.tag == "Target") {
            //GameObject.Find("cat").GetComponent<RootMotionScript>().walk = false;
            if (GameObject.Find("walk")) {
                GameObject.Find("walk").GetComponent<Toggle>().isOn = false;
            }
            reachedTarget = true;
            //Debug.Log(reachedTarget);
            Debug.Log("in here");
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.tag == "MainCamera"|| other.tag == "Target")
        {
            reachedTarget = false;
            if (GameObject.Find("walk"))
            {
                GameObject.Find("walk").GetComponent<Toggle>().isOn = false;
            }
            //GameObject.Find("cat").GetComponent<RootMotionScript>().walk = true;
        }
    }
}
