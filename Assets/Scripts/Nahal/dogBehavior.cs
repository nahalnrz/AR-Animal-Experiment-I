using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class dogBehavior : MonoBehaviour {


    private Animator dogAnim;
    private AudioSource dogSound;
    public bool dogFall;

    private float timer;
    private float timeLimit = 2f;
    void Start () {
        dogAnim = GetComponent<Animator>();
        dogSound = GetComponent<AudioSource>();
	}
	
	
	void Update () {
        //if (Input.GetKey(KeyCode.Space)) {
        //    dogAnim.SetBool("FallOver",true);
        //    dogSound.Play();
        //}
        if (dogFall)
        {
            //dogSound.Play();
            dogAnim.SetBool("FallOver", true);
            if (GameObject.Find("dogHit")) {
                timer += Time.deltaTime;
                if (timer > timeLimit)
                {
                    dogAnim.SetBool("FallOver", false);
                    //dogSound.Stop();
                    timer = 0;
                    dogFall = false;
                }
            }
        }
        else {
            dogAnim.SetBool("FallOver", false);
            if (GameObject.Find("dogHit")) {
                //dogSound.Stop();
                GameObject.Find("dogHit").GetComponent<Toggle>().isOn = false;
            }
               
        }
	}
}
