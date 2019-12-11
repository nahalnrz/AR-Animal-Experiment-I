using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class canvasControllerD : MonoBehaviour {
    public GameObject Info2;
    public GameObject Info1;
    public GameObject next1;
    public GameObject next2;
    public GameObject back2;
    public GameObject nameBox;
    public GameObject instructionBox;
    public GameObject catBox;
    private string catName;
    public InputField name;
    public GameObject cat;
    public GameObject Final;
    public Text finalMsg;
    private Animator anim;

    public void Start()
    {
        anim = cat.GetComponent<Animator>();
        cat.SetActive(false);
    }

    public void NEXT1() {
        Info1.SetActive(false);
        next1.SetActive(false);
        Info2.SetActive(true);
        nameBox.SetActive(true);
    }
    public void BACK2() {
        Info2.SetActive(false);
        Info1.SetActive(true);
        next1.SetActive(true);
        nameBox.SetActive(false);
    }
    public void NEXT2() {
        nameBox.SetActive(false);
        instructionBox.SetActive(false);
        catBox.SetActive(false);
        Final.SetActive(true);
        catName = name.text;
        finalMsg.fontSize = 40;
        finalMsg.text = "Here's your virtual animal, " + catName + "!";
        cat.transform.position = new Vector3(0, 0.5f, cat.transform.position.z);
        cat.transform.eulerAngles = new Vector3(cat.transform.eulerAngles.x, 200, cat.transform.eulerAngles.z);
        anim.SetBool("toFinal",true);
       
    }

}
