double fatsPercent = double.Parse(Console.ReadLine());
double proteinsPercent = double.Parse(Console.ReadLine());
double carbsPercent = double.Parse(Console.ReadLine());
double totalCalories = double.Parse(Console.ReadLine());
double waterContentPercent = double.Parse(Console.ReadLine());

double totalFats = (totalCalories * (fatsPercent / 100)) / 9;
double totalProteins = (totalCalories * (proteinsPercent / 100)) / 4;
double totalCarbs = (totalCalories * (carbsPercent / 100)) / 4;

double foodWeight = totalFats + totalProteins + totalCarbs;
double oneGramCalories = totalCalories / foodWeight;

double caloriesLeft = oneGramCalories * ((100 - waterContentPercent) * 100);
Console.WriteLine($"{caloriesLeft / 10000:f4}");
