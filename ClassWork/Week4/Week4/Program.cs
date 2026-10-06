using System.Transactions;

namespace Week4
{
    public struct MyColor
    {
        public int R, G, B;

        public MyColor(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string Display()
        {
            return $"({R}, {G}, {B})";
        }
     }

    public class SimpleClass
    {
        public string SimplerString;
        public string SimpleString
        {
            get 
            { 
                return SimpleString; 
            }
            set 
            { 
                SimpleString = value; 
            }
        }

        public SimpleClass()
        {

        }

        ~SimpleClass()
        {
            Console.WriteLine("SimpleClass is being finalized.");
        }

        public String MySimpleMethod(string NotReturnedString)
        {
            return SimpleString;
        }

    }

    public interface IAnimal
    {
        void MakeASound();
    }

    public abstract class Animal : IAnimal
    {
        public string Name { get; set; }
        public Animal(string name = "Unknown") 
        {
            this.Name = name;
        }

        public abstract void MakeASound();
    }

    public class Horse : Animal
    {
        public int Age { get; set; }
        public Horse(string name="Unknown", int age=0)
        {
            Name = name;
            Age = age;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Horse Name: {Name}, Age: {Age}");
        }

        public override void MakeASound()
        {
            Console.WriteLine("Neigh!");
        }

        public void Trot()
        {
            Console.WriteLine("The horse is trotting.");
        }
    }

    public class Turtle: Animal
    {
        public Turtle(string name = "Unknown") : base(name)
        {
            
        }
        public override void MakeASound()
        {
            Console.WriteLine("Hiss!");
        }
    }

    public record struct Student (int StudentID, string Name, string Course, double Grade);

    internal class Program
    {
        static void Main(string[] args)
        {

            /*SimpleClass simpleClass = new SimpleClass();
            simpleClass.SimpleString = "Hello, World!";

            Console.WriteLine(simpleClass.MySimpleMethod("This string is not returned."));

            MyColor color = new MyColor(255, 0, 0);

            Console.WriteLine("My Color: " + color.Display());*/

            Horse MrEd = new Horse("Mr. Ed", 10);
            Horse MrBob = new Horse("Mr. Bob");
            Horse MrWho = new Horse();
            Horse MrWhat = new Horse(age: 5, name: "Mr. What");
            Horse MrWhy = new Horse(age: 7);

            MrEd.DisplayInfo();
            MrBob.DisplayInfo();
            MrWho.DisplayInfo();
            MrWhat.DisplayInfo();
            MrWhy.DisplayInfo();

            MrEd.MakeASound();

            MakeSound(MrBob);

            Student student1 = new Student(1, "Alice", "Math", 90.5);
            Console.WriteLine(student1);

            string test = "Hello, World!";
        }

        public static void MakeSound(Animal animal)
        {
            animal.MakeASound();

            if (animal.GetType() == typeof(Horse))
            {
                Horse horse = (Horse)animal;
                horse.Trot();
            }
        }
    }
}
