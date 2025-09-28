//GameFeatures.cs

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GameFeatures
{
    public class DifficultyManager
    {
        public string CurrentDifficulty { get; private set; } = "Easy";

        public Dictionary<string, int> DifficultyDiffs { get; private set; } = new Dictionary<string, int>()
        {
            {"Easy", 3},
            {"Medium", 3},
            {"Hard", 5}
        };

        public void SetDifficulty(string difficulty)
        {
            if (DifficultyDiffs.ContainsKey(difficulty))
                CurrentDifficulty = difficulty;
        }

        public int GetExpectedDifferences() => DifficultyDiffs[CurrentDifficulty];
    }

    public class TimeModeManager
    {
        private Timer _timer;
        private int _secondsLeft;

        public event Action<int> OnTimeTick;
        public event Action OnTimeUp;

        public void Start(int seconds)
        {
            _secondsLeft = seconds;

            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer.Dispose();
            }

            _timer = new Timer { Interval = 1000 };
            _timer.Tick += Timer_Tick;

            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _secondsLeft--;
            OnTimeTick?.Invoke(_secondsLeft);

            if (_secondsLeft <= 0)
            {
                _timer.Stop();
                OnTimeUp?.Invoke();
            }
        }

        public void Stop()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer.Dispose();
                _timer = null;
            }
        }
    }

    public class AttemptModeManager
    {
        public int RemainingAttempts { get; private set; }

        public event Action<int> OnAttemptUsed;
        public event Action OnAttemptsExhausted;

        public void SetAttempts(int attempts)
        {
            RemainingAttempts = attempts;
        }

        public void UseAttempt()
        {
            if (RemainingAttempts <= 0) return;

            RemainingAttempts--;
            OnAttemptUsed?.Invoke(RemainingAttempts);

            if (RemainingAttempts <= 0)
                OnAttemptsExhausted?.Invoke();
        }
    }
}
