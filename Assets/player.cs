using Unity.VisualScripting;
using UnityEngine;

public class player : MonoBehaviour
{
    private Rigidbody2D rbplayer;
    [Header("Collision")]
    [SerializeField] private float GroundCheckDistance;
    [SerializeField] private LayerMask layerground;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    public bool IsGrounded;
    private float PlayerHalfHeight;

    [Header("Movement")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private float jump;
    public float XInput;
    private bool faceright = true;
    private float facedir = 1;
    private float xscale;
    private Animator anim;

    void Start()
    {
        rbplayer = GetComponent<Rigidbody2D>();
        xscale = transform.localScale.x;
        anim = GetComponent<Animator>();
        PlayerHalfHeight = SpriteRenderer.bounds.extents.y;
    }


    void Update()
    {
        HandleMovement();
        Flip();
        Jump();
        Handleanimation();
        RaycastSettings();

        //IsGrounded = Physics2D.Raycast(transform.position, Vector2.down,GroundCheckDistance, layerground);
    }

    private void RaycastSettings()
    {
        bool Hit = Physics2D.Raycast(transform.position, Vector2.down, PlayerHalfHeight, LayerMask.GetMask("Ground"));

        Debug.DrawRay(transform.position, Vector2.down * PlayerHalfHeight, Color.red);
        if (Input.GetButtonDown("Jump") && GetIsGrounded())
        {
            Jump();
        }
    }

    private bool GetIsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, PlayerHalfHeight + 0.1f, layerground);
    }

    private void Handleanimation()
    {
        anim.SetFloat("xVelocity", rbplayer.linearVelocity.x);
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            rbplayer.linearVelocity = new Vector2(rbplayer.linearVelocity.x, jump);
        }
    }

    private void Flip()
    {

        if (XInput == -1)
        {
            faceright = false;
            facedir = -1;
            transform.localScale = new Vector3(-xscale, transform.localScale.y, transform.localScale.z);

        }
        if (XInput == 1)
        {
            faceright = true;
            facedir = 1;
            transform.localScale = new Vector3(xscale, transform.localScale.y, transform.localScale.z);
        }
    }

    private void HandleMovement()
    {
        XInput = Input.GetAxisRaw("Horizontal");
        rbplayer.linearVelocity = new Vector2(XInput * speed, rbplayer.linearVelocity.y);
    }

    /*private void OrDrawGizmos ()
    {
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y - GroundCheckDistance));
    }
    */
}