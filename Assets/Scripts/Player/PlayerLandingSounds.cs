using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public sealed class PlayerLandingSounds : MonoBehaviour
{
    PlayerController playerController;
    
    [SerializeField] Transform sole;
    [SerializeField] AudioClip landingClip;
    bool clipPlayable = false;

    private void Awake() 
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if(playerController.IsGrounded)
        {
            if (clipPlayable)
            {
                playerController.AudioSource.PlayOneShot(landingClip);
                Instantiate((GameObject)Resources.Load("Ripple Effect"), sole.position, Quaternion.identity);
                Instantiate((GameObject)Resources.Load("Ripple Reveal"), sole.position, Quaternion.identity);
                clipPlayable = false;
            }
        }

        if (playerController.IsGrounded == false)
        {
            clipPlayable = true;
        }
    }
}
