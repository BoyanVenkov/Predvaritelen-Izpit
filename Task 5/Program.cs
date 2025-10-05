int targetProfit = int.Parse(Console.ReadLine());
int profit = 0;

while (targetProfit > profit)
{
    string service = Console.ReadLine();
    if (service == "closed")
    {
        Console.WriteLine($"Target not reached! You need {targetProfit - profit}lv. more.");
        Console.WriteLine($"Earned money: {profit}lv.");
        break;
    }

    if (service == "haircut")
    {
        string type = Console.ReadLine();
        if (type == "mens")
        {
            profit += 15;
        }
        if (type == "ladies")
        {
            profit += 20;
        }
        if (type == "kids")
        {
            profit += 10;
        }
    }
    if (service == "color")
    {
        string type = Console.ReadLine();
        if (type == "touch up")
        {
            profit += 20;
        }
        if (type == "full color")
        {
            profit += 30;
        }
    }
    if (profit >= targetProfit)
    {
        Console.WriteLine($"You have reached your target for the day!");
        Console.WriteLine($"Earned money: {profit}lv.");
        break;
    }
}