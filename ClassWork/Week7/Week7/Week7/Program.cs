namespace Week7
{
    internal class Program
    {
        public delegate void MyDelegate(int value);

        static void Main(string[] args)
        {
            int value = 42;

            //anonymous method
            MyDelegate z = delegate (int value) { Console.WriteLine(value); };

            Action<int> myMethodPtr = PrintValue;
            myMethodPtr += PrintDoubleValue;

            myMethodPtr(value);

            Func<int, int> myFunc = ReturnDoubleValue;
            myFunc += ReturnTripleValue;

            int whatValue = myFunc(value);

            Console.WriteLine($"Doubled Value: {whatValue}");

            Func<int, int> squareFunc = squareX => squareX * squareX;
            int squareValue = squareFunc(value);
            Console.WriteLine($"Square Value: {squareValue}");
        }

        public static void PrintValue(int value)
        {
            Console.WriteLine($"Value: {value}");
        }

        public static void PrintDoubleValue(int  value)
        {
            Console.WriteLine($"Double Value: {value * 2}");
        }

        public static int ReturnDoubleValue(int value)
        {
            return value * 2;
        }

        public static int ReturnTripleValue(int value)
        {
            return value * 3;
        }
    }
}
