double pocketMoney = double.Parse(Console.ReadLine());
double profitPerDay = double.Parse(Console.ReadLine());
double expencesForAllPeriod = double.Parse(Console.ReadLine());
double giftCost = double.Parse(Console.ReadLine());

double pocketMoney5Days = pocketMoney * 5;
double profit5Days = profitPerDay * 5;
double totalSaved = pocketMoney5Days + profit5Days;
double moneyLeft = totalSaved - expencesForAllPeriod;

if (moneyLeft - giftCost >= 0)
{
    Console.WriteLine($"Profit: {moneyLeft:f2} BGN, the gift has been purchased.");
}
else
{
    Console.WriteLine($"Insufficient money: {giftCost - moneyLeft:f2} BGN."
);
}