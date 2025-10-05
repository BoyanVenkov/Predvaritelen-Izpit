
int num1High = int.Parse(Console.ReadLine());
int num2High = int.Parse(Console.ReadLine());
int num3High = int.Parse(Console.ReadLine());

for (int i = 2; i <= num1High; i += 2)
{
    for (int j = 2; j <= num2High; j++)
    {
        if (j == 2 || j == 3 || j == 5 || j == 7)
        {
            int num2 = j;
            for (int k = 2; k <= num3High; k += 2)
            {
                Console.WriteLine($"{i} {j} {k}");
            }
        }
    }






}