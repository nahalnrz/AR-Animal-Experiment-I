using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MagicEffectControl : MonoBehaviour {
    ParticleSystem magicEffect;
    bool isMagicOn;
    public float timer;
    public float timeLimit;


	void Start () {
        isMagicOn = false;
        magicEffect = GetComponent<ParticleSystem>();	
	}
	

	void Update () {
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    if (isMagicOn)
        //    {
        //        MagicOff();
        //    }
        //    else
        //    {
        //        MagicOn();
        //    }
        //    isMagicOn = !isMagicOn;
        //}

        //A timer that will turn sparkle off after a certain amount of time
        if (isMagicOn && timer < timeLimit)
        {
            timer += Time.deltaTime;
        }
        if (timer > timeLimit)
        {
            MagicOff();
            if (GameObject.Find("sparkle") == true)
            {
                GameObject.Find("sparkle").GetComponent<Toggle>().isOn = false;
                timer = 0;
            }
        }

    }
    public void MagicOn()
    {
        magicEffect.Play();
        isMagicOn = true;
    }
    public void MagicOff()
    {
        magicEffect.Stop();
        isMagicOn = false;
    }
}
