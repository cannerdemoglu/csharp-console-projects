// Random Number Game

Console.Write("--------------");
Console.Write("Random Number Game");
Console.Write("--------------");

Console.WriteLine();

Random random = new Random();

Console.WriteLine("If you press 0, you will exit.");

Console.WriteLine("Start for press any key");
Console.ReadKey(true);

Console.WriteLine("Number Being Guessed...");
int randomNumber = random.Next(1, 100);
System.Threading.Thread.Sleep(2000);

int number;

do
{
    Console.Write("Guess Number : ");
    number = Convert.ToInt32(Console.ReadLine());

    if (number == 0)
    {
        break;
    }

    if (number > randomNumber)
    {
        Console.WriteLine("Too Big !");
    }
    else if (number < randomNumber)
    {
        Console.WriteLine("Too Small !");
    }
    else
    {
        Console.WriteLine("True Number !");
        break;
    }
} while (number != 0);
