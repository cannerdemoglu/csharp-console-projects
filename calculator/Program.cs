// CSharp Console Calculator

Console.WriteLine("----------------------------");
Console.WriteLine("Console Calculator");
Console.WriteLine("----------------------------");

string[] process = {"+", "-", "*", "/"};

Console.Write("Choose one number : ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Choose two number : ");
double num2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Choose Process : ");
foreach (string i in process)
{
    Console.Write(i + " ");
}

double result;
Console.Write("Your Choose : ");
string choose = Console.ReadLine();

switch(choose){
        
        case "+":
        result = num1 + num2;
        Console.WriteLine("Result : " + result);
        break;

        case "-":
        result = num1 - num2;
        Console.WriteLine("Result : " + result);
        break;

        case "*":
        result = num1 * num2;
        Console.WriteLine("Result : " + result);
        break;

        case "/":
        result = num1 / num2;
        Console.WriteLine("Result : " + result);
        break;

        default:
        Console.WriteLine("Doğru İşlemi Seçiniz !");
        break;

    } 