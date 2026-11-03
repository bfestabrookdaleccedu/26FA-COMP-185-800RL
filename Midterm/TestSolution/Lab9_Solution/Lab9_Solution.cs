Solution: Bouncy Ball in Unity
Here's the complete solution for the Bouncy Ball lab exercise in Unity with C#:
1. Setting Up the Scene:
Follow steps 1.1 to 1.4 from the lab instructions to create a new 2D project, import a sprite for your ball, and position it in the scene.
2. Adding Physics and Movement:
Select the ball object in the Hierarchy window.
In the Inspector window, add a Rigidbody2D component. Set the "Gravity Scale" to a value greater than 0 (e.g., 1).
3. Scripting the Ball Movement (BallController.cs):
Code snippet
public class BallController : MonoBehaviour
{
  public float movementSpeed = 5f;

  void Start()
  {
  }

  void FixedUpdate()
  {
    float horizontalMovement = Input.GetAxis("Horizontal") * movementSpeed;
    Vector2 movementVector = new Vector2(horizontalMovement, 0f);
    transform.Translate(movementVector * Time.deltaTime, Space.World);
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.tag == "Wall")
    {
      movementSpeed *= -1;
    }
  }
}


Explanation:
This script defines a movementSpeed variable for horizontal movement control.
Start() sets the initial movement speed (you can adjust this value).
FixedUpdate() is called for physics updates. Here, we get the horizontal movement input using Input.GetAxis("Horizontal") and multiply it by movementSpeed.
A movementVector is created with the horizontal movement value and a vertical value of 0 (since we're not controlling vertical movement in this example).
transform.Translate is used to move the ball horizontally based on the movementVector and adjusted for frame rate using Time.deltaTime.
OnTriggerEnter2D checks for collisions with objects tagged as "Wall". If there's a wall collision, movementSpeed is inverted to make the ball bounce in the opposite direction.
4. Adding Walls and Collisions:
Follow steps 4.1 and 4.2 from the lab instructions to create a Tilemap object and design a wall structure in the scene.
Ensure the Tilemap object has a tag named "Wall" (set this in the Inspector window).
5. Testing and Enhancement:
Save the script and play the game in Unity. You should be able to control the ball's movement and observe it bouncing off the wall.
Play around with the movementSpeed and gravity values in the Rigidbody2D component to see how they affect the ball's behavior.
Bonus Challenge:
BallController.cs (Modified):
Code snippet
public class BallController : MonoBehaviour
{
  public float movementSpeed = 5f;
  public float jumpForce = 5f;

  void Start()
  {
  }

  void FixedUpdate()
  {
    float horizontalMovement = Input.GetAxis("Horizontal") * movementSpeed;
    Vector2 movementVector = new Vector2(horizontalMovement, 0f);
    transform.Translate(movementVector * Time.deltaTime, Space.World);
  }

  void Update() // Update is called once per frame
  {
    if (Input.GetKeyDown(KeyCode.Space))
    {
      GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpForce);
    }
  }

  void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.gameObject.tag == "Wall")
    {
      movementSpeed *= -1;
    }
  }
}


Explanation:
We've added a jumpForce variable to control the upward force applied during a jump.
The Update method is used for input detection in this case. When the space key is pressed (Input.GetKeyDown(KeyCode.Space)), an upward force is applied to the ball's Rigidbody2D using GetComponent<Rigidbody2D>().AddForce. This simulates the jump.
The rest of the functionality remains the same.
This solution provides a basic bouncy ball game in Unity. Feel free to experiment further by adding sound effects, more obstacles, or scoring mechanics!
