#if UNITY_WSA || UNITY_WSA_10_0
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.WSA;
using UnityEngine.XR.WSA.Persistence;

public class WorldAnchorScript : MonoBehaviour {


    public bool isAnchored;
    private string GameObjectName = "cat";
    private WorldAnchorStore anchorStore;


    public void saveAnchor()
    {

        WorldAnchor anchor = gameObject.AddComponent<WorldAnchor>();
        bool retTrue = anchorStore.Save("cat", anchor);
        if (!retTrue)
        {
            Debug.Log("Anchor save failed.");
        }
        isAnchored = true;
        
    }

    public void removeAnchor()
    {
     
        WorldAnchor anchor = gameObject.GetComponent<WorldAnchor>();
        if (anchor)
        {
            DestroyImmediate(anchor);
            isAnchored = false;
        }
        else
        {
            Debug.Log("no anchor to delete");
        }
    }

}
#endif