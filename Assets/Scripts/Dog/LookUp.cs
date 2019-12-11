using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookUp : MonoBehaviour {

    public GameObject cat;
    private NetworkManager_Custom nmc;
    //private GameObject target1;
    private GameObject target2;

    private bool isClient;
    private bool animState;

	void Start () {
        animState = cat.GetComponent<RootMotionScriptD>().Walk;
        nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();

        //target1 = GameObject.Find("Target");
        target2 = GameObject.Find("ClientCamera");
	}
	
	
	void Update () {
        if (!nmc) {
            nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
        }
        isClient = nmc.isClient;

        //if (!target1) {
        //    target1 = GameObject.Find("Target");
        //}


        if (!target2) {
            target2 = GameObject.Find("ClientCamera");
        }


        if (animState)
        {
            //if (target1 && isClient)
            //{
            //    transform.LookAt(target1.transform);
            //}
            if (target2 && !isClient)
            {
                transform.LookAt(target2.transform);
            }
            //if (!target1 && !target2)
            //{
            //    target1 = GameObject.Find("Target");
            //    target2 = GameObject.Find("ClientCamera");
            //    Debug.Log("none of them are found");
            //}
            if (!target2)
            {
                target2 = GameObject.Find("ClientCamera");
                Debug.Log("none of them are found");
            }
        }
        else {
            transform.LookAt(transform.forward);
        }

	}
}
