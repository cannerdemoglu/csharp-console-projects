// A Number Prime Square Cube Check

Console.Write("--------");
Console.Write("A Number Prime Square Cube Check");
Console.Write("--------");
Console.WriteLine();

Console.Write("A Number : ");
double num = Convert.ToDouble(Console.ReadLine());
double result;

Console.WriteLine();
Console.WriteLine("Square [s]");
Console.WriteLine("Cube [c]");
Console.WriteLine("Prime [p]");
Console.WriteLine();

Console.Write("Choose Process : ");
string choose = Console.ReadLine() ?? "";

switch (choose)
{
    case "s":
        Console.Write("--------");
        Console.Write(num + ". Square");
        Console.Write("--------");
        Console.WriteLine();
        result = num * num;
        Console.WriteLine(num + "² = " + result);
    break;

    case "c":
        Console.Write("--------");
        Console.Write(num + ". Cube");
        Console.Write("--------");
        Console.WriteLine();
        result = num * num * num;
        Console.WriteLine(num + "³ = " + result);
    break;

    case "p":
        Console.Write("--------");
        Console.Write(num + ". Prime ?");
        Console.Write("--------");
        Console.WriteLine();

        int i;
        for (i = 2; i < num; i++)
        {
            if (num % i == 0)
            {
                break;
            }
        }

        if (i == num)
        {
            Console.WriteLine(num + " Prime !");
        }
        else
        {
            Console.WriteLine(num + " Not Prime !");
        }

    break;

    default:
    Console.Write("Press a key from: ");
    Console.WriteLine();
    Console.WriteLine("Square [s]");
    Console.WriteLine("Cube [c]");
    Console.WriteLine("Prime [p]");
    Console.WriteLine();
    break;

}