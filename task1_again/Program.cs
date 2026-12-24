namespace task1_again
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ======= Welcome to Islam's Carpet Cleaning Services ======\n");

            Console.WriteLine(" Our services price will be  25$ of small carpet and 35$ of large carpet \n");


            Console.WriteLine(" Please enter the number of small carpet you want to clean \n");

            string small = Console.ReadLine();
            float smal = float.Parse(small);

            Console.WriteLine(" Please enter the number of large carpet you want to clean \n");

            string large = Console.ReadLine();
            float larg = float.Parse(large);

            int validday = 30;

            Console.WriteLine($"\n Coast =  {(smal * 25) + (larg * 35)} \n ");

            Console.WriteLine(" Their will be 6% tax rate \n");

            Console.WriteLine("=========================================================\n");
            Console.WriteLine($"Total estimate = {(((smal * 25) + (larg * 35)) * (6)) / (100) + ((smal * 25) + (larg * 35))} \n ");
            Console.WriteLine($"\n This estimate is valid for {validday}\n");
        }
    }
}
