using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed;
    private Vector2 _moveDirection;
    public InputActionReference flapAction; // flap action for bird
    public InputActionReference fireAction; // fire action for bird
    public LogicScript logic;
    public bool birdAlive = true;
    // private void FixedUpdate()
    // {
    //     rb.linearVelocity = new Vector2(_moveDirection.x * moveSpeed, _moveDirection.y * moveSpeed);
    // }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.name = "Joe Birdington"; // Đặt tên cho GameObject
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        _moveDirection = flapAction.action.ReadValue<Vector2>();
        if (_moveDirection.y == 1 && birdAlive)
        {
            Debug.Log("Flap!");
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.up * moveSpeed;
        }
        else if (fireAction.action.triggered)
        {
            Debug.Log("Fired!");
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        birdAlive = false;
    }
}
