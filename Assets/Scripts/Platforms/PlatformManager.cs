using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    #region Singleton
    private static PlatformManager instance;
    public static PlatformManager Instance
    {
        get
        {
            if (!FindObjectOfType<PlatformManager>())
            {
                GameObject g = new GameObject("PlatformManager");
                instance = g.AddComponent<PlatformManager>();
            }
            return instance;
        }
    }
    #endregion

    private List<SpriteRenderer> m_PlatformSpriteRenderers = new List<SpriteRenderer>();
    public List<SpriteRenderer> PlatformSpriteRenderers
    {
        get { return  m_PlatformSpriteRenderers; }
    }

    private void Awake()
    {
        instance = this;

        SpriteRenderer[] platforms = FindObjectsOfType<SpriteRenderer>();
        
        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i].gameObject.layer == LayerMask.NameToLayer("Obstacle"))
            {
                 m_PlatformSpriteRenderers.Add(platforms[i]);
            }
        }

        for (int i = 0; i <  m_PlatformSpriteRenderers.Count; i++)
        {
             m_PlatformSpriteRenderers[i].sortingOrder = i;
            
            if ( m_PlatformSpriteRenderers[i].maskInteraction != SpriteMaskInteraction.VisibleInsideMask)
            {
                 m_PlatformSpriteRenderers[i].maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
        }
    }

}

