using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowRock : MonoBehaviour
{
    [SerializeField] private float m_ThrowForce;
    [SerializeField] private uint m_MaxRocks;
    private uint currentRocksThrown = 0;
    private RockBehaviour m_Rock;

    public uint MaxRocks
    {
        get { return m_MaxRocks; }
    }

    [SerializeField]private AudioClip throwRockSFX;
    private AudioSource audioSource;
    
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            if (currentRocksThrown < m_MaxRocks)
            {
                Throw();
            }
        }
    }

    private void Throw()
    {
        audioSource.PlayOneShot(throwRockSFX);
        Vector2 toPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        m_Rock = Instantiate((GameObject)Resources.Load("Rock"), transform.position, Quaternion.identity).GetComponent<RockBehaviour>();
        m_Rock.Rigidbody2D.linearVelocity = (toPosition - (Vector2)transform.position).normalized * m_ThrowForce;
        currentRocksThrown++;
    }
}
