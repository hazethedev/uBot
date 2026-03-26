using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Serazz.HealthSystem
{
    [Serializable]
    public class HealthSystem : IDamageable
    {
        public event Action<float> HealthChangeEvent;
        public event Action WastedEvent;

        public float MaxHealth;
        public float CurrentHealth;

        public float HealthWeight => CurrentHealth / MaxHealth;

        public void Init()
        {
            CurrentHealth = MaxHealth;
        }

        public void DealDamage(float damage)
        {
            if (CurrentHealth <= 0f)
            {
                return;
            }

            CurrentHealth -= damage;
            HealthChangeEvent?.Invoke(damage);

            if (CurrentHealth <= 0f)
            {
                WastedEvent?.Invoke();
                return;
            }
        }
    }
}