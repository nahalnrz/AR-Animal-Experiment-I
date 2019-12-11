#if UNITY_EDITOR || UNITY_STANDALONE_WIN
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;

public class ExperimentLogger : MonoBehaviour {

    public GameObject dogTransform;
    public GameObject clientTransform;
    public GameObject anchorTransform;
    private GameObject Canvas;

    private PersistoMaticReplicate pmr;
    private RootMotionScriptD rmd;
    private gameControllerD gcScript;

    private StreamWriter strm;

    private bool isLogging;

    void Start() {
        Application.runInBackground = true;
        Canvas = GameObject.Find("Canvas");
        rmd = GameObject.Find("cat").GetComponent<RootMotionScriptD>();
        gcScript = GameObject.Find("GameManager").GetComponent<gameControllerD>();
        pmr = GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>();
        
    }
	
	
	void FixedUpdate () {
        if (Canvas == null) {
            Debug.Log("Canvas is not found");
            Canvas = GameObject.Find("Canvas");
        }
        if (rmd == null) {
            Debug.Log("rmd is not found");
            rmd = GameObject.Find("cat").GetComponent<RootMotionScriptD>();
        }
        if (gcScript == null) {
            Debug.Log("gcScript is not found");
            gcScript = GameObject.Find("GameManager").GetComponent<gameControllerD>();
        }
        if (pmr == null) {
            pmr = GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>();
        }

        if (isLogging) {


                String time = DateTime.Now.Hour.ToString("d2") + ", " + DateTime.Now.Minute.ToString("d2") + ", " + DateTime.Now.Second.ToString("d2") + ", " + DateTime.Now.Millisecond.ToString("d3") + ", ";
                String state = animationState();
                String anchorState = pmr.logVal.ToString();
                String anchorLocated = pmr.stateVal.ToString();
                String silent = gcScript.silent.ToString();
           

                String tran = time + ", " + "DogTran, " + logTran(dogTransform.transform) + ", " + state + ", " + gcScript.rayCastHit.ToString() + ", "+ anchorState + ", " + anchorLocated +  ", " + silent
                + "\r\n" + time + ", " + "ClientTran, " + logTran(clientTransform.transform) + ", " + state + ", " + gcScript.rayCastHit.ToString() + ", " + anchorState + ", " + anchorLocated + ", " + silent
                + "\r\n" + time + ", " + "AnchorTran, " + logTran(anchorTransform.transform)+ ", " + state + ", " + gcScript.rayCastHit.ToString() + ", " + anchorState+ ", " + anchorLocated +  ", " + silent + "\r\n";
                strm.Write(tran);
    


            //String time = DateTime.Now.Hour.ToString("d2") + ", " + DateTime.Now.Minute.ToString("d2") + ", " + DateTime.Now.Second.ToString("d2") + ", " + DateTime.Now.Millisecond.ToString("d3") + ", ";
            //String state = animationState();
            //String tran = time + ", " + "DogTran, " + logTran(dogTransform.transform) + ", " + state + ", " + gcScript.rayCastHit.ToString() + "\r\n" + time + ", " + "ClientTran, " + logTran(clientTransform.transform) + ", " + state + ", " + gcScript.rayCastHit.ToString() + "\r\n";
            //strm.Write(tran);
        }
	}
    public void writeString() {
       
        String Time = DateTime.Now.Hour.ToString("d2") + "_" + DateTime.Now.Minute.ToString("d2") + "_" + DateTime.Now.Second.ToString("d2") + "_" + DateTime.Now.Millisecond;
        String Session;
        if (Canvas) {
            if (GameObject.Find("YY_T").GetComponent<Toggle>().isOn) {
                if (GameObject.Find("PlaySession").GetComponent<Toggle>().isOn) {
                    Session = "YY_T_Play";
                }
                else if (GameObject.Find("Post").GetComponent<Toggle>().isOn) {
                    Session = "YY_T_Post";
                }
                else {
                    Session = "YY_T";
                }
            }
            else if (GameObject.Find("YY_F").GetComponent<Toggle>().isOn) {
                if (GameObject.Find("PlaySession").GetComponent<Toggle>().isOn) {
                    Session = "YY_F_Play";
                }
                else if (GameObject.Find("Post").GetComponent<Toggle>().isOn) {
                    Session = "YY_F_Post";
                }
                else {
                    Session = "YY_F";
                }
            }
            else if (GameObject.Find("NN_T").GetComponent<Toggle>().isOn) {
                if (GameObject.Find("PlaySession").GetComponent<Toggle>().isOn) {
                    Session = "NN_T_Play";
                }
                else if (GameObject.Find("Post").GetComponent<Toggle>().isOn) {
                    Session = "NN_T_Post";
                }
                else {
                    Session = "NN_T";
                }
            }
            else if (GameObject.Find("NN_F").GetComponent<Toggle>().isOn) {
                if (GameObject.Find("PlaySession").GetComponent<Toggle>().isOn) {
                    Session = "NN_F_Play";
                }
                else if (GameObject.Find("Post").GetComponent<Toggle>().isOn) {
                    Session = "NN_F_Post";
                }
                else {
                    Session = "NN_F";
                }
            }
            //else if (GameObject.Find("PlaySession").GetComponent<Toggle>().isOn) {
            //    Session = "Play";
            //}
            //else if (GameObject.Find("Post").GetComponent<Toggle>().isOn) {
            //    Session = "Post";
            //}
            else {
                Session = "NA";
            }
            String path = Time + "_" + Session + ".csv";
            //String path = "C:/Users/SREAL/Documents/GitHub/Unity_AR_Animal_Exp/ARAnimal/server/dotdot.txt";
            strm = new StreamWriter(path);
        }

    }
    public String logTran(Transform tran) {
        String str = tran.position.x.ToString() + ", " + tran.position.y.ToString() + ", " + tran.position.z.ToString() + ", " + tran.rotation.x.ToString() + ", "
            + tran.rotation.y.ToString() + ", " + tran.rotation.z.ToString() + ", " + tran.rotation.w.ToString()  + ", " + tran.eulerAngles.x.ToString() + ", " +
            tran.eulerAngles.y.ToString() + ", " + tran.eulerAngles.z.ToString();
        return str;
    }
    public String animationState() {
        String str = "";
        if (rmd.Walk) {
            str += ",walk";
        }
        else if (rmd.IdleMouthOpen) {
            str += ",IdleMoutOpen";
        }
        else if (rmd.IdleMouthClosed) {
            str += ",IdleMouthClosed";
        }
        else if (rmd.IdleLong) {
            str += ",IdleLong";
        }
        else if (rmd.Jump) {
            str += ",Jump";
        }
        else if (rmd.Sniff) {
            str += ",Sniff";
        }
        else if (rmd.Scratch) {
            str += ",Scratch";
        }
        else if (rmd.SitLong) {
            str += ",SitLong";
        }
        else if (rmd.LayLong) {
            str += ",LayLong";
        }
        else if (rmd.Hit) {
            str += ",Hit";
            Debug.Log("in here");
        }
        else if (rmd.WalkDog) {
            str += ",WalkDog";
        }
        else if (rmd.Bark) {
            str += ",Bark";
        }
        else if (rmd.Dig) {
            str += ",Dig";
        }
        else if (rmd.Eat) {
            str += ",Eat";
        }
        else if (rmd.Drink) {
            str += ",Drink";
        }
        else {
            str += ",NA";
        }
        return str;
    }

    public void setLogTrue() {
        isLogging = true;
        writeString();
    }

    public void setLogFalse() {
        isLogging = false;
        strm.Close();
    }

}
#endif