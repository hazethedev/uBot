using Serazz.CharacterSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public FloatingJoystick Joystick;
    public float ForwardSpeed = 10f;
    public float AngularSpeed = 10f;
    public CharacterMovementBase CharacterMovement;

    public bool CanMove = true;

    private void Awake()
    {
        CharacterMovement.Initialize(transform);
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 input = Joystick.Direction;

        if (!CanMove)
        {
            input = Vector2.zero;
        }

        if (Input.GetMouseButtonDown(0))
        {
            CharacterMovement.OnInputStart(input, ForwardSpeed, AngularSpeed);
        }
        else if (Input.GetMouseButton(0))
        {
            CharacterMovement.OnInput(input, ForwardSpeed, AngularSpeed);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            CharacterMovement.OnInputEnd(input, ForwardSpeed, AngularSpeed);
        }
    }
}
