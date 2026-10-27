using System;
using System.Collections.Generic;
using System.Text;

namespace GameManager
{
    internal class ScoreDisplay
    {
        public ScoreDisplay(GameManager gameManager)
        {
            gameManager.ScoreChanged += HandleScoreChanged;
        }

        //TODO: Event handlers
        private void HandleScoreChanged(object sender, ScoreChangedEvent e)
        {
            Console.WriteLine("--- SCORE DISPLAY ---");
            Console.WriteLine($"Score changed by: {e.ChangeAmount}");
            Console.WriteLine($"New Score: {e.NewScore}");
            Console.WriteLine($"Event sent by: {sender.GetType().Name}");
            Console.WriteLine("----------------------------");
        }

        //TODO: Unsubscribe from event
        public void Unsubscribe(GameManager gameManger)
        {
            gameManger.ScoreChanged -= HandleScoreChanged;
            Console.WriteLine("ScoreDisplay has unsubscribed from ScoreCHanged event.");
        }
    }
}
