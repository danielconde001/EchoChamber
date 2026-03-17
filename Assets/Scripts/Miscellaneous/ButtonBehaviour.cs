using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ButtonBehaviour : MonoBehaviour
{
    [SerializeField] Animator anim;
    [SerializeField] GateBehaviour gate;
    [SerializeField] AudioClip clip;
   
    AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private bool triggered = false;
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (triggered)
            return;

        if (other.tag == "Player" || other.GetComponent<RockBehaviour>())  
        {
            audioSource.PlayOneShot(clip);
            anim.SetBool("isPressed", true);
            gate.Activate();
            triggered = true;
        }  
    }
}
