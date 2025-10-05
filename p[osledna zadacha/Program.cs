int firstLimit = int.Parse(Console.ReadLine());
int secondLimit = int.Parse(Console.ReadLine());
int thirdLimit = int.Parse(Console.ReadLine());

int[] primeNumbers = { 2, 3, 5, 7 };

for (int first = 2; first <= firstLimit; first += 2)
{
    for (int second = 2; second <= secondLimit; second++)
    {
        if (Array.Exists(primeNumbers, element => element == second))
        {
            for (int third = 2; third <= thirdLimit; third += 2)
            {
                Console.WriteLine($"{first}{second}{third}");
            }
        }
    }
}