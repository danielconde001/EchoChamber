using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float m_Speed;
    [SerializeField] private float m_JumpForce;
    [SerializeField] private float m_JumpResistance;
    [SerializeField] private uint m_NumberOfExtraJumps;
    [SerializeField] private AudioClip[] JumpSounds;
    [SerializeField] private AudioClip[] LandingSounds;
    
    private bool m_FacingRight = true;
    public bool FacingRight{ get { return m_FacingRight; } }
    
    private float m_MoveInput;
    private float defaultGravityScale;
    
    [Header("Climbing Settings")]
    [SerializeField] private float m_ClimbingReach;
    [SerializeField] private float m_ClimbingSpeed;
    [SerializeField] private float m_WallJumpForce;
    [SerializeField] private KeyCode m_ClimbKey;
    [SerializeField] private LayerMask m_WallLayerMask;
    private float m_ClimbInput;
    private bool m_IsClimbing = false;

    [Header("Ground Checker Settings")]
    [SerializeField] private float m_CheckRadius;
    [SerializeField] private LayerMask m_GroundLayerMask;
    private Transform m_GroundCheck;
    private bool m_IsGrounded;
    public bool IsGrounded { get { return m_IsGrounded; } }

    private Rigidbody2D m_Rigidbody2D;
    private SpriteRenderer m_SpriteRenderer;
    private Collider2D m_Collider2D;
    private float playerHeight;
    private float playerWidth;

    //added code for animations
    private Animator anim;

    private AudioSource audioSource;
    public AudioSource AudioSource { get { return audioSource; } }

    private void Awake()
    {   
        // jovi
        anim = GetComponentInChildren<Animator>();
        //
        m_Rigidbody2D = GetComponent<Rigidbody2D>();
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
        m_Collider2D = GetComponent<Collider2D>();
        defaultGravityScale = m_Rigidbody2D.gravityScale;
        
        CapsuleCollider2D capsCollider = (CapsuleCollider2D)m_Collider2D;
        playerHeight = capsCollider.size.y / 2;
        playerWidth = capsCollider.size.x / 2;

        audioSource = GetComponent<AudioSource>();

        // Searches for Ground Check gameobject in children
        SearchForGroundCheckObjectInChildren();

    }

    private void FixedUpdate()
    {
        MoveInput();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.P))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
        JumpInput();
        Climb();
    }

    private void MoveInput()
    {
        m_IsGrounded = Physics2D.OverlapCircle(m_GroundCheck.position, m_CheckRadius, m_GroundLayerMask);

        if (m_IsClimbing)
        {
            return;
        }

        m_MoveInput = Input.GetAxisRaw("Horizontal");
        m_Rigidbody2D.linearVelocity = new Vector2(m_MoveInput * m_Speed, m_Rigidbody2D.linearVelocity.y);

        if (m_MoveInput != 0 && m_IsGrounded)  
        {
            anim.SetBool("isWalking", true);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }

        Flip(); 
    }

    private void Flip()
    {
        if (m_MoveInput > 0)
        {
            m_FacingRight = true;
        } 

        else if (m_MoveInput < 0)
        {
            m_FacingRight = false;
        }
    }

    [SerializeField]private uint currentNumberOfExtraJumpsUsed = 0;
    private void JumpInput()
    {
        if (m_IsClimbing)
        {
            return;
        }

        if (m_IsGrounded)
        {
            anim.SetBool("isJumping", false);
            currentNumberOfExtraJumpsUsed = 0;
            m_Rigidbody2D.gravityScale = defaultGravityScale;
        }

        else
        {
            //jovi
            anim.SetBool("isJumping", true);
            //
        }
        if (!m_IsGrounded)
        {
            m_Rigidbody2D.gravityScale = m_JumpResistance;
        }

        if(Input.GetButtonDown("Jump") && m_IsGrounded)
        {
            audioSource.PlayOneShot(JumpSounds[Random.Range(0, JumpSounds.Length)]);
            Jump(Vector2.up * m_JumpForce);
        }

        else if(Input.GetButtonDown("Jump") && currentNumberOfExtraJumpsUsed < m_NumberOfExtraJumps && !m_IsGrounded)
        {
            Jump(Vector2.up * m_JumpForce);

            if (!m_IsClimbing)
            {
                currentNumberOfExtraJumpsUsed++;
            }
        } 
    }

    private void Jump(Vector2 jumpDirection)
    {
        m_Rigidbody2D.linearVelocity = jumpDirection;
    }

    private void Climb()
    {
        float distanceToWall = 0;
        m_IsClimbing = WallCheck(ref distanceToWall) && (Input.GetKey(m_ClimbKey) || Input.GetMouseButton(1));
        //jovi

        if (!m_IsClimbing)
        {
            anim.SetBool("isClimbing", false);
            anim.SetBool("IsGrabbing", false);
        }
        if (m_IsClimbing)
        {
            ClipToWall(distanceToWall); // so that theres no space between the player and wall while climbing
            m_Rigidbody2D.gravityScale = 0;

            //jovi
            anim.SetBool("IsGrabbing", true);
            ClimbInput();
        }
    }

    private void ClimbInput()
    {
        m_ClimbInput = Input.GetAxisRaw("Vertical");

        m_Rigidbody2D.linearVelocity = Vector2.up * (m_ClimbInput * m_ClimbingSpeed);

        //jovi
        if (m_ClimbInput != 0)
        {
            anim.SetBool("isClimbing", true);
        }
        else
        {
            anim.SetBool("isClimbing", false);
        }

        if (Input.GetButtonDown("Jump") && m_IsClimbing)
        {
            m_IsClimbing = false;
            canCheckForWalls = false;
            Invoke("ReactivateWallChecker", 0.2f);
            Vector2 jumpDirectionFromWall = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            
            // if player jumps left or right only
            if (jumpDirectionFromWall.y == 0)
            {
                float x = jumpDirectionFromWall.x;
                float y = 1;
                Jump(Vector2.ClampMagnitude(new Vector2(x, y), 1) * m_WallJumpForce);
            }

            else
            {
                Jump(Vector2.ClampMagnitude(jumpDirectionFromWall, 1) * m_WallJumpForce);
            }
            
        }
    }

    private void ClipToWall(float distanceToWall)
    {
        if (distanceToWall > playerWidth/2)
        {
            if (m_FacingRight)
            {
                transform.position += (Vector3)(Vector2.right * (distanceToWall - playerWidth));
            }

            if (!m_FacingRight)
            {
                transform.position -= (Vector3)(Vector2.right * (distanceToWall - playerWidth));
            }
        }
    }

    private bool canCheckForWalls = true;
    private bool WallCheck(ref float distanceToWall)
    {
        if (!canCheckForWalls)
        {
            return false;
        }

        for (int i = 0; i < 3; i++)
        {
            Vector2 rayOrigin = (Vector2)transform.position - (Vector2.up * (playerHeight/2));
            Vector2 yOffset = (Vector2.up * ((playerHeight/2) * i)) + m_Collider2D.offset;
            Vector2 rayDir = m_FacingRight ? Vector2.right : -Vector2.right;
            float dist = playerWidth + m_ClimbingReach;
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin +  yOffset, rayDir, dist, m_WallLayerMask);
            if (hit)
            {
                distanceToWall = Mathf.Abs(hit.point.x - transform.position.x);
                return true;
            }
        }

        return false;
    }

    private void ReactivateWallChecker()
    {
        canCheckForWalls = true;
    }

    private void SearchForGroundCheckObjectInChildren()
    {
        if (m_GroundCheck == null)
        {
            if (transform.childCount > 0)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    if (transform.GetChild(i).name == "Ground Check")
                    {
                        m_GroundCheck = transform.GetChild(i);
                        return;
                    }
                }
            }

            GameObject newGameObject = new GameObject("Ground Check");
            newGameObject.transform.parent = this.transform;
            newGameObject.transform.localPosition = new Vector3(0, -(playerHeight/2), 0) + (Vector3)m_Collider2D.offset;
            m_GroundCheck = newGameObject.transform;
        }
    }

    #region  Gizmos
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Ground check
        Gizmos.DrawWireSphere(transform.position - (Vector3)(Vector2.up * GetComponent<CapsuleCollider2D>().size.y/2) + (Vector3)GetComponent<Collider2D>().offset, m_CheckRadius);

        // Wall check
        for (int i = 0; i < 3; i++)
        {
            Vector2 rayOrigin = (Vector2)transform.position - (Vector2.up * (GetComponent<CapsuleCollider2D>().size.y/2)) + (Vector2)(GetComponent<Collider2D>().offset);
            Vector2 yOffset = Vector2.up * ((GetComponent<CapsuleCollider2D>().size.y/2) * i);
            Vector2 rayDir = m_FacingRight ? Vector2.right : -Vector2.right;
            Gizmos.DrawRay(rayOrigin + yOffset, rayDir * ((GetComponent<CapsuleCollider2D>().size.x/2) + m_ClimbingReach));
        }
    }
    #endregion
}
