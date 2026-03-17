using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    #region Singleton
    private static PlayerManager instance;
    public static PlayerManager Instance
    {
        get 
        {
            if (!FindObjectOfType<PlayerManager>())
            {
                GameObject g = new GameObject("PlayerManager");
                instance = g.AddComponent<PlayerManager>();
            }
            return instance;
        }
    }
    #endregion

    private GameObject player;
    public GameObject Player
    {
        get
        {
            return player;
        }
    }

    private void Awake()
    {
        instance = this;
        player = GameObject.FindGameObjectWithTag("Player");
    }
}
