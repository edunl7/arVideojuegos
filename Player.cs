using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float speed;
    public FixedJoystick joystick;
    [SerializeField]
    private Rigidbody rb;

    public void FixedUpdate()
    {
        Vector3 newPosition=rb.position + new Vector3(joystick.Horizontal,0.0f, joystick.Vertical * speed*Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }
}
