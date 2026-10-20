namespace Week6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lab myLab = new Lab();

            try
            {
                myLab.runLab();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }


            double convertDouble = 1, result = 0;


            Console.Write("Enter a number to be the denominator (Numerator is 1): ");
            string? input = Console.ReadLine();

            /*try
            {
                convertDouble = Convert.ToDouble(input);
            }
            catch (System.FormatException e)
            {
                Console.WriteLine($"{input} is an invalid option, defaulting to 1.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception: {e.GetType()} | {e.Message}");
            }*/

            if (double.TryParse(input, out convertDouble))
            {
                /*if (convertDouble != 0) */
                try
                {
                    result = 1 / convertDouble;
                    throw new InvalidLabCode("Attempted to throw spaghetti.");
                }
                catch (InvalidLabCode e)
                {
                    Console.WriteLine($"Exception: {e.GetType()} | {e.Message}");
                    result = 0;
                }
                finally
                {
                    Console.WriteLine("Finally has run.");
                }

                Console.WriteLine($"Your value is {result}");
            }
            else
            {
                Console.WriteLine($"{input} is an invalid option.");
            }
        }

        
    }

    public class Lab
    {
     
     /// <summary>
     /// 
     /// </summary>
     /// <exception cref="InvalidLabCode"></exception>
        public void runLab()
        {
            throw new InvalidLabCode("Bad Lab");
        }
    }

    public class InvalidLabCode : Exception
    {
        public InvalidLabCode(string message) : base(message)
        {

        }
    }
}
