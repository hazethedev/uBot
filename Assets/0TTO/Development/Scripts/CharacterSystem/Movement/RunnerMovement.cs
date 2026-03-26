
using UnityEngine;

namespace Serazz.CharacterSystem
{
    [CreateAssetMenu(menuName = "Behaviours/Movement/Runner Movement")]
    public class RunnerMovement : TransformMovement
    {
        [SerializeField] private float m_SwerveClamp;
        [SerializeField] private float m_SwerveLerpTime;

        private Transform m_Swerver;

        private Vector3 m_SwerveOffset;
        private Vector2 m_LastMouseVector;
        private Vector2 m_SwerveDeltaVector;

        public override void OnInputStart(Vector2 input, float movementSpeed, float rotationSpeed)
        {
            Vector2 currentMouseVector = GetMidCenteredMousePosition(input).normalized;
            m_LastMouseVector = currentMouseVector;

            m_SwerveOffset = m_Swerver.localPosition;
        }

        public override void OnInput(Vector2 input, float movementSpeed, float rotationSpeed)
        {
            Vector2 currentMouseVector = GetMidCenteredMousePosition(input).normalized;
            m_SwerveDeltaVector = currentMouseVector - m_LastMouseVector;

            Vector3 newPos = m_Swerver.localPosition;
            newPos.x = m_SwerveOffset.x + m_SwerveDeltaVector.x * movementSpeed;
            newPos.x = Mathf.Clamp(newPos.x, -1 * m_SwerveClamp, m_SwerveClamp);

            m_Swerver.localPosition = Vector3.Lerp(m_Swerver.localPosition, newPos, m_SwerveLerpTime * Time.deltaTime);
        }

        public override void OnInputEnd(Vector2 input, float movementSpeed, float rotationSpeed)
        {
            m_LastMouseVector = m_SwerveDeltaVector = Vector2.zero;
        }

        protected override void OnInit(Transform transformToMove)
        {
            Transform swerver = transformToMove.Find("Swerver");
            m_Swerver = swerver == null ? transformToMove : swerver;
        }

        private Vector2 GetMidCenteredMousePosition(Vector2 input)
        {
            input.x -= Screen.width * .5f;
            input.y -= Screen.height * .5f;

            return input;
        }

        private void OnDisable() => m_SwerveOffset = m_LastMouseVector = m_SwerveDeltaVector = Vector2.zero;
    }
}