using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody2D rd;
    public float speed = 5f;
    public float jumpForce = 7f;
    private bool isGrounded;

    private Animator animator; 

    private bool facinRight = true;
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        float speedAnimation = Mathf.Abs(move);

        animator.SetFloat("Speed",speedAnimation);

        rd.linearVelocity = new Vector2(move * speed, rd.linearVelocity.y);

        if(move > 0 && !facinRight)
        {
            Flip();
        }
        else if(move < 0 && facinRight)
        {
            Flip();
        }


        //salto
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            isGrounded = false;

            animator.SetBool("IsJump",true);

        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("IsJump",false);
        }
    }

    void Flip()
    {
        facinRight = !facinRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    } 
    
}
