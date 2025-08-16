namespace Assignment1_Advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var range = new Range<int>(10,20);

            Console.WriteLine(range.IsRange(15));
            Console.WriteLine(range.Length());
            
        }
    }
}
