using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetSortingLayerEqualToReference : MonoBehaviour
{
    [SerializeField] private SpriteRenderer platformSpriteRenderer;
    [SerializeField] private int addedIndexToSortingLayer = 0;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        spriteRenderer.sortingLayerID = platformSpriteRenderer.sortingLayerID;
        spriteRenderer.sortingOrder = platformSpriteRenderer.sortingOrder + addedIndexToSortingLayer;
    }
}
