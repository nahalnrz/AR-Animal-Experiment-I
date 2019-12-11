using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Networking;
using UnityEngine.UI;


public class VirtualHumanControl : NetworkBehaviour
{
    private bool isAxisY = false;
    public bool isPlaced = false;
    private Animator anim;
    private float gain = 1.0f;
    //private Transform AnchorTransform;

	// Use this for initialization
	void Start () {
        //if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient)
        //    return;

        anim = GetComponent<Animator>();
        transform.position = GameObject.Find("VH_InitialPosition").transform.position;
        transform.rotation = GameObject.Find("VH_InitialPosition").transform.rotation;
	}
	
	// Update is called once per frame
	void Update () {

        //var x = Input.GetAxis("Horizontal") * Time.deltaTime * 150.0f;
        //var z = Input.GetAxis("Vertical") * Time.deltaTime * 3.0f;

        //if (Input.GetKeyDown(KeyCode.Tab))
        //{
        //    isAxisY = !isAxisY;
        //}

        //if (Input.GetKeyDown(KeyCode.R))
        //{
        //    RpcVirtualHumanReset();
        //}

        //if (!isLocalPlayer)
        //{
        //    RotateAnchor(x);
        //    if (isAxisY)
        //    {
        //        TranslateAnchorY(z);
        //    }else
        //    {
        //        TranslateAnchor(z);
        //    }
        //    return;
        //}
        if (GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient)
            return;

        if (!isPlaced)
        {
            
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (gain > 5.0f)
                    gain = 1.0f;
                else
                    gain = 6.0f;
            }

            //Anchor Move
            if (Input.GetKey(KeyCode.Keypad8))
                AnchorUpDown(Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.Keypad2))
                AnchorUpDown(-Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.Keypad4))
                AnchorLeftRight(Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.Keypad6))
                AnchorLeftRight(-Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.KeypadMultiply))
                AnchorBackForth(Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.KeypadDivide))
                AnchorBackForth(-Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.KeypadMinus))
                AnchorRotate(Time.deltaTime * gain);
            if (Input.GetKey(KeyCode.KeypadPlus))
                AnchorRotate(-Time.deltaTime * gain);
        }

    }

    private void FixedUpdate()
    {
        if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient)
            return;

        if (Camera.main)
        {
            CmdSendCameraPose(Camera.main.transform.position, Camera.main.transform.rotation);
        }

        GameObject Floor = GameObject.Find("Floor");
        if (Floor != null)
            CmdSendFloorPose(Floor.transform.position, Floor.transform.rotation);

        GameObject Head = GameObject.FindGameObjectWithTag("Head");
        if (Head != null)
            CmdSendHeadPose(Head.transform.position, Head.transform.rotation);

        GameObject LeftBall = GameObject.Find("leftBall");
        if (LeftBall != null)
            CmdSendLeftBallPose(LeftBall.transform.position, LeftBall.transform.rotation);
        GameObject RightBall = GameObject.Find("rightBall");
        if (RightBall != null)
            CmdSendRightBallPose(RightBall.transform.position, RightBall.transform.rotation);


#if UNITY_WSA || UNITY_WSA_10_0
        //#if !UNITY_EDITOR && !UNITY_STANDALONE_WIN
        isPlaced = !GameObject.Find("Floor").GetComponent<PersistoMatic>().Placing;
        CmdSetAnchorState(isPlaced);
#endif
    }

    [Command]
    public void CmdSendLeftBallPose(Vector3 pos, Quaternion rot)
    {
        //Camera.main.transform.position = pos;
        //Camera.main.transform.rotation = rot;
        GameObject.Find("LeftFootStep").transform.position = pos;
        //GameObject.Find("LeftFootStep").transform.rotation = rot;
    }
    [Command]
    public void CmdSendRightBallPose(Vector3 pos, Quaternion rot)
    {
        //Camera.main.transform.position = pos;
        //Camera.main.transform.rotation = rot;
        GameObject.Find("RightFootStep").transform.position = pos;
        //GameObject.Find("RightFootStep").transform.rotation = rot;
    }

    [Command]
    public void CmdSendCameraPose(Vector3 pos, Quaternion rot)
    {
        //Camera.main.transform.position = pos;
        //Camera.main.transform.rotation = rot;
        GameObject.FindGameObjectWithTag("userHead").transform.position = pos;
        GameObject.FindGameObjectWithTag("userHead").transform.rotation = rot;
    }
    [Command]
    public void CmdSendHeadPose(Vector3 pos, Quaternion rot)
    {
        GameObject.FindGameObjectWithTag("vhHead").transform.position = pos;
        GameObject.FindGameObjectWithTag("vhHead").transform.rotation = rot;
    }
    [Command]
    public void CmdSendFloorPose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("Floor").transform.position = pos;
        GameObject.Find("Floor").transform.rotation = rot;
    }


    // Anchor Move /////////////////////////////////////////////////////////////////////////////////////
    public void AnchorUpDown(float _val)
    {
        RpcAnchorUpDown(_val);
    }
    [ClientRpc]
    public void RpcAnchorUpDown(float _val)
    {
        GameObject.Find("Floor").transform.Translate(0, _val, 0);
    }
    public void AnchorLeftRight(float _val)
    {
        RpcAnchorLeftRight(_val);
    }
    [ClientRpc]
    public void RpcAnchorLeftRight(float _val)
    {
        GameObject.Find("Floor").transform.Translate(_val, 0, 0);
    }
    public void AnchorBackForth(float _val)
    {
        RpcAnchorBackForth(_val);
    }
    [ClientRpc]
    public void RpcAnchorBackForth(float _val)
    {
        GameObject.Find("Floor").transform.Translate(0, 0, _val);
    }
    public void AnchorRotate(float _val)
    {
        RpcAnchorRotate(_val);
    }
    [ClientRpc]
    public void RpcAnchorRotate(float _val)
    {
        GameObject.Find("Floor").transform.Rotate(0, _val, 0);
    }

    
    // end///////////////////////////////////////////////////////////////////////////////////////////////
    public void TranslateAnchor(float z)
    {
        RpcTranslateAnchor(z);
    }
    [ClientRpc]
    public void RpcTranslateAnchor(float z)
    {
        GameObject.Find("Floor").transform.Translate(0, 0, z);
    }

    public void TranslateAnchorY(float z)
    {
        RpcTranslateAnchorY(z);
    }
    [ClientRpc]
    public void RpcTranslateAnchorY(float z)
    {
        GameObject.Find("Floor").transform.Translate(0, z, 0);
    }
    public void RotateAnchor(float r)
    {
        RpcRotateAnchor(r);
    }
    [ClientRpc]
    public void RpcRotateAnchor(float r)
    {
        GameObject.Find("Floor").transform.Rotate(0, r, 0);
    }

    public void SetAnchor()
    {
        RpcSetAnchor();
    }
    [ClientRpc]
    public void RpcSetAnchor()
    {
        GameObject.Find("Floor").SendMessage("TogglePlacing");
    }

    public void PlayTone()
    {
        RpcPlayTone();
    }
    [ClientRpc]
    public void RpcPlayTone()
    {
        GameObject.Find("Tone").GetComponent<AudioSource>().Play();
    }

    public void PlaySound(string _str)
    {
        CmdPlaySound(_str);
    }
    [Command]
    public void CmdPlaySound(string _str)
    {
        Debug.Log(_str);
        GameObject.Find("GameController").SendMessage("PlaySound", _str);
    }
    [Command]
    private void CmdSetAnchorState(bool _placed)
    {
        string _str;
        if (_placed)
        {
            isPlaced = true;
            _str = "Anchor Placed";
        }
        else
        {
            isPlaced = false;
            _str = "Move Anchor";
        }

        GameObject.Find("Text_AnchorState").GetComponent<Text>().text = _str;
    }



    public void AnimationStart(string _strAnim)
    {
        RpcAnimationStart(_strAnim);
    }
    [ClientRpc]
    public void RpcAnimationStart(string _strAnim)
    {
        //if (String.Equals(_strAnim,"Jump")| String.Equals(_strAnim, "Idle"))
        //{
        //    transform.position = GameObject.Find("VH_IdlePosition").transform.position;
        //    transform.rotation = GameObject.Find("VH_IdlePosition").transform.rotation;
        //}

        if (String.Equals(_strAnim, "Idle")) {
            anim.SetBool("Jump", false);
            anim.SetBool("Walk", false);
        }
        else
        {
            anim.SetBool(_strAnim, true);
        }

    }

    public void VirtualHumanOff()
    {
        RpcVirtualHumanOff();
    }
    [ClientRpc]
    public void RpcVirtualHumanOff()
    {
        foreach (Renderer r in gameObject.GetComponentsInChildren<Renderer>())
            r.enabled = false;
    }
    public void VirtualHumanOn()
    {
        RpcVirtualHumanOn();
    }
    [ClientRpc]
    public void RpcVirtualHumanOn()
    {
        foreach (Renderer r in gameObject.GetComponentsInChildren<Renderer>())
            r.enabled = true;
    }

    public void VirtualHumanReset()
    {
        RpcVirtualHumanReset();
    }
    [ClientRpc]
    public void RpcVirtualHumanReset()
    {
        anim.SetBool("Jump", false);
        anim.SetBool("Walk", false);
        anim.Rebind();

        transform.position = GameObject.Find("VH_InitialPosition").transform.position;
        transform.rotation = GameObject.Find("VH_InitialPosition").transform.rotation;

    }

    public void Click()
    {
        CmdClick();
    }
    [Command]
    public void CmdClick()
    {
        Debug.Log("Click");
        GameObject.Find("GameController").SendMessage("Button_Start");
    }

    public void HoldStart()
    {
        CmdHoldStart();
    }
    [Command]
    public void CmdHoldStart()
    {
        Debug.Log("Hold");
        GameObject.Find("GameController").SendMessage("ResetVirtualHuman");
    }

    public void IndicatorToggle(bool _input)
    {
        RpcIndicatorToggle(_input);
    }
    [ClientRpc]
    public void RpcIndicatorToggle(bool _input)
    {
        if (_input)
        {
            Camera.main.SendMessage("IndicatorOn");
        }else
        {
            Camera.main.SendMessage("IndicatorOff");
        }
    }
}
