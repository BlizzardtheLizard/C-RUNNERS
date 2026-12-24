using UnityEngine;
using System;

namespace CRunners
{
    public class CRTimer : MonoBehaviour
    {
        public float RoundDuration = 300f;

        public float TimeRemaining { get; private set; }

        public bool IsRunning { get; private set; }

        public event Action OnTimerFinished;
        public event Action<float> OnTimerUpdated;

        private void Start()
        {
            ResetTimer();
        }

        private void Update()
        {
            if (!IsRunning)
                return;

            TimeRemaining -= Time.deltaTime;
            TimeRemaining = Mathf.Max(0f, TimeRemaining);

            OnTimerUpdated?.Invoke(TimeRemaining);

            if (TimeRemaining <= 0f)
            {
                IsRunning = false;
                OnTimerFinished?.Invoke();
            }
        }

        public void StartTimer()
        {
            if (TimeRemaining > 0f)
                IsRunning = true;
        }

        public void PauseTimer()
        {
            IsRunning = false;
        }

        public void ResetTimer()
        {
            TimeRemaining = RoundDuration;
            IsRunning = false;
        }
    }
}
