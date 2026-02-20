using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private Joystick Joystick;
    [SerializeField] private float speed;
    [SerializeField] private float leftRightSpeed;
    [SerializeField] private Vector2 minMaxX;
    private bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!canMove) return;
        float clampedX = Mathf.Clamp(transform.position.x, minMaxX.x, minMaxX.y);
        transform.position = new Vector3(clampedX, 1f, transform.position.z);
        rb.linearVelocity = new Vector3(Joystick.Horizontal * leftRightSpeed + Time.deltaTime, rb.angularVelocity.y, speed);
    }

    public void StopMovement()
    {
        canMove = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
    public void ResumeMovement()
    {
        canMove = true;
    }

}
