using UnityEngine;



public class PlayerMovement : MonoBehaviour

{

    public float speed = 5f;

    public float jumpForce = 7f;



    private Rigidbody2D rb;

    private bool isGrounded;
    public bool IsGrounded => isGrounded;




    void Start()

    {

        rb = GetComponent<Rigidbody2D>();

    }



    void Update()

    {

        float movement = Input.GetAxisRaw("Horizontal");



        rb.linearVelocity = new Vector2(

        movement * speed, rb.linearVelocity.y);



        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)

        {

            rb.linearVelocity = new Vector2(

            rb.linearVelocity.x, jumpForce);



            isGrounded = false;

        }

    }



    void OnCollisionEnter2D(Collision2D collision)

    {

        if (collision.gameObject.CompareTag("Ground"))

        {

            isGrounded = true;

        }

    }



    void OnCollisionExit2D(Collision2D collision)

    {

        if (collision.gameObject.CompareTag("Ground"))

        {

            isGrounded = false;

        }

    }

}