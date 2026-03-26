
using UnityEngine;

namespace Serazz.CharacterSystem
{
    public interface ICharacterMovement
    {
        void Initialize(Transform transformToMove);

        void OnInputStart(Vector2 input, float movementSpeed, float rotationSpeed);
        void OnInput(Vector2 input, float movementSpeed, float rotationSpeed);
        void OnInputEnd(Vector2 input, float movementSpeed, float rotationSpeed);
    }
}