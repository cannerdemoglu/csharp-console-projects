// Money Change Calculating
Console.Write("Money : ");
int money = Convert.ToInt32(Console.ReadLine());
string choose = "a"; 
    
    while (choose != "q")
    {
        int s1 = money / 50;
        money = money - (s1 * 50);
        Console.WriteLine(s1 + "x50");

        int s2 = money / 20;
        money = money - (s2 * 20);
        Console.WriteLine(s2 + "x20");

        int s3 = money / 10;
        money = money - (s3 * 10);
        Console.WriteLine(s3 + "x10");

        int s4 = money / 5;
        money = money - (s4 * 5);
        Console.WriteLine(s4 + "x5");

        int s5 = money / 1;
        money = money - (s5 * 1);
        Console.WriteLine(s5 + "x1");

        Console.WriteLine();
        Console.WriteLine("--- CHOOSE MENU ---");

        Console.WriteLine("New [s]");
        Console.WriteLine("Quit [q]");
        
        Console.WriteLine();

        Console.Write("Choose : ");
        choose = Console.ReadLine() ?? "";

        if (choose == "s")
        {
            Console.Write("Money : ");
            money = Convert.ToInt32(Console.ReadLine());
        }

        if (choose != "s" && choose != "q")
        {
            Console.WriteLine("Please press a [s] for [q]");
        }
    }