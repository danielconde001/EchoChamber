using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialAccess : MonoBehaviour
{
    [SerializeField] float outlineThickenRate;
    [SerializeField] float maxOutlineThickness;
    Renderer rend;
    
    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(IncreaseOutlineThickness());
        }
    }

    IEnumerator IncreaseOutlineThickness()
    {
        float n = 0;
        while (n < maxOutlineThickness)
        {
            n += outlineThickenRate;
            rend.material.SetFloat("_OutlineThickness", n);
            yield return new WaitForEndOfFrame();
        }
    }
}
