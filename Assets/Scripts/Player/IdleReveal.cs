using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleReveal : MonoBehaviour
{
    public Transform IdleRevealSpawn;
    public void Idle_Reveal()
    {
            Instantiate((GameObject)Resources.Load("Ripple_Idle"), IdleRevealSpawn.position, Quaternion.identity);
            Instantiate((GameObject)Resources.Load("Ripple_Reveal"), IdleRevealSpawn.position, Quaternion.identity);

    }
}
