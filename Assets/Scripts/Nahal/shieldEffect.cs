using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class shieldEffect : MonoBehaviour {

    public float timeBound = 10;
    public float timer1 = 0;
    private bool isShieldOn;
    private ParticleSystem parSys;
    private AudioSource audioS;
    public GameObject shield;



	void Update () {

     
            parSys = shield.GetComponent<ParticleSystem>();
            audioS = shield.GetComponent<AudioSource>();



        if (isShieldOn && timer1 < timeBound)
        {
            timer1 += Time.deltaTime;
        }
        if (timer1 > timeBound)
        {
            shieldOff();
            if (GameObject.Find("shield") == true)
            {
                GameObject.Find("shield").GetComponent<Toggle>().isOn = false;
                timer1 = 0;
            }
        }

    }

    public void shieldOn() {
        parSys.Play();
        audioS.Play();
        isShieldOn = true;
    }
    public void shieldOff() {   
        parSys.Stop();
        audioS.Stop();
        isShieldOn = false;
        shield.SetActive(false);
    }
}
