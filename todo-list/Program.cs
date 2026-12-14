// TODO LIST C#

Console.Write("=====");
Console.Write("TODO LIST");
Console.Write("=====");

Console.WriteLine();

string newTask;
int i = 0;

List<string> list = new List<string>();

Console.Write("Choose : ");
string secim;

while (true)
{

    Console.Clear();
    Console.WriteLine("New Task [n]");
    Console.WriteLine("List Tasks [l]");
    Console.WriteLine("Delete Task [d]");
    Console.WriteLine("Exit [q]");
    Console.WriteLine();
    
    Console.Write("Choose : ");
    secim = Console.ReadLine() ?? "";

    switch (secim)
    {
        case "n":
            Console.Write("=====");
            Console.Write("NEW TASK");
            Console.Write("=====");

            Console.WriteLine();
            Console.Write("New Task : ");
            newTask = Console.ReadLine() ?? "";

            if (string.IsNullOrEmpty(newTask))
            {
                Console.WriteLine("Dont Null or Empty Task.");
            }
            else
            {
                list.Add(newTask);
                Console.WriteLine("Görev Eklendi !");
                Console.WriteLine("-> " + newTask);
            }
        break;

        case "l":
            Console.Write("=====");
            Console.Write("LIST TASKS");
            Console.Write("=====");

            Console.WriteLine();
            foreach (string s in list)
            {
                Console.WriteLine(++i + "- " + s);
            }
        break;

        case "d":
            Console.Write("=====");
            Console.Write("DELETE TASK");
            Console.Write("=====");

            Console.WriteLine();
            int deleteListIndex = 0;

            foreach (string s in list)
            {
                Console.WriteLine(++deleteListIndex + "- " + s);
            }
            Console.WriteLine();
            try
            {
            Console.Write("Select Task Delete : ");
            int selectDelete = Convert.ToInt32(Console.ReadLine());
            list.RemoveAt(selectDelete - 1);
            Console.WriteLine("Task Deleted !");
            }
            catch
            {
                Console.WriteLine("Wrong input try again !");
            }
;

        break;

        case "q":
            Console.WriteLine("Good bye...");
        return;

        default:
            Console.WriteLine("Choose a Menu");
        break;
    }

    Console.WriteLine();
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
    
}