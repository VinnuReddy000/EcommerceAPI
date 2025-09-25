namespace WebApplication1
{
    public class ControllStatements
    {
        public void Main(string[] args)
        {
            int number;
            Console.WriteLine("Enter a Number: ");
            number = Convert.ToInt32(Console.ReadLine());
            int x = 2;
            while (x <= number)
            {
                Console.WriteLine(x);
                x = x + 2;
//                Console.WriteLine($"{number} is greater than 10 ");
//               Console.WriteLine("End of if block");
            }
            Console.WriteLine("End of Main Method");
            Console.ReadKey();
        }
        public void SecondMethod(string[] args)
        {
            int a = 15, b = 25, c = 10;
            int LargestNumber = 0;
            Console.WriteLine($"a={a}, b={b}, c={c}");
            LargestNumber = (a > b) ? ((a > c) ? (a) : (c)) : ((b > c) ? (b) : (c));
            Console.WriteLine($"The Largest Number is: {LargestNumber}");
            Console.ReadKey();
        }
        public void LoopsMenthod(string[] args)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.ReadKey();
        }
    }
}
