
using UnityEngine;

namespace Serazz.CharacterSystem
{
    [CreateAssetMenu(menuName = "Behaviours/Movement/Joystick Movement")]
    public class JoystickMovement : RigidbodyMovement
    {
        private Transform m_Transform;

        protected override void OnInit(Transform transformToMove) => m_Transform = transformToMove;

        public override void OnInput(Vector2 input, float speed, float rotationSpeed)
        {
            float facingDirection = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;

            if (facingDirection != 0)
            {
                Quaternion rot = Quaternion.Euler(facingDirection * Vector3.up);
                m_Transform.rotation = Quaternion.Slerp(m_Transform.rotation, rot, rotationSpeed * Time.deltaTime);
            }

            Rigidbody.velocity = new Vector3(input.x, 0, input.y) * speed;
        }

        public override void OnInputStart(Vector2 input, float speed, float rotationSpeed) { }
        public override void OnInputEnd(Vector2 input, float speed, float rotationSpeed) { Rigidbody.velocity = Vector3.zero; }
    }
}