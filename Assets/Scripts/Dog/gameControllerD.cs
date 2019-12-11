using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class gameControllerD : MonoBehaviour {

    public GameObject cat;
    public GameObject anchorObj;
    private GameObject walkTarget;
    private GameObject shield;
    private GameObject Lightning;

    public Texture2D[] texArray;
    private Renderer rend;

    private bool reachedTarget;
    private bool backToIdle;
    private bool getTrans;
    private bool setTrans;
    private bool client;
    private bool msgCheck;
    public long rayCastHit;
    public bool allowCheck;
    private bool beep;
    public bool silent;

    public InputField posText;
    public InputField rotText;
    public InputField animationSpeed;

    public float vel;

    private Vector3 posVector;
    private Vector3 rotVector;
    private Vector3 posTemp;
    private Vector3 rotTemp;
    private bool anchorCheck;

    private bool[] val = { true, false, false, false, false, false, false };
    private bool seqCheck;
    private string[] seqName_1 = { "SitLong", "IdleMouthOpen", "IdleLong"};
    private string[] seqName_2 = { "SitLong", "Scratch", "LayLong", "IdleMouthOpen"};
    private string[] seqName_3 = { "LayLong", "IdleLong", "SitLong"};
    private string[] seqName_4 = { "IdleLong", "SitLong", "Scratch" };
    private int intCheck;

    private AudioSource[] catAudio;
    private AudioSource gcAudio;

    private void Start()
    {
        rend = GameObject.Find("Beagle").GetComponent<Renderer>();
        catAudio = cat.GetComponents<AudioSource>();
        gcAudio = this.gameObject.GetComponent<AudioSource>();
        //walkTarget = GameObject.Find("targetbox");

    }
    private void Update()

    {
        reachedTarget = cat.GetComponent<targetCollisionD>().reachedTarget;
        backToIdle = cat.GetComponent<RootMotionScriptD>().backToIdle;

        //if (!walkTarget && client) {
        //    walkTarget = GameObject.Find("targetbox");
        //}

        //if (gcAudio.isPlaying)
        //{
        //    beep = true;
        //}
        //else {
        //    beep = false;
        //}

        if (getTrans)
        {
            posTemp = cat.transform.position;
            rotTemp = cat.transform.eulerAngles;
            getTrans = false;
        }
        if (setTrans)
        {
            cat.transform.position = posTemp;
            cat.transform.eulerAngles = rotTemp;
            setTrans = false;
        }

        if (GameObject.Find("walkAllow")) {
   
            if (!GameObject.Find("walkAllow").GetComponent<Toggle>().isOn)
            {
      
                GameObject.Find("walkDog").GetComponent<Toggle>().isOn = false;
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                if (!checkState())
                {
                    networkObj.SendMessage("MessageToClient", "setAllowFalse");
                }
            }
            else {
     
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                if (!checkState())
                {
                    networkObj.SendMessage("MessageToClient", "setAllowTrue");
                }
            }
        }

      
        if (!checkState()) {
            
            if (GameObject.Find("walkAllow").GetComponent<Toggle>().isOn)
            {
             
                allowCheck = true;
            }
            else
            {

                allowCheck = false;
            }
        }


        if (GameObject.Find("ClientCamera"))
        {
          
                rayCastHit = GameObject.Find("ClientCamera").GetComponent<clientCamera>().hitCount;
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                if (networkObj) {
                    networkObj.SendMessage("MessagefromClient", "setRayHitTrue");
                }
                              
            }
    }



    //**************General********************

    public void setAllowFalse() {
        allowCheck = false;
        cat.GetComponent<targetCollisionD>().reachedTarget = false;
    }
    public void setAllowTrue()
    {
        allowCheck = true;
        cat.GetComponent<targetCollisionD>().reachedTarget = true;
    }

    public bool checkState() {

        client = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient;
        return client;
    }

    public void writeMessage(string log) {

        if (!client)
        {
            GameObject board = GameObject.Find("messageBoard");
            board.SendMessage("message", log);
        }
    }

    public void messageCarrier(string methodName)
    {
        GameObject GCObject = GameObject.FindGameObjectWithTag("GC");
        GCObject.SendMessage(methodName);
    }
    /*************Logging***********************/
    public void setRayHitTrue() {

        rayCastHit = GameObject.Find("ClientCamera").GetComponent<clientCamera>().hitCount;
    }
    public void setRayHitFalse() {
        rayCastHit = GameObject.Find("ClientCamera").GetComponent<clientCamera>().hitCount;
    }


    //**************Texture*********************
    public void tex0()
    {
        rend.material.SetTexture("_MainTex", texArray[0]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState()) {
            networkObj.SendMessage("MessageToClient", "tex0");
        }
    }
    public void tex1()
    {
        rend.material.SetTexture("_MainTex", texArray[1]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex1");
        }
    }
    public void tex2()
    {
        rend.material.SetTexture("_MainTex", texArray[2]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex2");
        }
    }
    public void tex3()
    {
        rend.material.SetTexture("_MainTex", texArray[3]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex3");
        }
    }
    public void meshActive() {
        if (GameObject.Find("active").GetComponent<Toggle>().isOn) {
            cat.GetComponentInChildren<SkinnedMeshRenderer>().enabled = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setMeshTrue");
        }
        else {
            cat.GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setMeshFalse");
        }
    }

    public void setMeshTrue() {
        cat.GetComponentInChildren<SkinnedMeshRenderer>().enabled = true;
    }

    public void setMeshFalse() {
        cat.GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
    }


    //target mesh active
    public void targetMeshActive()
    {
        if (GameObject.Find("targetBox").GetComponent<Toggle>().isOn)
        {
            //walkTarget.GetComponentInChildren<MeshRenderer>().enabled = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setTargetMeshTrue");
        }
        else
        {
            //walkTarget.GetComponentInChildren<MeshRenderer>().enabled = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setTargetMeshFalse");
        }
    }

    public void setTargetMeshTrue()
    {
        GameObject.Find("targetbox").GetComponent<MeshRenderer>().enabled = true;
    }

    public void setTargetMeshFalse()
    {
        GameObject.Find("targetbox").GetComponent<MeshRenderer>().enabled = false;
    }

    /************Behavior*****************/
    /************Play********************/


    //Walk
    public void walkEnabled() {

        if (GameObject.Find("walk").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScriptD>().Walk = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWalkTrue");
            }
                
        }
        else
        {
            cat.GetComponent<RootMotionScriptD>().Walk = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWalkFalse");
            }
               
        }

    }

    public void setWalkTrue() {
        cat.GetComponent<RootMotionScriptD>().Walk = true;
    }

    public void setWalkFalse() {
        cat.GetComponent<RootMotionScriptD>().Walk = false;
    }

    //Jump
    public void jumpEnabled()
    {
        if (GameObject.Find("jump").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScriptD>().Jump = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setJumpTrue");
        }
        else
        {
            //breathe();
            cat.GetComponent<RootMotionScriptD>().Jump = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setJumpFalse");
        }

    }
    public void setJumpTrue()
    {

        cat.GetComponent<RootMotionScriptD>().Jump = true;

    }

    public void setJumpFalse()
    {
        cat.GetComponent<RootMotionScriptD>().Jump = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Scratch
    public void scratchEnabled() {
        if (GameObject.Find("scratch").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().Scratch = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setScratchTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().Scratch = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setScratchFalse");
        }

    }
    public void setScratchTrue() {
        cat.GetComponent<RootMotionScriptD>().Scratch = true;

    }

    public void setScratchFalse() {
        cat.GetComponent<RootMotionScriptD>().Scratch = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Sniff
    public void sniffEnabled() {
        if (GameObject.Find("sniff").GetComponent<Toggle>().isOn) {
            //Sniff();
            cat.GetComponent<RootMotionScriptD>().Sniff = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSniffTrue");
        }
        else {
            //breathe();
            cat.GetComponent<RootMotionScriptD>().Sniff = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSniffFalse");
        }

    }
    public void setSniffTrue() {
        Sniff();
        cat.GetComponent<RootMotionScriptD>().Sniff = true;
    }

    public void setSniffFalse() {
        breathe();
        cat.GetComponent<RootMotionScriptD>().Sniff = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Idle Mouth Open
    public void idleMouthOpenEnabled() {
        if (GameObject.Find("idleMouthOpen").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().IdleMouthOpen = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleMouthOpenTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().IdleMouthOpen = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleMouthOpenFalse");
        }

    }
    public void setIdleMouthOpenTrue() {
        cat.GetComponent<RootMotionScriptD>().IdleMouthOpen = true;
    }

    public void setIdleMouthOpenFalse() {
        cat.GetComponent<RootMotionScriptD>().IdleMouthOpen = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Idle Mouth Closed
    public void idleMouthClosedEnabled() {
        if (GameObject.Find("idleMouthClosed").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().IdleMouthClosed = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleMouthClosedTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().IdleMouthClosed = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleMouthClosedFalse");
        }

    }
    public void setIdleMouthClosedTrue() {
        cat.GetComponent<RootMotionScriptD>().IdleMouthClosed = true;
    }

    public void setIdleMouthClosedFalse() {
        cat.GetComponent<RootMotionScriptD>().IdleMouthClosed = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Idle long
    public void idleLongEnabled() {
        if (GameObject.Find("idleLong").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().IdleLong = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleLongTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().IdleLong = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setIdleLongFalse");
        }

    }
    public void setIdleLongTrue() {
        cat.GetComponent<RootMotionScriptD>().IdleLong = true;
    }

    public void setIdleLongFalse() {
        cat.GetComponent<RootMotionScriptD>().IdleLong = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Sit Long
    public void sitLongEnabled() {
        if (GameObject.Find("sitLong").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().SitLong = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSitLongTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().SitLong = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSitLongFalse");
        }

    }
    public void setSitLongTrue() {
        cat.GetComponent<RootMotionScriptD>().SitLong = true;
    }

    public void setSitLongFalse() {
        cat.GetComponent<RootMotionScriptD>().SitLong = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Lay Long

    public void layLongEnabled() {
        if (GameObject.Find("layLong").GetComponent<Toggle>().isOn) {
            cat.GetComponent<RootMotionScriptD>().LayLong = true;

            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setLayLongTrue");
        }
        else {
            cat.GetComponent<RootMotionScriptD>().LayLong = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setLayLongFalse");
        }

    }
    public void setLayLongTrue() {
        cat.GetComponent<RootMotionScriptD>().LayLong = true;

    }

    public void setLayLongFalse() {
        cat.GetComponent<RootMotionScriptD>().LayLong = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Bark
    public void barkEnabled()
    {
        if (GameObject.Find("bark").GetComponent<Toggle>().isOn)
        {
            //Bark();
            cat.GetComponent<RootMotionScriptD>().Bark = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setBarkTrue");
        }
        else
        {
            
            cat.GetComponent<RootMotionScriptD>().Bark = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            //breathe();
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setBarkFalse");
        }

    }
    public void setBarkTrue()
    {
        Bark();
        cat.GetComponent<RootMotionScriptD>().Bark = true;

    }

    public void setBarkFalse()
    {

        cat.GetComponent<RootMotionScriptD>().Bark = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
        breathe();
    }
    //Walk Dog
    public void walkDogEnabled()
    {

        if (GameObject.Find("walkDog").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScriptD>().WalkDog = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setWalkDogTrue");
            }

        }
        else
        {
            cat.GetComponent<RootMotionScriptD>().WalkDog = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setWalkDogFalse");
            }

        }

    }

    public void setWalkDogTrue()
    {
        cat.GetComponent<RootMotionScriptD>().WalkDog = true;
    }

    public void setWalkDogFalse()
    {
        cat.GetComponent<RootMotionScriptD>().WalkDog = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Eat
    public void eatEnabled() {
        if (GameObject.Find("eat").GetComponent<Toggle>().isOn) {
            //Eat();
            cat.GetComponent<RootMotionScriptD>().Eat = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setEatTrue");
            }
        }
        else
        {
            //breathe();
            cat.GetComponent<RootMotionScriptD>().Eat = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setEatFalse");
            }

        }
    }
    public void setEatTrue() {
        Eat();
        cat.GetComponent<RootMotionScriptD>().Eat = true;
    }

    public void setEatFalse() {
        breathe();
        cat.GetComponent<RootMotionScriptD>().Eat = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Drink
    public void drinkEnabled() {
        if (GameObject.Find("drink").GetComponent<Toggle>().isOn)
        {
            //Drink();
            cat.GetComponent<RootMotionScriptD>().Drink = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDrinkTrue");
            }
        }
        else
        {
            //breathe();
            cat.GetComponent<RootMotionScriptD>().Drink = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDrinkFalse");
            }

        }
    }

    public void setDrinkTrue() {
        Drink();
        cat.GetComponent<RootMotionScriptD>().Drink = true;
    }

    public void setDrinkFalse() {
        breathe();
        cat.GetComponent<RootMotionScriptD>().Drink = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }
    //Dig
    public void digEnabled() {
        if (GameObject.Find("dig").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScriptD>().Dig = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDigTrue");
            }
        }
        else
        {
            cat.GetComponent<RootMotionScriptD>().Dig = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDigFalse");
            }

        }
    }
    public void setDigTrue() {
        cat.GetComponent<RootMotionScriptD>().Dig = true;
    }
    public void setDigFalse() {
        cat.GetComponent<RootMotionScriptD>().Dig = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }


    /**********Hit*********/

    public void HitEnabled()
    {
        if (GameObject.Find("hit").GetComponent<Toggle>().isOn)
        {
            //Whine();
            cat.GetComponent<RootMotionScriptD>().Hit = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setHitTrue");
            
        }
        else
        {

            cat.GetComponent<RootMotionScriptD>().Hit = false;
            cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            //breathe();
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setHitFalse");

        }

    }

    public void setHitTrue()
    {
        Whine();
        cat.GetComponent<RootMotionScriptD>().Hit = true;

    }

    public void setHitFalse()
    {
        breathe();
        cat.GetComponent<RootMotionScriptD>().Hit = false;
        cat.GetComponent<RootMotionScriptD>().animStateCount = 0;
    }

    /**********Anchor********************/

    public void setToAnchorEnabled() {
        cat.transform.position = anchorObj.transform.position;
        cat.transform.rotation = anchorObj.transform.rotation;
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
            networkObj.SendMessage("MessageToClient", "setToAnchor");

    }
    public void setToAnchor() {
        cat.transform.position = anchorObj.transform.position;
        cat.transform.rotation = anchorObj.transform.rotation;
    }

    public void platformEnabled() {

        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
            networkObj.SendMessage("MessageToClient", "setToPlatform");
    }
    public void setToPlatform() {
        if (checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            GameObject anchorObj = GameObject.Find("anchorObj");
            networkObj.GetComponent<NetworkSharedObject>().CmdSendAnchorPose(anchorObj.transform.position, anchorObj.transform.rotation);
        }

    }

    public int parseInput(InputField name) {

        int inputPos;
        inputPos = int.Parse(name.text);
        return inputPos;
    }
    public int parseVal(InputField name) {
        int inputPos;
        inputPos = int.Parse(name.text);
        return inputPos;
    }

        public void changespeed() {
        if (animationSpeed.text != "") {
            vel = parseVal(animationSpeed);
        }
    }
    public void speedset(float speed) {
        speed = vel;
        cat.GetComponent<Animator>().SetFloat("walkingSpeed",speed);
        if (!checkState())
        {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.GetComponent<NetworkSharedObject>().RpcChangeSpeed(vel);
        }
    }

    public void ChangePosX()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(parseVal(posText) / 1000f, 0, 0);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void ChangePosY()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(0, parseVal(posText) / 1000f, 0);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void ChangePosZ()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(0, 0, parseVal(posText) / 1000f);
            changePos(posVector);

        }
        else
        {
            Debug.Log("it's empty");
        }
    }


    public void changePos(Vector3 vect)
    {
        vect = posVector;
        if (GameObject.Find("Animal").GetComponent<Toggle>().isOn) {
            cat.transform.Translate(vect);
            if (!checkState()) {
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangePos(posVector);
            }
        }
        if (GameObject.Find("Anchor Object").GetComponent<Toggle>().isOn) {
            anchorObj.transform.Translate(vect);
            if (!checkState()) {
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangePosAnchor(posVector);
            }
        }

        if (GameObject.Find("Walk Target").GetComponent<Toggle>().isOn)
        {
            walkTarget.transform.Translate(vect);
            if (!checkState())
            {
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangePosTarget(posVector);
            }
        }
    }

    public void ChangeRotX()
    {

        if (rotText.text != "")
        {
            rotVector = new Vector3(parseVal(rotText), 0, 0);
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    public void ChangeRotY()
    {

        if (rotText.text != "")
        {
            rotVector = new Vector3(0, parseVal(rotText), 0);
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void ChangeRotZ()
    {

        if (rotText.text != "")
        {
            rotVector = new Vector3(0, 0, parseVal(rotText));
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void changeRot(Vector3 vect)
    {
        vect = rotVector;
        if (GameObject.Find("Animal").GetComponent<Toggle>().isOn) {
            cat.transform.Rotate(vect);
            if (!checkState()) {
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangeRot(rotVector);
            }
        }
        if (GameObject.Find("Anchor Object").GetComponent<Toggle>().isOn) {
            anchorObj.transform.Rotate(vect);
            if (!checkState()) {
                GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangeRotAnchor(rotVector);
            }
        }


    }

    public void getTransform() {
        getTrans = true;
    }

    public void resetTransform() {
        setTrans = true;
    }

    public void addAnchor() {

        if (!checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.GetComponent<NetworkSharedObject>().RpcAddAnchor();
        }
    }
    public void deleteAnchor() {

        if (!checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.GetComponent<NetworkSharedObject>().RpcRemoveAnchor();
        }
    }



    /********Audio***************/



    public void Bark()
    {
        catAudio[0].Play();
        catAudio[5].Stop();
    }
    public void Whine()
    {
        catAudio[1].Play();
        catAudio[5].Stop();
    }
    public void Eat() {
        catAudio[2].Play();
        catAudio[5].Stop();
    }
    public void Drink()
    {
        catAudio[3].Play();
        catAudio[5].Stop();
    }
    public void Sniff()
    {
        catAudio[4].Play();
        catAudio[5].Stop();

    }
    public void breathe() {
        catAudio[5].Play();
    }

    public void beepEnabled() {

        if (!checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setBeepToTrue");
        }
    }
    public void silentEnabled() {
        if (GameObject.Find("silent").GetComponent<Toggle>().isOn)
        {
            if (!checkState())
            {
                silent = true;
            }
                
        }
        else {
            if (!checkState()) {
                silent = false;
            }
        }
    }
    public void setBeepToTrue() {
        gcAudio.Play();
    }

    /**********Sequencing************/


    public void seqEnabled1()
    {
        if (GameObject.Find("Seq1").GetComponent<Toggle>().isOn)
        {
            seqCheck = true;
            runSequnece1();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "runSequnece1");
        }
        else
        {
            seqCheck = false;
        }
    }

    public void seqEnabled2()
    {
        if (GameObject.Find("Seq2").GetComponent<Toggle>().isOn)
        {
            seqCheck = true;
            runSequnece2();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "runSequnece2");
        }
        else
        {
            seqCheck = false;
        }
    }
    public void seqEnabled3()
    {
        if (GameObject.Find("Seq3").GetComponent<Toggle>().isOn)
        {
            seqCheck = true;
            runSequnece3();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "runSequnece3");
        }
        else
        {
            seqCheck = false;
        }
    }

    public void seqEnabled4()
    {
        if (GameObject.Find("Seq4").GetComponent<Toggle>().isOn)
        {
            seqCheck = true;
            runSequnece4();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "runSequnece4");
        }
        else
        {
            seqCheck = false;
        }
    }

    public void seqNameToMethodT(string Name)
    {
        string mystring;
        mystring = "set" + Name + "True";
        messageCarrier(mystring);
    }

    public void runSequnece1()
    {

        if (seqCheck)
        {

            for (int i = 0; i < seqName_1.Length; i++)
            {
                seqNameToMethodT(seqName_1[i]);
            }
        }
    }

    public void runSequnece2()
    {

        if (seqCheck)
        {

            for (int i = 0; i < seqName_2.Length; i++)
            {
                seqNameToMethodT(seqName_2[i]);
            }
        }
    }
    public void runSequnece3()
    {

        if (seqCheck)
        {

            for (int i = 0; i < seqName_3.Length; i++)
            {
                seqNameToMethodT(seqName_3[i]);
            }
        }
    }
    public void runSequnece4() {

        if (seqCheck) {

            for (int i = 0; i < seqName_4.Length; i++) {
                seqNameToMethodT(seqName_4[i]);
            }
        }
    }
}
