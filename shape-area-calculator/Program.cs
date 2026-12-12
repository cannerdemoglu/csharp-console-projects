// Shape Area Calculator

Console.Write("------------");
Console.Write("Shape Area Calculator");
Console.Write("------------");
Console.WriteLine();

float pi = 3;
float num1;
float num2;
float result;
string shape;

Console.WriteLine("Square [s]");
Console.WriteLine("Rectangle [r]");
Console.WriteLine("Triangle [t]");
Console.WriteLine("Circle [c]");

Console.Write("Choose Shape : ");
shape = Console.ReadLine() ?? "";
Console.WriteLine();

switch (shape)
{
    case "s":
        Console.Write("Width : ");
        num1 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine();

        Console.Write("Height : ");
        num2 = Convert.ToSingle(Console.ReadLine());

        if (num1 != num2)
        {
            Console.WriteLine("This is not square");
            break;
        }

        Console.WriteLine("W: " + num1 + " * " + " H: " + num2);
        result = num1 * num2;
        Console.WriteLine("Square Area : " + result);
    break;

    case "r":
        Console.Write("Width : ");
        num1 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine();

        Console.Write("Height : ");
        num2 = Convert.ToSingle(Console.ReadLine());

        if (num1 == num2)
        {
            Console.WriteLine("This is not Rectangle");
            break;
        }

        Console.WriteLine("W: " + num1 + " * " + " H:" + num2);
        result = num1 * num2;
        Console.WriteLine("Rectangle Area : " + result);
    break;

    case "t":

        Console.Write("Base : ");
        num1 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine();

        Console.Write("Height : ");
        num2 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("W: " + num1 + " * " + " H:" + num2 + " / " + 2);
        result = num1 * num2 / 2;
        Console.WriteLine("Triangle Area : " + result);
    break;

    case "c":

        Console.Write("Radius : ");
        num1 = Convert.ToSingle(Console.ReadLine());
        num1 = num1 * num1;

        Console.WriteLine();

        Console.WriteLine("R²: " + num1 + " * " + " Pi: " + pi);
        result = num1 * pi;
        Console.WriteLine("Circle Area : " + result);
    break;

    default:
        Console.WriteLine("Invaild choice");
    break;
}