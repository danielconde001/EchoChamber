using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    private Transform sole;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private AudioClip[] Footsteps;

    private void Awake()
    {
        Transform[] transformsOfChildren = GetComponentsInChildren<Transform>();
        for (int i = 0; i < transformsOfChildren.Length; i++)
        {
           if (transformsOfChildren[i].gameObject.name == "Player-Sole")
           {
               sole = transformsOfChildren[i];
           }
        }
    }
    
    public void FootstepAE()
    {
        if (playerController.IsGrounded)
        {
            audioSource.PlayOneShot(Footsteps[Random.Range(0, Footsteps.Length)]);
            Instantiate((GameObject)Resources.Load("Ripple Footsteps Effect"), sole.position, Quaternion.identity);
            Instantiate((GameObject)Resources.Load("Ripple Footsteps Reveal"), sole.position, Quaternion.identity);
        }
    }
}
