using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatTextureD : MonoBehaviour {

    public GameObject cat;
    private Renderer rend;
    public Texture2D[] textureArray;

    void Start () {
        rend = cat.GetComponentInChildren<Renderer>();
        cat.SetActive(false);
	}
	

    public void tex0() {

        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[0]);

    }
    public void tex1()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[1]);
    }
    public void tex2()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[2]);
    }
    public void tex3()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[3]);
    }
    public void tex4()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[4]);
    }
    public void tex5()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[5]);
    }
    public void tex6()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[6]);
    }
    public void tex7()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[7]);
    }
    public void tex8()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[8]);
    }
    public void tex9()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[9]);
    }
    public void tex10()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[10]);
    }
    public void tex11()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[11]);
    }
    public void tex12()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[12]);
    }
    public void tex13()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[13]);
    }
    public void tex14()
    {
        cat.SetActive(true);
        rend.material.SetTexture("_MainTex", textureArray[14]);
    }
}
