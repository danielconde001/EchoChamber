using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.UI.Image))]
public class Fader : MonoBehaviour
{
    #region Singleton
    private static Fader instance;
    public static Fader Instance
    {
        get
        {
            if (FindObjectOfType<Fader>() == null)
            {
                GameObject g = new GameObject();
                instance = g.AddComponent<Fader>();
                g.transform.SetParent(GameObject.FindGameObjectWithTag("MainCanvas").transform, false);
            }
            return instance;
        }
    }
    #endregion

    private UnityEngine.UI.Image image;
    public UnityEngine.UI.Image Image { get { return image; } }

    private void Awake() 
    {
        instance = this;
        image = GetComponent<UnityEngine.UI.Image>();   
    }
}
