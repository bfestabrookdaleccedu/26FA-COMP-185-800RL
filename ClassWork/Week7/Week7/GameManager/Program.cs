namespace GameManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Game Manager
            GameManager myGame = new GameManager();
            ScoreDisplay display1 = new ScoreDisplay(myGame);

            //Fun extra subscription
            myGame.ScoreChanged += (sender, e) =>
            {
                Console.WriteLine($"LAMBDA LOG: Score is now {e.NewScore} " +
                    $"(changed by {e.ChangeAmount}");
            };

            //Subscriber
            Console.WriteLine("Adding 18 points...");
            myGame.AddScore(18);

            Console.WriteLine("Adding 19 points...");
            myGame.AddScore(19);

            //Unsubscribing
            Console.WriteLine("Display1 unsubscribing..");
            display1.Unsubscribe(myGame);

            Console.WriteLine("Adding 3 points...");
            myGame.AddScore(3);
        }
    }
}
