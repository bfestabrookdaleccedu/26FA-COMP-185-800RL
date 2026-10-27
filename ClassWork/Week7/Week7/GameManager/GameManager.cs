using System;
using System.Collections.Generic;
using System.Text;

namespace GameManager
{
    internal class GameManager
    {
        private int _score;

        //TODO: Need a delegate to an event handler for score changed
        public event EventHandler<ScoreChangedEvent> ScoreChanged;

        public int Score
        {
            get { return _score; }
            set
            { 
                if(_score != value)
                {
                    int changedAmount = value - _score;
                    _score = value;

                    //TODO: Need logic for when score changes
                    OnScoreChanged(new ScoreChangedEvent(_score, changedAmount));
                }
            }
        }

        public GameManager()
        {
            _score = 0;
        }

        public void AddScore(int points)
        {
            if (points <= 0)
                return; //we could throw an error if we wanted

            Score += points;  //This will trigger the score setter
        }

        protected virtual void OnScoreChanged(ScoreChangedEvent e)
        {
            //Make a temporary backup to avoid race conditions
            EventHandler<ScoreChangedEvent> handler = ScoreChanged;

            handler?.Invoke(this, e); 
        }
    }
}
