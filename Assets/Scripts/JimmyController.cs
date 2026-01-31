using UnityEngine;
using UnityEngine.InputSystem;

public class JimmyController : MonoBehaviour
{
    public Rigidbody2D rb;

    public Animator anim;

    private Vector2 input;

    public float speed;

    private float jump = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {

        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jump = 1;
        } else
        {
            jump = -1;
        }



            anim.SetFloat("moveX", input.x);
        anim.SetFloat("moveY", input.y);
        anim.SetFloat("jump", jump);

    }

    private void FixedUpdate()
    {

        rb.linearVelocity = input * speed;
    }
}
