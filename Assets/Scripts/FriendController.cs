using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //A variable we will use later to control movement options like speed, gravity
    public Rigidbody2D rigidBody;

    //This variable will communicate with the animator window to tell the sprite what animaiton to play
    public Animator animator;

    //This will be use to get numbers in x and y to translate into inputs for the animatir winow
    private Vector2 input;

    //This is just to control how fast the player moves
    public float speed;

    public float jumpVelocity = 20;

    private float inputX;
    private bool jumpPressed;
    private bool isGrounded;
    private float facing = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            //"GetComponent" is telling Unity to grab a Component from the inspector
            //We are then assigning this component to our variables we created
            //This way we dont have to drag and drop the component in if we want to reuse the scirpt
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        /*Here we are assigning our input variable the number that is showing in the 
          respective locations in the Input Manager (this is where the controls are coming from aswell)
          So in Edit - Project Setting - Input Manager we can control what buttons effect the value
          (negative is -1, Positive is 1)
         */

        //So our x axis is equal to whatever horizontal is in the Input Manager...
        //Which will be -1 if moving negative (Left), 0 if no inputs, and 1 if moving positive (Right)
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        //Same with y axis
        //It will be -1 if moving negative (Down), 0 if no inputs, and 1 if moving positive (up)


        //This is used to round the floats to a whole number (very important step because computers are weird)
        input.Normalize();

        //This line is telling the animator to assign the value to a string that is in the animator
        //So in the first line we are setting the string "moveX" the value of input.x (which we set earlier)
        animator.SetFloat("moveX", input.x);
        animator.SetFloat("moveY", input.y);
        //Its the same for y, except it will be input.y. The spelling is VERY IMPORTANT

        //Jumping
        if(Input.GetButtonDown("Jump"))
        {
            //jumpPressed = true;
            rigidBody.AddForce(Vector2.up * jumpVelocity, ForceMode2D.Impulse);
        }


    }

    private void FixedUpdate()
    {

        rigidBody.linearVelocity = input * speed;

        
    }

}
