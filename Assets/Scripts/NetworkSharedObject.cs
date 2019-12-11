using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkSharedObject : NetworkBehaviour
{

    private void FixedUpdate()
    {

        if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient)
        {
            //GameObject anchorObjServer = GameObject.Find("anchorObj");
            Transform target = GameObject.Find("cat").GetComponent<Transform>();
            Color col = GameObject.Find("Beagle").GetComponent<Renderer>().material.color;
            RpcSendCatPose(target.position, target.rotation);
            RpcSendMaterialValues(col);
            return;
        }
        else {
            if (Camera.main)
            {
                CmdSendCameraPose1(Camera.main.transform.position, Camera.main.transform.rotation);
                CmdSendClientPose(Camera.main.transform.position, Camera.main.transform.rotation);
                CmdSendClientSpeed(Camera.main.GetComponent<test>().vel);
            }
            GameObject inFront = GameObject.FindWithTag("InFront");
            if (inFront) {
                CmdSendCameraPose2(inFront.transform.position, Quaternion.identity);
            }
            GameObject Dog = GameObject.Find("cat");
            if (Dog) {
                CmdSendDogPose(Dog.transform.position, Dog.transform.rotation);
            }
            GameObject anchorObj = GameObject.Find("anchorObj");
            if (anchorObj)
            {
                CmdSendAnchorPoseLog(anchorObj.transform.position, anchorObj.transform.rotation);
                CmdSendAnchorPose(anchorObj.transform.position, anchorObj.transform.rotation);
                CmdSendPlacingState(anchorObj.GetComponent<PersistoMaticReplicate>().Placing);
                CmdSendLocatedState(anchorObj.GetComponent<PersistoMaticReplicate>().stateVal);
            }


            //GameObject dogHead = GameObject.Find("Bip002 Head");
            //if (dogHead)
            //{
            //    CmdSendDogHeadPose(dogHead.transform.position,dogHead.transform.rotation);
            //}
        }

    }

    public void MessageToClient(String _msg)
    {
        RpcMessageCarrier(_msg);
    }
    public void MessagefromClient(String _msg)
    {
        CmdMessageCarrier(_msg);
    }

    [ClientRpc]
    public void RpcChangeSpeed(float speed) {
        GameObject.Find("cat").GetComponent<Animator>().SetFloat("walkingSpeeed", speed);
    }


    [ClientRpc]
    public void RpcMessageCarrier(String methodName)
    {
        GameObject GCObject = GameObject.FindGameObjectWithTag("GC");
        GCObject.SendMessage(methodName);
    }
    [Command]
    public void CmdMessageCarrier(String methodName)
    {
        GameObject GCObject = GameObject.FindGameObjectWithTag("GC");
        GCObject.SendMessage(methodName);
    }

    //recently changed from userHead to MainCamera
    [Command]
    public void CmdSendCameraPose1(Vector3 pos, Quaternion rot)
    {
        GameObject.FindGameObjectWithTag("Target1").transform.position = pos;
        GameObject.FindGameObjectWithTag("Target1").transform.rotation = rot;
    }

    [Command]
    public void CmdSendCameraPose2(Vector3 pos, Quaternion rot) {
        GameObject.FindGameObjectWithTag("Target2").transform.position = pos;
        GameObject.FindGameObjectWithTag("Target2").transform.rotation = rot;
    }

    [Command]
    public void CmdSendClientPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("ClientTransform").transform.position = pos;
        GameObject.Find("ClientTransform").transform.rotation = rot;
    }
    [Command]
    public void CmdSendDogPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("DogTransform").transform.position = pos;
        GameObject.Find("DogTransform").transform.rotation = rot;

    }
    [Command]
    public void CmdSendAnchorPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("anchorObj").transform.position = pos;
        GameObject.Find("anchorObj").transform.rotation = rot;
    }
    [Command]
    public void CmdSendAnchorPoseLog(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("anchorTransform").transform.position = pos;
        GameObject.Find("anchorTransform").transform.rotation = rot;
    }
    //[Command]
    //public void CmdSendDogHeadPose(Vector3 pos, Quaternion rot)
    //{
    //    GameObject.Find("Bip002 Head").transform.position = pos;
    //    GameObject.Find("Bip002 Head").transform.rotation = rot;
    //}

    [Command]
    public void CmdSendPlacingState(bool placingValue) {
        GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>().logVal = placingValue;
    }
    [Command]
    public void CmdSendLocatedState(bool located)
    {
        GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>().stateVal = located;
    }

    [Command]
    public void CmdSendClientSpeed(float speed) {
        GameObject.Find("cat").GetComponent<RootMotionScriptD>().vel = speed;
    }


    [ClientRpc]
    public void RpcSendCatPose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("cat").transform.position = pos;
        GameObject.Find("cat").transform.rotation = rot;
    }


  
    [ClientRpc]
    public void RpcSendMaterialValues(Color col)
    {
        GameObject.Find("cat").GetComponentInChildren<Renderer>().material.color = col;
    }


    [ClientRpc]
    public void RpcChangePos(Vector3 vect)
    {
        Transform catTransform = GameObject.Find("cat").transform;
        catTransform.Translate(vect);
    }
    [ClientRpc]
    public void RpcChangeRot(Vector3 vect)
    {
        Transform catTransform = GameObject.Find("cat").transform;
        catTransform.Rotate(vect);
    }

    [ClientRpc]
    public void RpcChangePosAnchor(Vector3 vect) {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Translate(vect);

    }
    [ClientRpc]
    public void RpcChangeRotAnchor(Vector3 vect) {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Rotate(vect);
    }
    [ClientRpc]
    public void RpcChangePosTarget(Vector3 vect)
    {
        Transform InFrontTransform = GameObject.Find("Target_").transform;
        InFrontTransform.Translate(vect);
    }


    [ClientRpc]
    public void RpcAddAnchor() {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (anchorObj.GetComponent<PersistoMaticReplicate>().Placing) {
           anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();

        }
    }

    [ClientRpc]
    public void RpcRemoveAnchor() {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (!anchorObj.GetComponent<PersistoMaticReplicate>().Placing) {
            anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();

        }
    }

    //[ClientRpc]
    //public void RpcSendTargetPose(Vector3 pos, Quaternion rot) {

    //    GameObject.Find("Target").transform.position = pos;
    //    GameObject.Find("Target").transform.rotation = rot;
    //}

}

