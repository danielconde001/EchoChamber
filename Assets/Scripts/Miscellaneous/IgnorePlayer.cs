using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnorePlayer : MonoBehaviour
{
    private void Awake()
    {
        Collider2D[] colliders = GetComponents<BoxCollider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            Physics2D.IgnoreCollision(PlayerManager.Instance.Player.GetComponent<Collider2D>(), colliders[i]);
        }
    }
}
