class Program
{
    static void Main(string[] args)
    {
        //Declare vars to hold 3 inputs
        int number1, number2, number3;

        //Prompt user for 3 numbers
        Console.WriteLine("Enter the first number:");
        number1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter the second number:");
        number2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter the third number:");
        number3 = Convert.ToInt32(Console.ReadLine());

        //Determine largest number
        if (number1 >= number2 && number1 >= number3)
        {
            Console.WriteLine("The largest number is: " + number1);
        }
        else if (number2 >= number1 && number2 >= number3)
        {
            Console.WriteLine("The largest number is: " + number2);
        }
        else if (number3 >= number1 && number3 >= number2)
        {
            Console.WriteLine("The largest number is: " + number3);
        }
        else
        {
            Console.WriteLine("All numbers are equal.");
        }
    }
}