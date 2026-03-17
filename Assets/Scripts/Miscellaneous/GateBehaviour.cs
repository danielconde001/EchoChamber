using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateBehaviour : MonoBehaviour
{
    [SerializeField] private float rotationAngleToAdd;
    [SerializeField] private bool rotateClockwise;
    [SerializeField] private float rotationSpeed;

    public void Activate()
    {
        StartCoroutine(ActivateCoroutine());
    }

    private IEnumerator ActivateCoroutine()
    {
        float i = 0;
        while (true)
        {
            if(!rotateClockwise)
            {
                transform.eulerAngles += transform.forward * rotationSpeed * Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
            else
            {
                transform.eulerAngles -= transform.forward * rotationSpeed * Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

            if (rotationAngleToAdd > 0)
                i += (1 * rotationSpeed * Time.deltaTime);

            else if (rotationAngleToAdd <= 0)
                i -= (1 * rotationSpeed * Time.deltaTime);

            if (rotateClockwise)
            {
                if (i <= rotationAngleToAdd)
                    yield break;
            }

            if (!rotateClockwise)
            {
                if (i >= rotationAngleToAdd)
                    yield break;
            }

        }
    }
}
