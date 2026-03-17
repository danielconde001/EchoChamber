using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerSpriteFlip : MonoBehaviour
{
    private PlayerController playerController;
    private bool facingRight;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        this.facingRight = playerController.FacingRight;
    }

    private void Update()
    {
        if (playerController.FacingRight != this.facingRight)
        {
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
            this.facingRight = playerController.FacingRight;
        }
    }
}
