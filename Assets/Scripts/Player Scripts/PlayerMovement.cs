using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 moveDirection;

    public float speed = 5f;
    private float gravity = 20f;

    public float jumpForce = 10f;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        Vector3 input = new Vector3(
            Input.GetAxis(Axis.HORIZONTAL),
            0f,
            Input.GetAxis(Axis.VERTICAL)
        );

        input = transform.TransformDirection(input);
        input *= speed;

        ApplyGravity();

        input.y = verticalVelocity;

        // SE MULTIPLICA AQUÍ (solo una vez)
        controller.Move(input * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded)
        {
            verticalVelocity = -1f;

            if (Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = jumpForce;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
    }
}
