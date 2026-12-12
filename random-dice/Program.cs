// Random Dice

int playerRandomNum;
int enemyRandomNum;

int playerPoint = 0;
int enemyPoint = 0;

Random random = new Random();

for (int i = 1; i <= 10; i++)
{
    Console.Write("----------------");
    Console.Write(" Round " + i + " ");
    Console.Write("----------------");
    Console.WriteLine();
    Console.WriteLine("Press any key to roll the dice.");
    
    Console.ReadKey();

    Console.WriteLine("...");
    System.Threading.Thread.Sleep(2000);
    playerRandomNum = random.Next(1, 7);
    Console.WriteLine("Your rolled a " + playerRandomNum);

    Console.WriteLine("...");
    System.Threading.Thread.Sleep(2000);

    enemyRandomNum = random.Next(1, 7);
    Console.WriteLine("Enemy rolled a " + enemyRandomNum);

    if (playerRandomNum > enemyRandomNum) {
        playerPoint++;
        Console.WriteLine("Player win this round !");
    }
    else if (enemyRandomNum > playerRandomNum){
        enemyPoint++;
        Console.WriteLine("Enemy win this round !");
    }
    else
    {
        Console.WriteLine("Draw !");
    }
}

    Console.WriteLine("Player : " + playerPoint + " | " + "Enemy : " + enemyPoint);

    if (playerPoint > enemyPoint) {
        Console.WriteLine("Player Win !");
    }
    else if (playerPoint < enemyPoint) {
        Console.WriteLine("Enemy Win !");
    }
    else
    {
        Console.WriteLine("Draw !");
    }

