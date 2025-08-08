namespace reversing_the_num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            string num = Console.ReadLine();
            Console.WriteLine("Reversed number: " + string.Concat(num.Reverse()));
        }
    }
}
