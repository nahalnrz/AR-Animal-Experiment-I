using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class RootMotionScript : MonoBehaviour {

    private GameObject targetObj;

    private Animator animController;
    private bool server;

    private Vector3 newPos;
    private Vector3 newDir;
    private Vector3 temp;

    public int animStateCount;
    public int animStateBound;

    public bool walk;
    public bool grab;
    public bool GrabSeparate;
    public bool Wash;
    public bool Wiggle;

    public bool TwoLegs;
    public bool PlayB;
    public bool Jump;
    public bool Smell;

    public bool PunchR;
    public bool Cry;
    public bool Roll;
    public bool SleepCry;
    public bool RollHit;

    private bool walkCheck;
    private bool audioCheck;
    public bool backToIdle;

    public AudioSource[] catAudio;

    void Start () {
        animController = GetComponent<Animator>();
        catAudio = GetComponents<AudioSource>();
    }

	void Update () {

        //walkCheck = GameObject.FindGameObjectWithTag("target").GetComponent<onPlaneScript>().onPlane;
        //if (GameObject.FindGameObjectWithTag("Player") && !checkState())
        //{
        //    targetObj = GameObject.Find("ClientCamera");
        //    temp = targetObj.transform.position - transform.position;
        //    newPos = new Vector3(targetObj.transform.position.x, transform.position.y, targetObj.transform.position.z);
        //    newDir = new Vector3(temp.x, 0, temp.z);
        //}

  
        targetObj = GameObject.Find("Target");
        if (targetObj) {
            temp = targetObj.transform.position - transform.position;
            newPos = new Vector3(targetObj.transform.position.x, transform.position.y, targetObj.transform.position.z);
            newDir = new Vector3(temp.x, 0, temp.z);
        }
        


        // The walk section
        if (walk)
        {
            //Debug.Log("enabling prewalkenabled");
            animController.SetBool("preWalkEnabled", true);

        }
        else
        {
            animController.SetBool("walkEnabled", false);
            animController.SetBool("preWalkEnabled", false);
        }

        if (animController.GetBool("preWalkEnabled"))
        {
            //Debug.Log("enabling walkEnabled");
            animController.SetBool("walkEnabled", true);

            if (animController.GetBool("walkEnabled"))
            {
                if (targetObj)
                {

                    transform.position = Vector3.MoveTowards(transform.position, newPos, animController.GetFloat("walkingSpeed") * Time.deltaTime);
                    transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir, animController.GetFloat("rotationSpeed") * Time.deltaTime, 0.0f));
                }

            }

        }

        // The grab section

        if (grab)
        {
            animController.SetTrigger("Grab");
            AnimatorStateInfo animInfo = animController.GetNextAnimatorStateInfo(0);
            if (animInfo.IsName("Idle"))
            {
                backToIdle = true;
                //Debug.Log("backToIdle is true");
            }
            else {

                backToIdle = false;
                //Debug.Log("backToIdle is false");
            }
        }
        // The grab separate section
        if (GrabSeparate)
        {
            if (checkState()) 
                GameObject.Find("grabSeparate").GetComponent<Toggle>().isOn = true;
            animController.SetBool("grabMid", true);
            GrabSeparate = AnimatorState("GrabSeparate");
        }
        else {
            animController.SetBool("grabMid", false);
            if (checkState())
                GameObject.Find("grabSeparate").GetComponent<Toggle>().isOn = false;
        }

        // The wash section

        if (Wash) {
            if (checkState())
                GameObject.Find("wash").GetComponent<Toggle>().isOn = true;
            animController.SetBool("Wash", true);
            Wash = AnimatorState("Wash");
        }
        if (!Wash) {
            //animStateCount = 0;
            animController.SetBool("Wash", false);
            if (checkState())
                GameObject.Find("wash").GetComponent<Toggle>().isOn = false;
        }

        // The Wiggle Section

        if (Wiggle)
        {
            if (checkState())
                GameObject.Find("wiggle").GetComponent<Toggle>().isOn = true;
            animController.SetBool("Wiggle", true);
            Wiggle = AnimatorState("Wiggle");
        }
        if (!Wiggle)
        {
            animController.SetBool("Wiggle", false);
            if (checkState())
                GameObject.Find("wiggle").GetComponent<Toggle>().isOn = false;
        }
        /////////////////////////////////////
        if (TwoLegs) {
            if (checkState())
                GameObject.Find("twoLeg").GetComponent<Toggle>().isOn = true;
            animController.SetBool("twoLegs", true);
            TwoLegs = AnimatorState("TwoLeg");
        }
        else
        {
            animController.SetBool("twoLegs", false);
            if (checkState())
                GameObject.Find("twoLeg").GetComponent<Toggle>().isOn = false;
        }

        if (PlayB)
        {
            if (checkState())
                GameObject.Find("playB").GetComponent<Toggle>().isOn = true;
            animController.SetBool("playB", true);
            PlayB = AnimatorState("PlayB");
        }
        if (!PlayB)
        {
            animController.SetBool("playB", false);
            if (checkState())
                GameObject.Find("playB").GetComponent<Toggle>().isOn = false;
        }

        if (Jump)
        {
            if (checkState())
                GameObject.Find("jump").GetComponent<Toggle>().isOn = true;
            animController.SetBool("jump", true);
            Jump = AnimatorState("Jump");
        }
        if(!Jump)
        {
            animController.SetBool("jump", false);
            if (checkState())
                GameObject.Find("jump").GetComponent<Toggle>().isOn = false;
        }
        if (Smell)
        {
            if (checkState())
                GameObject.Find("smell").GetComponent<Toggle>().isOn = true;
            animController.SetBool("smell", true);
            Smell = AnimatorState("Smell");
        }
        else {
            animController.SetBool("smell",false);
            if (checkState())
                GameObject.Find("smell").GetComponent<Toggle>().isOn = false;

        }

        /////////////////////
        if (PunchR)
        {
            if (checkState())
                GameObject.Find("punchR").GetComponent<Toggle>().isOn = true;
            animController.SetBool("punchR", true);
            PunchR = AnimatorState("PunchR");

        }
        if (!PunchR)
        {
            animController.SetBool("punchR", false);
            if (checkState())
                GameObject.Find("punchR").GetComponent<Toggle>().isOn = false;
        }

        if (Cry)
        {
            if (checkState())
                GameObject.Find("cry").GetComponent<Toggle>().isOn = true;
            animController.SetBool("cry", true);
            Cry = AnimatorState("Cry");


        }
        else
        {
            animController.SetBool("cry", false);
            if (checkState())
                GameObject.Find("cry").GetComponent<Toggle>().isOn = false;

        }

        if (SleepCry)
        {
            if (checkState())
                GameObject.Find("sleepCry").GetComponent<Toggle>().isOn = true;
            animController.SetBool("sleepCry", true);
            SleepCry = AnimatorState("SleepCry");


        }
        if (!SleepCry)
        {

            animController.SetBool("sleepCry", false);
            if (checkState())
                GameObject.Find("sleepCry").GetComponent<Toggle>().isOn = false;
        }

        if (Roll)
        {
            if (checkState())
                GameObject.Find("roll").GetComponent<Toggle>().isOn = true;
            animController.SetBool("roll", true);
            Roll = AnimatorState("Roll");

        }
        if (!Roll)
        {
            animController.SetBool("roll", false);
            if (checkState())
                GameObject.Find("roll").GetComponent<Toggle>().isOn = false;
        }

        if (RollHit)
        {
            if (checkState())
                GameObject.Find("rollHit").GetComponent<Toggle>().isOn = true;
            animController.SetBool("rollHit", true);
            RollHit = AnimatorState("RollHit");

        }
        if (!RollHit)
        {
            animController.SetBool("rollHit", false);
            if (checkState())
                GameObject.Find("rollHit").GetComponent<Toggle>().isOn = false;
        }

    }

    public bool AnimatorState(string animationName)
    {
        bool myBool;
        AnimatorStateInfo animInfo = animController.GetCurrentAnimatorStateInfo(0);
        if (animInfo.IsName(animationName + "Last")) {
            animStateCount++;
        }
        if (animStateCount > animStateBound)
        {
            myBool = false;
            animStateCount = 0;
            return myBool;
        }
        else {
            return true;
        }
        
    }
    public bool checkState()
    {
        
        server = !GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient;
        return server;
    }



}
