using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class RootMotionScriptD : MonoBehaviour {

    private GameObject targetObj;
    private GameObject targetObj2;
    public GameObject foodBowl;
    public GameObject waterBowl;
  

    private Animator animController;
    private SkinnedMeshRenderer rend;
    private bool server;

    private Vector3 newPos;
    private Vector3 newDir;
    private Vector3 temp;

    private Vector3 newPos2;
    private Vector3 newDir2;
    private Vector3 temp2;

    public int animStateCount;
    public int animStateBound;

    public bool Walk;
    public bool IdleMouthOpen;
    public bool IdleMouthClosed;
    public bool IdleLong;
    public bool Jump;
    public bool Sniff;
    public bool Scratch;
    public bool SitLong;
    public bool LayLong;
    public bool Hit;
    public bool WalkDog;
    public bool Bark;
    public bool Eat;
    public bool Drink;
    public bool Dig;

    private bool walkCheck1;
    private bool walkCheck2;
    private bool audioCheck;
    public bool backToIdle;

    public float timeLim = 1.6f;
    private float timer;
    private float timer2;
    public float dist = 4f;

    public float emotionLim = 1.5f;
    private float emotionTimer;
    private bool emotionCheck;
    public int blendVal = 200;
    public float vel;

    public float foodLim;
    private float foodTimer;
    public float drinkLim;
    private float drinkTimer;
    private bool drinkCheck;
    private bool eatCheck;

    public AudioSource[] catAudio;


    public Vector3 offset;
    public GameObject Gems;
    private bool gemCheck;

    private float happyLim = 1.5f;
    private float happyTimer;
    private bool happyCheck;

    void Start () {
        animController = GetComponent<Animator>();
        catAudio = GetComponents<AudioSource>();
        rend = GetComponentInChildren<SkinnedMeshRenderer>();
    }

    void Update() {
        //getting client speed for dog's speed

        //if (checkState())
        //{
        //    if (vel > 0.3 )
        //    {
        //        animController.SetFloat("walkingSpeed", vel);
        //    }
        //    else {
        //        animController.SetFloat("walkingSpeed", 0.3f);
        //    }
 
        //}
        //if(!checkState()) {
        //    vel = GameObject.Find("ClientCamera").GetComponent<test>().vel;
        //    if (vel > 0.3)
        //    {
        //        animController.SetFloat("walkingSpeed", vel);
        //    }
        //    else
        //    {
        //       // animController.SetFloat("walkingSpeed", 0.2f);
        //    }
        //}

        targetObj = GameObject.Find("Target");
        if (targetObj)
        {
            temp = targetObj.transform.position - transform.position;
            newPos = new Vector3(targetObj.transform.position.x, transform.position.y, targetObj.transform.position.z);
            newDir = new Vector3(temp.x, 0, temp.z);
        }
        //This part is added for the second target for walk the dog
        targetObj2 = GameObject.Find("Target_");
        if (targetObj2)
        {
            temp2 = targetObj2.transform.position - transform.position;
            newPos2 = new Vector3(targetObj2.transform.position.x, transform.position.y, targetObj2.transform.position.z);
            newDir2 = new Vector3(temp2.x, 0, temp2.z);
        }

        //The walk section(the old dog 3 / 4 / 2018)
        if (Walk)
        {
            animController.SetBool("Walk", true);
            timer += Time.deltaTime;
            if (timer > timeLim)
            {
                walkCheck1 = true;
                timer = 0;
            }
        }
        else
        {
            animController.SetBool("Walk", false);
            walkCheck1 = false;
            timer = 0;
        }
        if (walkCheck1)
        {
            if (animController.GetBool("Walk"))
            {
                if (targetObj)
                {
                    if (Vector3.Distance(transform.position, targetObj.transform.position) > dist)
                    {
                        transform.position = Vector3.MoveTowards(transform.position, newPos, animController.GetFloat("walkingSpeed") * Time.deltaTime);
                        transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir, animController.GetFloat("rotationSpeed") * Time.deltaTime, 0.0f));
                    }
                    else {
                        GameObject.Find("walk").GetComponent<Toggle>().isOn = false;
                    }
            }
        }

        }

        //walk dog section
        if (WalkDog)
        {
            animController.SetBool("WalkDog", true);
            timer2 += Time.deltaTime;
            if (timer2 > timeLim)
            {
                walkCheck2 = true;
                timer2 = 0;
            }
        }
        else
        {
            animController.SetBool("WalkDog", false);
            walkCheck2 = false;
            timer2 = 0;
        }
        if (walkCheck2)
        {
            if (animController.GetBool("WalkDog"))
            {
                if (targetObj2)
                {

                    transform.position = Vector3.MoveTowards(transform.position, newPos2, animController.GetFloat("walkingSpeed") * Time.deltaTime);
                    transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir2, animController.GetFloat("rotationSpeed") * Time.deltaTime, 0.0f));
                }
            }
        }
        // hit
        if (Hit) {
            if (checkState()) {
                GameObject.Find("hit").GetComponent<Toggle>().isOn = true;
            }
            animController.SetBool("Hit", true);
            rend.SetBlendShapeWeight(2,blendVal);
            animStateBound = 80;
            Hit = AnimatorState("Hit");
            emotionCheck = true;
        }
            else {
                animController.SetBool("Hit", false);
            if (checkState())
                    GameObject.Find("hit").GetComponent<Toggle>().isOn = false;
            }

        if (emotionCheck) {
            emotionTimer += Time.deltaTime;
            if (emotionTimer > emotionLim) {
                rend.SetBlendShapeWeight(2, blendVal--);
                if (rend.GetBlendShapeWeight(2) <= 0) {
                    emotionCheck = false;
                    rend.SetBlendShapeWeight(2, 0);
                    blendVal = 200;
                    emotionTimer = 0;

                }
            }
        }

        //bark 
        if (Bark) {
            if (checkState()) {
                GameObject.Find("bark").GetComponent<Toggle>().isOn = true;
            }
            animController.SetBool("Bark", true);
            animStateBound = 200;
            Bark = AnimatorState("Bark");
        }
        else
        {
            animController.SetBool("Bark",false);
            if (checkState()) {
                GameObject.Find("bark").GetComponent<Toggle>().isOn = false;
            }
        }
            // idle mouth open
            if (IdleMouthOpen) {
            if (checkState()) {
                GameObject.Find("idleMouthOpen").GetComponent<Toggle>().isOn = true;
            }
            animController.SetBool("IdleMouthOpen", true);
            animStateBound = 200;
            IdleMouthOpen = AnimatorState("IdleMouthOpen");

            }
            else {
                animController.SetBool("IdleMouthOpen", false);
            if (checkState())
                    GameObject.Find("idleMouthOpen").GetComponent<Toggle>().isOn = false;
            }

            //Idle Long
            if (IdleLong) {
                if (checkState())
                    GameObject.Find("idleLong").GetComponent<Toggle>().isOn = true;
                animController.SetBool("IdleLong", true);
            animStateBound = 400;
            IdleLong = AnimatorState("IdleLong");

            }
            else {
                animController.SetBool("IdleLong", false);
            if (checkState())
                    GameObject.Find("idleLong").GetComponent<Toggle>().isOn = false;
            }
            //Idle mouth closed
            if (IdleMouthClosed) {
                if (checkState())
                    GameObject.Find("idleMouthClosed").GetComponent<Toggle>().isOn = true;
                IdleLong = false;
                IdleMouthOpen = false;
                Scratch = false;
                Sniff = false;
                Walk = false;
                Jump = false;
                SitLong = false;
                LayLong = false;
                Hit = false;
            }
            //Jump
            if (Jump) {
                if (checkState())
                    GameObject.Find("jump").GetComponent<Toggle>().isOn = true;
                animController.SetBool("Jump", true);
            animStateBound = 80;
            Jump = AnimatorState("Jump");
            }
            else {
                animController.SetBool("Jump", false);
            if (checkState())
                    GameObject.Find("jump").GetComponent<Toggle>().isOn = false;
            }
            //scratch
            if (Scratch) {
                if (checkState())
                    GameObject.Find("scratch").GetComponent<Toggle>().isOn = true;
                animController.SetBool("Scratch", true);
            animStateBound = 400;
            Scratch = AnimatorState("Scratch");
            }
            else {
                animController.SetBool("Scratch", false);
            if (checkState())
                    GameObject.Find("scratch").GetComponent<Toggle>().isOn = false;
            }
            //sniff
            if (Sniff) {
                if (checkState())
                    GameObject.Find("sniff").GetComponent<Toggle>().isOn = true;
                animController.SetBool("Sniff", true);
            animStateBound = 400;
            Sniff = AnimatorState("Sniff");
            }
            else {
                animController.SetBool("Sniff", false);
            if (checkState())
                    GameObject.Find("sniff").GetComponent<Toggle>().isOn = false;
            }
            //sitLong
            if (SitLong) {
                if (checkState())
                    GameObject.Find("sitLong").GetComponent<Toggle>().isOn = true;
                animController.SetBool("SitLong", true);
            animStateBound = 400;
            SitLong = AnimatorState("SitLong");
            }
            else {
                animController.SetBool("SitLong", false);
            if (checkState())
                    GameObject.Find("sitLong").GetComponent<Toggle>().isOn = false;
            }
            //lay long
            if (LayLong) {
                if (checkState())
                    GameObject.Find("layLong").GetComponent<Toggle>().isOn = true;
                animController.SetBool("LayLong", true);
            animStateBound = 400;
            LayLong = AnimatorState("LayLong");
            }
            else {
                animController.SetBool("LayLong", false);
            if (checkState())
                    GameObject.Find("layLong").GetComponent<Toggle>().isOn = false;
            }
        //Eat
        if (Eat)
        {
            if (checkState())
                GameObject.Find("eat").GetComponent<Toggle>().isOn = true;
            foodBowl.SetActive(true);
            animController.SetBool("Eat", true);
            animStateBound = 400;
            Eat = AnimatorState("Eat");
            foodTimer = 0;
            eatCheck = true;

        }
        else {
            animController.SetBool("Eat", false);
            if (eatCheck)
            {
                foodTimer += Time.deltaTime;
                if (foodTimer > foodLim)
                {
                    foodBowl.SetActive(false);
                    eatCheck = false;
                }

            }

            if (checkState())
                GameObject.Find("eat").GetComponent<Toggle>().isOn = false;

        }
        //Drink
        if (Drink)
        {
            if (checkState())
                GameObject.Find("drink").GetComponent<Toggle>().isOn = true;
            waterBowl.SetActive(true);
            animController.SetBool("Drink", true);
            animStateBound = 400;
            drinkTimer = 0;
            drinkCheck = true;
            Drink = AnimatorState("Drink");

        }
        else
        {
            animController.SetBool("Drink", false);
            if (drinkCheck) {
                drinkTimer += Time.deltaTime;
                if (drinkTimer>=drinkLim) {
                    waterBowl.SetActive(false);
                    drinkCheck = false;
                }

            }
            if (checkState())
                GameObject.Find("drink").GetComponent<Toggle>().isOn = false;

        }
        //Dig
        if (Dig)
        {
            if (checkState())
                GameObject.Find("dig").GetComponent<Toggle>().isOn = true;
            animController.SetBool("Dig", true);
            animStateBound = 200;
            Dig = AnimatorState("Dig");
            gemCheck = true;
            rend.SetBlendShapeWeight(1, blendVal);

        }
        else
        {
            if (gemCheck) {
                Gems.SetActive(true);
                happyCheck = true;
                gemCheck = false;
            }
            animController.SetBool("Dig", false);
            if (checkState())
                GameObject.Find("dig").GetComponent<Toggle>().isOn = false;
        }

        if (happyCheck)
        {
            happyTimer += Time.deltaTime;
            if (happyTimer > happyLim)
            {
                rend.SetBlendShapeWeight(1, blendVal--);
                if (rend.GetBlendShapeWeight(1) <= 0)
                {
                    happyCheck = false;
                    Gems.SetActive(false);
                    rend.SetBlendShapeWeight(1, 0);
                    blendVal = 200;
                    happyTimer = 0;
                }
            }
        }


    }


    public bool AnimatorState(string animationName)
    {
        bool myBool;
        AnimatorStateInfo animInfo = animController.GetCurrentAnimatorStateInfo(0);
        if (animInfo.IsName(animationName + "Last")) {
            animStateCount++;
        }
        //if (animationName == "Hit") {
        //    animStateBound = 80;
        //}
        //if (animationName == "Jump") {
        //    animStateBound = 80;
        //}
        //if (animationName == "Bark") {
        //    animStateBound = 200;
        //}
        //else {

        //    animStateBound = 400;
        //}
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
