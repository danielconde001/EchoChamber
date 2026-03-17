using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockBehaviour : MonoBehaviour
{
    [SerializeField] private LayerMask m_ObstacleLayerMask;
    [SerializeField] private uint m_MaxContacts;
    [SerializeField] private AudioClip rockImpactSFX;

    private AudioSource audioSource;

    private Rigidbody2D m_Rigidbody2D;
    public Rigidbody2D Rigidbody2D
    {
        get { return m_Rigidbody2D; }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        Physics2D.IgnoreCollision(this.GetComponent<Collider2D>(), GameObject.Find("Player").GetComponent<Collider2D>());
        m_Rigidbody2D = this.GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        StartCoroutine(PrepareSelfDestroy());
    }

    private uint currentContacts = 0;
    private void OnCollisionEnter2D(Collision2D other)
    {
        if ((other.gameObject.layer == LayerMask.NameToLayer("Obstacle") || 
        other.gameObject.layer == LayerMask.NameToLayer("Interactable") ) && currentContacts < m_MaxContacts)
        {
            currentContacts++;
            audioSource.volume /= currentContacts;
            audioSource.PlayOneShot(rockImpactSFX);
           // GameObject revealAreaObj = Instantiate((GameObject)Resources.Load("RevealArea"), (Vector3)other.contacts[0].point, Quaternion.identity);
            //RevealAreaBehaviour revealArea = revealAreaObj.GetComponent<RevealAreaBehaviour>();
            //SetRevealAreaSettings(ref revealArea, ref other);
            
            Instantiate((GameObject)Resources.Load("Ripple Reveal"), (Vector3)other.contacts[0].point, Quaternion.identity);
            Instantiate((GameObject)Resources.Load("Ripple Effect"), (Vector3)other.contacts[0].point, Quaternion.identity);
        }
    }

    private void SetRevealAreaSettings(ref RevealAreaBehaviour revealArea, ref Collision2D platformContacted)
    {
        for (int i = 0; i < PlatformManager.Instance.PlatformSpriteRenderers.Count; i++)
            {
                if (platformContacted.gameObject == PlatformManager.Instance.PlatformSpriteRenderers[i].gameObject)
                {
                    revealArea.SpriteMask.isCustomRangeActive = true;
                    revealArea.SpriteMask.frontSortingLayerID = SortingLayer.NameToID("Mask"); 
                    revealArea.SpriteMask.backSortingLayerID = SortingLayer.NameToID("Mask");
                    revealArea.SpriteMask.frontSortingOrder = PlatformManager.Instance.PlatformSpriteRenderers[i].sortingOrder;
                    revealArea.SpriteMask.backSortingOrder = PlatformManager.Instance.PlatformSpriteRenderers[i].sortingOrder - 1;
                }
            }
    }

    private IEnumerator PrepareSelfDestroy()
    {
        while (currentContacts < m_MaxContacts)
        {
            yield return new WaitForEndOfFrame();
        }

        Destroy(this.gameObject, 3);
    }
}
