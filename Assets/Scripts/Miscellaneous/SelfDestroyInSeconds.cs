using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestroyInSeconds : MonoBehaviour
{
    [SerializeField] private float m_SecondsBeforeDestruction;

    private void Start()
    {
        Destroy(this.gameObject, m_SecondsBeforeDestruction);
    }
}
