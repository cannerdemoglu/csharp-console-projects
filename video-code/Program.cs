// Simple ATM Automation in C#

string username = "user";
string password = "1234";
decimal balance = 1000;

Console.Write("======");
Console.Write("ATM MENU");
Console.Write("======");

Console.WriteLine();

Console.Write("Username : ");
string inputUser = Console.ReadLine() ?? "";

Console.WriteLine();

Console.Write("Password : ");
string inputPass = Console.ReadLine() ?? "";

if (inputUser == username && inputPass == password)
{
    while(true){

        Console.Clear();

        Console.WriteLine("Check Balance [c]");
        Console.WriteLine("Deposit Money [d]");
        Console.WriteLine("Withdraw Money [w]");
        Console.WriteLine("Exit [q]");

        Console.Write("Choose One : ");
        string secim = Console.ReadLine() ?? "";
        Console.WriteLine();

        switch(secim){

            case "c":
                Console.Write("======");
                Console.Write("Check Balance");
                Console.Write("=====");

                Console.WriteLine();
                Console.WriteLine("Balance : " + balance);
            break;

            case "d":
                Console.Write("======");
                Console.Write("Deposit Money");
                Console.Write("=====");

                Console.WriteLine();
                Console.Write("Deposit : ");
                decimal depositMoney = Convert.ToDecimal(Console.ReadLine());

                balance = balance + depositMoney;

                Console.WriteLine(depositMoney + " Deposit !");
                Console.WriteLine("New Balance : " + balance);
            break;

            case "w":
                Console.Write("======");
                Console.Write("Withdraw Money");
                Console.Write("=====");

                Console.WriteLine();
                Console.Write("Withdraw : ");
                decimal withdrawMoney = Convert.ToDecimal(Console.ReadLine());

                balance = balance - withdrawMoney;

                Console.WriteLine(withdrawMoney + " Withdraw !");
                Console.WriteLine("New Balance : " + balance);
            break;

            case "q":
                Console.WriteLine("Good bye...");
            return;
        } 

        Console.WriteLine("Press any key to return...");
        Console.ReadKey(); 
    }
}
else 
{
    Console.WriteLine("Wrong username or password !");
}