using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AEReference : MonoBehaviour
{
    [SerializeField] private Vector2 offset;

    public void SpawnRevealAreaAE()
    {
        Instantiate((GameObject)Resources.Load("Ripple Footsteps Effect"), transform.position + (Vector3)offset, Quaternion.identity);
        Instantiate((GameObject)Resources.Load("Ripple Footsteps Reveal"), transform.position + (Vector3)offset, Quaternion.identity);
    }
}
