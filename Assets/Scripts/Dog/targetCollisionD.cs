using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class targetCollisionD : MonoBehaviour {

    private Animator anim;
    public RootMotionScriptD rmd;
    public gameControllerD gmd;

    public bool reachedTarget;
    public bool RT = true;
   

    public GameObject toggle1;
    public GameObject toggle2;

    

    void Start () {
        anim = GetComponent<Animator>();
        
    }

    public void Update()
    {
        toggle1.GetComponent<Toggle>().isOn = reachedTarget;
        toggle2.GetComponent<Toggle>().isOn = RT;


        //if (!RT)
        //{
        //    if (GameObject.Find("walkDog"))
        //    {
        //        GameObject.Find("walkDog").GetComponent<Toggle>().isOn = true;
        //    }
        //}

        //if (RT)
        //{
        //    if (GameObject.Find("walkDog"))
        //    {
        //        GameObject.Find("walkDog").GetComponent<Toggle>().isOn = false;
        //    }
        //}
    }


    public void OnTriggerStay(Collider other)
    {
        if (reachedTarget || gmd.allowCheck)
        {
            if (other.tag == "InFront" || other.tag == "Target2")
            {
                RT = true;
                if (RT)
                {
                    if (GameObject.Find("walkDog"))
                    {
                        GameObject.Find("walkDog").GetComponent<Toggle>().isOn = false;
                    }
                }
            }
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (reachedTarget || gmd.allowCheck) {
            if (other.tag == "InFront" || other.tag == "Target2")
            {
                RT = false;
                if (!RT)
                {
                    if (GameObject.Find("walkDog"))
                    {
                        GameObject.Find("walkDog").GetComponent<Toggle>().isOn = true;
                    }
                }

            }
        }

    }
    
}
