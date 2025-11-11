using System; //We can use classes from the System namespace

class main
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome back to C# programming! Let's roll through the basics!");
        Console.WriteLine("Please select what you need a refresher in:");
        Console.WriteLine("1. Basic Syntax, Variable Declaration, and User Input");
        Console.WriteLine("2. Assignment Operators");

        int userChoice = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();

        if (userChoice == 1) //Basic Syntax, Variable Declaration, and User Input
        {
            Console.WriteLine("Welcome to Basic Syntax, Variable Declaration, and User Input!");

            String myFirstString = "This is my first string. By Default it is set to this sentence.";
            Console.WriteLine(myFirstString);

            int myFirstInt = 5;
            Console.WriteLine(myFirstInt);

            double myFirstDouble = 5.99d;
            Console.WriteLine(myFirstDouble);

            char myFirstChar = 'D';
            Console.WriteLine(myFirstChar);

            bool myFirstBool = true;
            Console.WriteLine(myFirstBool);

            //These are preset variables with predetermined values. Writing them in the Console will print their current sent values. However, you are able to override the value and set the variables to all new values.
            //There are constant versions of ints (code key being const). These cannot be altered by later code changes. A change of the const variable will result in an error.

            Console.WriteLine();
            Console.WriteLine("Those are just variables showing different data types. There are a few important points to remember regarding variable types:");
            Console.WriteLine("1. It is import to use appropriate data types in order to save memory and avoid any headaches in the future");
            Console.WriteLine("2. For single letters, use char");
            Console.WriteLine("3. For extremely long values, use ''long'' variable type");
            Console.WriteLine("4. For fractional values, use float. For longer decimal values, use double");
            Console.WriteLine();

        }

        if (userChoice == 2) //Assignment Operators 
        {
            Console.WriteLine("There are a multitude of comparators and assignment operators that are related to numbered valuese.");
            Console.WriteLine("Here are a few working examples of comparators to flip through...");
            Console.WriteLine();

            int oneEqual = 10;
            Console.WriteLine(oneEqual);
            oneEqual += 5;
            Console.WriteLine(oneEqual);
            oneEqual -= 10;
            Console.WriteLine(oneEqual);

            Console.WriteLine();
            Console.WriteLine("+ adds a set value to the current defined int, while the - subtracts");
            Console.WriteLine("Another value comparator used is / for divide, and % for remainder.");
            Console.WriteLine();

            int divideOne = 17;
            int divideTwo = 5;

            Console.WriteLine(divideOne / divideTwo);
            Console.WriteLine("This shows two divided numbers. It does not return the decimal just the highest return it can. In this case, 5 goes into 17 at most 3 times.");
            Console.WriteLine();
            Console.WriteLine(divideOne % divideTwo);
            Console.WriteLine("This shows the remainder");
            Console.WriteLine();


        }


    }
}
