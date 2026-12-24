using UnityEngine;
using System;

namespace CRunners
{
    public class CRPlayerHealth : MonoBehaviour
    {
        public int MaxHealth = 100;

        public int CurrentHealth { get; private set; }

        public bool IsAlive => CurrentHealth > 0;

        public event Action<int> OnHealthChanged;
        public event Action OnPlayerDied;

        private void Awake()
        {
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0)
                return;

            CurrentHealth = Mathf.Max(
                0, CurrentHealth - amount
            );

            OnHealthChanged?.Invoke(CurrentHealth);

            if (!IsAlive)
                OnPlayerDied?.Invoke();
        }

        public void RestoreHealth(int amount)
        {
            if (amount <= 0 || !IsAlive)
                return;

            CurrentHealth = Mathf.Min(
                MaxHealth, CurrentHealth + amount
            );

            OnHealthChanged?.Invoke(CurrentHealth);
        }

        public void ResetHealth()
        {
            CurrentHealth = MaxHealth;
            OnHealthChanged?.Invoke(CurrentHealth);
        }
    }
}
