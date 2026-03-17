using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeart : MonoBehaviour
{
    private Animator anim;
    //public GameObject HeartBits;
  
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.R))
        {
      
            anim.SetBool("takeDamage", true);
            Instantiate((GameObject)Resources.Load("HeartBits"), transform.position, Quaternion.identity);
        }
        else
        {
            anim.SetBool("takeDamage", false);

        }
    }
}
