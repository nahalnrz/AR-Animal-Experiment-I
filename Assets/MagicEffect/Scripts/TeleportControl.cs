using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeleportControl : MonoBehaviour {

    public GameObject PrefabDisappear;
    public GameObject PrefabAppear;
    public GameObject Animal;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Teleport();
        }
	}

    public void Teleport()
    {
        // generate random new position
        //float x = Random.Range(-0.4f, 0.4f);
        //float y = Random.Range(-0.4f, 0.4f);

        float x = Animal.transform.position.x;
        float y = Animal.transform.position.y;
        Teleport(x, y);
    }
    public void Teleport(float _x, float _y)
    {
        // initiate effect for disappearing on the current position of the animal
        GameObject effectDisappear = Instantiate(PrefabDisappear, Animal.transform.position, PrefabDisappear.transform.rotation) as GameObject;

        // disable all renderer in the animal
        AnimalOff();

        // get new position
        var pos = Animal.transform.position;
        //var newPos = pos + new Vector3(_x, 0f, _z);
        var newPos = pos;
        Animal.transform.position = newPos;

        // initiate effect for appearing on the new position
        GameObject effectAppear = Instantiate(PrefabAppear, Animal.transform.position, PrefabAppear.transform.rotation) as GameObject;


        // delayed enable of all renderer in the animal
        Invoke("AnimalOn", 0.8f);

    }
    public void AnimalOff()
    {
        foreach (Renderer r in Animal.GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }
    }
    public void AnimalOn()
    {
        foreach (Renderer r in Animal.GetComponentsInChildren<Renderer>())
        {
            r.enabled = true;
        }
        if (GameObject.Find("teleport")) {
            GameObject.Find("teleport").GetComponent<Toggle>().isOn = false;

        }
    }
}
