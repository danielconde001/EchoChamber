using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(AudioSource))]
public class BellBehaviour : MonoBehaviour
{
    [SerializeField] KeyCode useKey;
    [SerializeField] float cooldownAfterUse;
    [SerializeField] AudioClip useClip;
    AudioSource audioSource;
    float currentTimer = 0f;
    bool usable = false;

    private void Awake() 
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = useClip;
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.tag == "Player")
        {
           usable = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        if (other.tag == "Player")
        {
           usable = false;
        }
    }

    void Update()
    {   
        if (currentTimer > 0)
        {
            currentTimer -= Time.deltaTime;
        }

        if (usable && currentTimer <= 0)
        {
            if (Input.GetKeyDown(useKey))
            {
                Use();
            }
        }
    }

    void Use()
    {
        audioSource.PlayOneShot(useClip);
        currentTimer = cooldownAfterUse;
        Instantiate((GameObject)Resources.Load("RevealArea_Bell"), transform.position, Quaternion.identity);
        Instantiate((GameObject)Resources.Load("Ripple_Bell"), transform.position, Quaternion.identity);
    }
}
