using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlareEffect : MonoBehaviour {

    public ParticleSystem flareEffect1;
    bool isFlareOn;
    public float timer;
    public float timeLimit;

    void Start () {
        isFlareOn = false;
        flareEffect1 = GetComponent<ParticleSystem>();

    }
	

	void Update () {
        if (isFlareOn && timer < timeLimit)
        {
            timer += Time.deltaTime;
        }
        if (timer > timeLimit)
        {
            FlareOff();
            if (GameObject.Find("flare") == true)
            {
                GameObject.Find("flare").GetComponent<Toggle>().isOn = false;
                timer = 0;
            }
        }
    }

    public void FlareOn() {
        flareEffect1.Play();
        isFlareOn = true;

    }
    public void FlareOff() {
        flareEffect1.Stop();
        isFlareOn = false;
    }
}

