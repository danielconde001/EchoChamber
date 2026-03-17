using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RevealAreaBehaviour : MonoBehaviour
{
    [SerializeField] private float m_GrowthRate;
    [SerializeField] private float m_ShrinkRate;
    [SerializeField] private float m_MaxRadius;
    [SerializeField] private bool m_IsPermanent;
    [SerializeField] private float m_TimeBeforeShrinking;
    
    private SpriteMask m_SpriteMask;
    public SpriteMask SpriteMask
    {
        get { return m_SpriteMask; }
    }

    private void Awake()
    {
        m_SpriteMask = GetComponent<SpriteMask>();
    }

    private void Start ()
    {
        StartCoroutine(EnlargeRadius());
    }

    private IEnumerator EnlargeRadius()
    {
        while (transform.localScale.x < (m_MaxRadius*2))
        {
            transform.localScale += ((Vector3)Vector2.one * m_GrowthRate) * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        if (!m_IsPermanent)
        {
            yield return null;
        }

        yield return new WaitForSeconds(m_TimeBeforeShrinking);

        while (transform.localScale.x > 0)
        {
            transform.localScale -= ((Vector3)Vector2.one * m_ShrinkRate) * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        Destroy(gameObject);
    }
}
