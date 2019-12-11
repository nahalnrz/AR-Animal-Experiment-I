using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class messageController : MonoBehaviour {

    private Text msg;



	void Start () {

        msg = GetComponentInChildren<Text>();
	}

    public void message(string log) {
        if (msg.text == "") {
            msg.text = "message: " + log + "\n" + msg.text;
        }
       
    }
}
