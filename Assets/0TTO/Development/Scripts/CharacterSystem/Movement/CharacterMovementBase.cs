
using UnityEngine;

namespace Serazz.CharacterSystem
{
    public abstract class CharacterMovementBase : ScriptableObject, ICharacterMovement
    {
        public abstract void Initialize(Transform transformToMove);

        public abstract void OnInputStart(Vector2 input, float movementSpeed, float rotationSpeed);
        public abstract void OnInput(Vector2 input, float movementSpeed, float rotationSpeed);
        public abstract void OnInputEnd(Vector2 input, float movementSpeed, float rotationSpeed);
    }
}