using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lookATScript : MonoBehaviour
{

    private NetworkManager_Custom nmc;
    private GameObject target;

    private bool isClient;

    void Start()
    {
        nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
        target = GameObject.Find("ClientCamera");
    }


    void Update()
    {
        if (!nmc)
        {
            nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
        }
        isClient = nmc.isClient;



        if (!target)
        {
            target = GameObject.Find("ClientCamera");
        }
        if (target && isClient)
        {
            transform.LookAt(target.transform);
        }

        if (!target && isClient)
        {
            target = GameObject.Find("ClientCamera");
            Debug.Log("none of them are found");
        }

    }
}
