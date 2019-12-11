using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class gameController : MonoBehaviour {

    public GameObject cat;
    public GameObject dog;
    private GameObject shield;
    private GameObject Lightning;
    private bool client;
    private bool msgCheck;

    public Texture2D[] texArray;
    private Renderer rend;

    private bool reachedTarget;
    private bool backToIdle;
    private bool getTrans;
    private bool setTrans;

    public InputField posText;
    public InputField rotText;
    public InputField animationSpeed;

    public float vel;

    private Vector3 posVector;
    private Vector3 rotVector;
    private Vector3 posTemp;
    private Vector3 rotTemp;
    private bool anchorCheck;

    private bool[] val = {true, false, false, false, false, false, false};
    private bool seqCheck;
    private string[] seqName_1 = { "Wash", "PlayB", "Smell", "Jump" };
    private string[] seqName_2 = { "Jump", "TwoLeg","Wiggle","GrabSeparte" };
    private string[] seqName_3 = { "TwoLeg", "GrabSeparate", "Wiggle", "Smell"};
    private string[] seqName_4 = { "Jump", "TwoLeg", "Wiggle", "Smell"};
    private int intCheck;

    //public AudioClip[] clips;
    private AudioSource[] catAudio;

    private void Start()
    {
        rend = GameObject.Find("cu_cat2_mesh").GetComponent<Renderer>();
        catAudio = cat.GetComponents<AudioSource>();
       
    }
    private void Update()

    {
        reachedTarget = cat.GetComponent<targetCollision>().reachedTarget;
        backToIdle = cat.GetComponent<RootMotionScript>().backToIdle;
        if (!checkState())
        {
            if (reachedTarget && GameObject.Find("grab").GetComponent<Toggle>().isOn)
            {
                grabEnabled();
            }
        }
        //Debug.Log(backToIdle);
        //if (backToIdle && GameObject.Find("grabSeparate").GetComponent<Toggle>().isOn)
        //{
        //    grabEnabledSeparate();

        //}
        //enabling resitting the position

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

        //anchorCheck = cat.GetComponent<WorldAnchorScript>().isAnchored;
        //if (anchorCheck)
        //{
        //    GameObject.Find("add").GetComponent<Button>().interactable = false;
        //    GameObject.Find("remove").GetComponent<Button>().interactable = true;

        //}
        //else 
        //    {
        //        GameObject.Find("add").GetComponent<Button>().interactable = true;
        //        GameObject.Find("remove").GetComponent<Button>().interactable = false;
        //    }
        //if (checkState()) {

        //    Transform targetTrans = GameObject.FindGameObjectWithTag("target").GetComponent<Transform>();
        //    if (Camera.main) {
        //        targetTrans.position = Camera.main.transform.position;
        //        targetTrans.rotation = Camera.main.transform.rotation;

        //    }
        //}

    }



    //**************General********************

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



    //**************Texture*********************
    public void tex0()
    {
        Debug.Log("in 1");
        rend.material.SetTexture("_MainTex", texArray[0]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState()) {
            networkObj.SendMessage("MessageToClient", "tex0");
            Debug.Log("in 2");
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
    public void tex4()
    {
        rend.material.SetTexture("_MainTex", texArray[4]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex4");
        }
    }
    public void tex5()
    {
        rend.material.SetTexture("_MainTex", texArray[5]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex5");
        }
    }
    public void tex6()
    {
        rend.material.SetTexture("_MainTex", texArray[6]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex6");
        }
    }
    public void tex7()
    {
        rend.material.SetTexture("_MainTex", texArray[7]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex7");
        }
    }
    public void tex8()
    {
        rend.material.SetTexture("_MainTex", texArray[8]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex8");
        }
    }
    public void tex9()
    {
        rend.material.SetTexture("_MainTex", texArray[9]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex9");
        }
    }
    public void tex10()
    {
        rend.material.SetTexture("_MainTex", texArray[10]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex10");
        }
    }
    public void tex11()
    {
        rend.material.SetTexture("_MainTex", texArray[11]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex11");
        }
    }
    public void tex12()
    {
        rend.material.SetTexture("_MainTex", texArray[12]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex12");
        }
    }
    public void tex13()
    {
        rend.material.SetTexture("_MainTex", texArray[13]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex13");
        }
    }
    public void tex14()
    {
        rend.material.SetTexture("_MainTex", texArray[14]);
        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "tex14");
        }
    }

   
    /************Behavior*****************/
    /************Play********************/
    //Walk
    public void walkEnabled() {

        if (GameObject.Find("walk").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().walk = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWalkTrue");
            }
                
        }
        else
        {
            cat.GetComponent<RootMotionScript>().walk = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWalkFalse");
            }
               
        }

    }

    public void setWalkTrue() {
        //Debug.Log("calling setWalkTrue");
        cat.GetComponent<RootMotionScript>().walk = true;
    }

    public void setWalkFalse() {
        cat.GetComponent<RootMotionScript>().walk = false;
    }

    //Grab
    public void grabEnabled() {
        if (GameObject.Find("grab").GetComponent<Toggle>().isOn)
        {
            setGrabTrue();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setGrabTrue");
            }
               

            if (!networkObj.GetComponent<NetworkSharedObject>().isClient)
            {
                if (cat.GetComponent<RootMotionScript>().backToIdle)
                {
                    GameObject.Find("grab").GetComponent<Toggle>().isOn = false;
                }
            }

        }
        else {

            setGrabFalse();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setGrabFalse");
            }
               

        }

    }

    public void setGrabTrue() {

        cat.GetComponent<RootMotionScript>().walk = true;
        if (reachedTarget) {
            cat.GetComponent<RootMotionScript>().grab = true;
            if (cat.GetComponent<RootMotionScript>().backToIdle) {
                cat.GetComponent<RootMotionScript>().grab = false;
                cat.GetComponent<RootMotionScript>().walk = false;
                cat.GetComponent<targetCollision>().reachedTarget = false;
            }
        }

    }
    public void setGrabFalse() {

        cat.GetComponent<RootMotionScript>().walk = false;
        cat.GetComponent<RootMotionScript>().grab = false;
        cat.GetComponent<targetCollision>().reachedTarget = false;
        cat.GetComponent<RootMotionScript>().backToIdle = false;
    }
    //Grab Separate

    public void grabEnabledSeparate() {

        if (GameObject.Find("grabSeparate").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().GrabSeparate = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setGrabSeparateTrue");
            }
                

            //if (!networkObj.GetComponent<NetworkSharedObject>().isClient)
            //{
            //    if (cat.GetComponent<RootMotionScript>().backToIdle)
            //    {
            //        GameObject.Find("grabSeparate").GetComponent<Toggle>().isOn = false;
            //    }
            //}
        }
        else {
            cat.GetComponent<RootMotionScript>().GrabSeparate = false;
            //Debug.Log("in here");
            //backToIdle = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setGrabSeparateFalse");

            }
              
        }
    }

    public void setGrabSeparateTrue() {
        cat.GetComponent<RootMotionScript>().GrabSeparate = true;
    }

    public void setGrabSeparateFalse() {

        cat.GetComponent<RootMotionScript>().GrabSeparate = false;
        //cat.GetComponent<RootMotionScript>().backToIdle = false;
    }

    // Wash
    public void washEnabled() {
        if (GameObject.Find("wash").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Wash = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWashTrue");
            }
                
        }
        else
        {
            cat.GetComponent<RootMotionScript>().Wash = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWashFalse");
            }
             
        }

    }

    public void setWashTrue() {
        cat.GetComponent<RootMotionScript>().Wash = true;
    }

    public void setWashFalse() {
        cat.GetComponent<RootMotionScript>().Wash = false;
    }

    // Wiggle

    public void wiggleEnabled()
    {
        if (GameObject.Find("wiggle").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Wiggle = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setWiggleTrue");
            }
               

        }
        else
        {
            cat.GetComponent<RootMotionScript>().Wiggle = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setWiggleFalse");
            }
              
        }

    }

    public void setWiggleTrue()
    {
        cat.GetComponent<RootMotionScript>().Wiggle = true;
    }

    public void setWiggleFalse()
    {
        cat.GetComponent<RootMotionScript>().Wiggle = false;
    }

    /**********Tasks*********/
    public void twoLegsEnabled()
    {
        if (GameObject.Find("twoLeg").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().TwoLegs = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setTwoLegTrue");
        }
        else
        {
            cat.GetComponent<RootMotionScript>().TwoLegs = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setTwoLegFalse");
        }

    }

    public void setTwoLegTrue()
    {
        cat.GetComponent<RootMotionScript>().TwoLegs = true;
    }

    public void setTwoLegFalse()
    {
        cat.GetComponent<RootMotionScript>().TwoLegs = false;
    }

    public void playBEnabled()
    {
        if (GameObject.Find("playB").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().PlayB = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setPlayBTrue");
        }
        else
        {
            cat.GetComponent<RootMotionScript>().PlayB = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setPlayBFalse");
        }

    }
    public void setPlayBTrue()
    {
        cat.GetComponent<RootMotionScript>().PlayB = true;
    }

    public void setPlayBFalse()
    {
        cat.GetComponent<RootMotionScript>().PlayB = false;
    }

    public void jumpEnabled()
    {
        if (GameObject.Find("jump").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Jump = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setJumpTrue");
        }
        else
        {
            cat.GetComponent<RootMotionScript>().Jump = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setJumpFalse");
        }

    }
    public void setJumpTrue()
    {
        cat.GetComponent<RootMotionScript>().Jump = true;
    }

    public void setJumpFalse()
    {
        cat.GetComponent<RootMotionScript>().Jump = false;
    }

    public void smellEnabled() {

        if (GameObject.Find("smell").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Smell = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {

                networkObj.SendMessage("MessageToClinet", "setSmellTrue");
            }
        }
        else {

            cat.GetComponent<RootMotionScript>().Smell = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClinet", "setSmellFalse");
            }
        }
    }

    public void setSmellTrue() {
        cat.GetComponent<RootMotionScript>().Smell = true;
    }

    public void setSmellFalse()
    {
        cat.GetComponent<RootMotionScript>().Smell = false;
    }

    /**********Hit*********/

    public void cryEnabled()
    {
        if (GameObject.Find("cry").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Cry = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setCryTrue");
            
        }
        else
        {
            cat.GetComponent<RootMotionScript>().Cry = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setCryFalse");

        }

    }

    public void setCryTrue()
    {
        cat.GetComponent<RootMotionScript>().Cry = true;
        angryCat();
    }

    public void setCryFalse()
    {
        cat.GetComponent<RootMotionScript>().Cry = false;
    }


    public void punchREnabled()
    {
        if (GameObject.Find("punchR").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().PunchR = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setPunchRTrue");
        }
        else
        {
            cat.GetComponent<RootMotionScript>().PunchR = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setPunchRFalse");

        }

    }

    public void setPunchRTrue()
    {
        cat.GetComponent<RootMotionScript>().PunchR = true;
        meow();
    }

    public void setPunchRFalse()
    {
        cat.GetComponent<RootMotionScript>().PunchR = false;
    }

    public void rollEnabled()
    {
        if (GameObject.Find("roll").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().Roll = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState()) {
                networkObj.SendMessage("MessageToClient", "setRollTrue");
            }
        }
        else
        {
            cat.GetComponent<RootMotionScript>().Roll = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setRollFalse");
        }
    }

    public void setRollTrue()
    {
        cat.GetComponent<RootMotionScript>().Roll = true;
        meow();
    }

    public void setRollFalse()
    {
        cat.GetComponent<RootMotionScript>().Roll = false;
    }


    public void rollHitEnabled()
    {
        if (GameObject.Find("rollHit").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().RollHit = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setRollHitTrue");
            }
        }
        else
        {
            cat.GetComponent<RootMotionScript>().RollHit = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setRollHitFalse");
        }
    }

    public void setRollHitTrue()
    {
        cat.GetComponent<RootMotionScript>().Roll = true;
        meow2();
    }

    public void setRollHitFalse()
    {
        cat.GetComponent<RootMotionScript>().Roll = false;
    }

    public void sleepCryEnabled()
    {
        if (GameObject.Find("sleepCry").GetComponent<Toggle>().isOn)
        {
            cat.GetComponent<RootMotionScript>().SleepCry = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSleepCryTrue");
        }
        else
        {
            cat.GetComponent<RootMotionScript>().SleepCry = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSleepCryFalse");

        }

    }

    public void setSleepCryTrue()
    {
        cat.GetComponent<RootMotionScript>().SleepCry = true;
        meow3();
    }

    public void setSleepCryFalse()
    {
        cat.GetComponent<RootMotionScript>().SleepCry = false;
    }
    /**************Magic********************/

    //Sparkle

    public void sparkleEnable() {
        if (GameObject.Find("sparkle").GetComponent<Toggle>().isOn) {
            cat.GetComponentInChildren<MagicEffectControl>().MagicOn();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
                networkObj.SendMessage("MessageToClient", "setSparkleTrue");
        }
        else
        {
            cat.GetComponentInChildren<MagicEffectControl>().MagicOff();
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.SendMessage("MessageToClient", "setSparkleFalse");
        }
    }
    public void setSparkleTrue() {
        cat.GetComponentInChildren<MagicEffectControl>().MagicOn();
    }

    public void setSparkleFalse()
    {
        cat.GetComponentInChildren<MagicEffectControl>().MagicOff();
        cat.GetComponentInChildren<MagicEffectControl>().timer = 0;
    }

    //Teleport

        public void teleportEnabled()
    {
        if (GameObject.Find("teleport").GetComponent<Toggle>().isOn) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            cat.GetComponent<TeleportControl>().Teleport();
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setTeleportTrue");
            }
        }
    }
    public void setTeleportTrue()
    {
        cat.GetComponent<TeleportControl>().Teleport();

    }

    //Shield

    //public void shieldEnabled() {

    //    if (GameObject.Find("shield").GetComponent<Toggle>().isOn)
    //    {
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        shield.SetActive(true);
    //        this.gameObject.GetComponent<shieldEffect>().shieldOn();
    //        if (!checkState())
    //        {
    //            networkObj.SendMessage("MessageToClient", "setShieldTrue");
    //        }
    //    }
    //    else {

    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        if (!checkState())
    //        {
    //            networkObj.SendMessage("MessageToClient", "setShieldFalse");
    //            shield.SetActive(false);
    //        }
    //    }
    //}

    //public void setShieldTrue() {
    //    shield.SetActive(true);
    //    this.gameObject.GetComponent<shieldEffect>().shieldOn();

    //}

    //public void setShieldFalse() {
    //    this.gameObject.GetComponent<shieldEffect>().shieldOff();
    //    this.gameObject.GetComponent<shieldEffect>().timer1 = 0;
    //    //shield.SetActive(false);
    //}

    //Flare Effect

    //public void FlareEnabled() {

    //    if (GameObject.Find("flare").GetComponent<Toggle>().isOn)
    //    {
    //        cat.GetComponentInChildren<FlareEffect>().FlareOn();
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        if (!checkState())
    //            networkObj.SendMessage("MessageToClient", "setFlareTrue");
    //    }
    //    else {
    //        cat.GetComponentInChildren<FlareEffect>().FlareOff();
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        if (!checkState())
    //            networkObj.SendMessage("MessageToClient", "setFlareFalse");
    //    }
    //}

    //public void setFlareTrue() {
    //    cat.GetComponentInChildren<FlareEffect>().FlareOn();
    //}

    //public void setFlareFalse() {
    //    cat.GetComponentInChildren<FlareEffect>().FlareOff();
    //    cat.GetComponentInChildren<FlareEffect>().timer = 0;
    //}
    //Lightning

    //public void LightningEnabled() {

    //    if (GameObject.Find("lightning").GetComponent<Toggle>().isOn)
    //    {
    //        Lightning.SetActive(true);
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        if (!checkState())
    //            networkObj.SendMessage("MessageToClient", "setLightningTrue");
    //    }
    //    else {
    //        Lightning.SetActive(false);
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        if (!checkState())
    //            networkObj.SendMessage("MessageToClient", "setLightningFalse");
    //    }

    //}

    //public void setLightningTrue() {
    //    Lightning.SetActive(true);
    //}

    //public void setLightningFalse() {
    //    Lightning.SetActive(false);
    //}

    /**********Anchor********************/

    public int parseInput(InputField name) {

        int inputPos;
        inputPos = int.Parse(name.text);
        return inputPos;
    }
    public void changespeed() {
        if (animationSpeed.text != "") {
            vel = parseInput(animationSpeed);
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
            posVector = new Vector3(parseInput(posText) / 1000f, 0, 0);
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
            posVector = new Vector3(0, parseInput(posText) / 1000f, 0);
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
            posVector = new Vector3(0, 0, parseInput(posText) / 1000f);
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
        cat.transform.Translate(vect);
        if (!checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.GetComponent<NetworkSharedObject>().RpcChangePos(posVector);
        }

    }

    public void ChangeRotX()
    {

        if (rotText.text != "")
        {
            rotVector = new Vector3(parseInput(rotText), 0, 0);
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
            rotVector = new Vector3(0, parseInput(rotText), 0);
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
            rotVector = new Vector3(0, 0, parseInput(rotText));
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
        cat.transform.Rotate(vect);
        if (!checkState()) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            networkObj.GetComponent<NetworkSharedObject>().RpcChangeRot(rotVector);
        }

    }

    public void getTransform() {
        getTrans = true;
    }

    public void resetTransform() {
        setTrans = true;
    }

    //public void addAnchor() {

    //        if (!checkState())
    //    {
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        networkObj.GetComponent<NetworkSharedObject>().RpcAddAnchor(); 
    //    }
    //}
    //public void deleteAnchor() {
      
    //    if (!checkState())
    //    {
    //        GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
    //        networkObj.GetComponent<NetworkSharedObject>().RpcRemoveAnchor();
    //    }
    //}



    /********Audio***************/



    public void angryCat()
    {
        catAudio[0].Play();
    }
    public void meow()
    {
        catAudio[1].Play();
    }
    public void meow2()
    {
        catAudio[1].Play();
        Debug.Log("in here");
    }
    public void meow3()
    {
        catAudio[1].Play();
    }
    public void stopAudio()
    {
        catAudio[0].Stop();
        catAudio[1].Stop();
        catAudio[2].Stop();
        catAudio[3].Stop();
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


    //public void toggleTurnOff(string seqName) {
    //    string part1 = seqName.Split('_')[0];
    //    string part2 = seqName.Split('_')[1];
    //    int value = int.Parse(part2);
    //    if (value == 1) {
    //        GameObject.Find("Seq1").GetComponent<Toggle>().isOn = false;
    //    }
    //    else if (value == 2) {
    //        GameObject.Find("Seq2").GetComponent<Toggle>().isOn = false;
    //    }
    //    else if (value == 3) {
    //        GameObject.Find("Seq3").GetComponent<Toggle>().isOn = false;
    //    }
    //    else if (value == 4) {
    //        GameObject.Find("Seq4").GetComponent<Toggle>().isOn = false;
    //    }

    //}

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
    public void runSequnece4()
    {

        if (seqCheck)
        {

            for (int i = 0; i < seqName_4.Length; i++)
            {
                seqNameToMethodT(seqName_4[i]);
            }
        }
    }

    //Dog addition
    public void dogEnabled()
    {
        if (GameObject.Find("dogHit").GetComponent<Toggle>().isOn)
        {
            dog.GetComponent<dogBehavior>().dogFall = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDogTrue");
            }

        }
        else
        {
            dog.GetComponent<dogBehavior>().dogFall = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("Player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setDogFalse");
            }

        }

    }

    public void setDogTrue()
    {
        dog.GetComponent<dogBehavior>().dogFall = true;
        dog.GetComponent<AudioSource>().Play();
    }

    public void setDogFalse()
    {
        dog.GetComponent<dogBehavior>().dogFall = false;
        //dog.GetComponent<AudioSource>().Stop();
    }



}
