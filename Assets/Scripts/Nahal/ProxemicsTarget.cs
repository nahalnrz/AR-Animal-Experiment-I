using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProxemicsTarget : MonoBehaviour {
    public GameObject cam;

    public Vector3 offset;
    private Vector3 initPos;

	void Start () {
        initPos = this.gameObject.transform.position;
	}

	void Update () {
        this.gameObject.transform.position = offset + cam.transform.position;
	}
}
