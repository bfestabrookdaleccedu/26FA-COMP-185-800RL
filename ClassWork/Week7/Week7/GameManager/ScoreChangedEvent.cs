namespace GameManager
{
    internal class ScoreChangedEvent : EventArgs
    {
        public int NewScore { get; }
        public int ChangeAmount { get; }

        public ScoreChangedEvent(int newScore, int changeAmount)
        {
            NewScore = newScore;
            ChangeAmount = changeAmount;
        }
    }
}
