// Get user to enter integer
Console.WriteLine("Please enter an integer:");
int integer;

bool isValid = int.TryParse(Console.ReadLine(), out integer);

if (!isValid)
{
    Console.WriteLine("Invalid input. Please enter a valid integer.");
}
else
{
    if (integer == 0)
    {
        Console.WriteLine("The value is zero.");
    }
    else if (integer < 0)
    {
        Console.WriteLine("The integer is negative.");
    }
    else
    {
        Console.WriteLine("The integer is positive.");
    }
}
