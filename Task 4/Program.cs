
int studentsCount = int.Parse(Console.ReadLine());

double grade2to299 = 0;
double grade3to3399 = 0;
double grade4to499 = 0;
double grade5toMax = 0;

double studentGrade = 0;

for (int i = 1; i <= studentsCount; i++)
{
    double grade = double.Parse(Console.ReadLine());
    if (grade >= 2 && grade <= 2.99)
    {
        grade2to299++;
        studentGrade += grade;
    }
    if (grade >= 3 && grade < 4)
    {
        grade3to3399++;
        studentGrade += grade;
    }
    if (grade >= 4 && grade < 5)
    {
        grade4to499++;
        studentGrade += grade;
    }
    if (grade >= 5)
    {
        grade5toMax++;
        studentGrade += grade;
    }
}
double percent2to299 = grade2to299 / studentsCount * 100;
double percent3to399 = grade3to3399 / studentsCount * 100;
double percent4to499 = grade4to499 / studentsCount * 100;
double percent5toMax = grade5toMax / studentsCount * 100;

double averageTotal = studentGrade / studentsCount;

Console.WriteLine($"Top students: {percent5toMax:f2}%");
Console.WriteLine($"Between 4.00 and 4.99: {percent4to499:f2}%");
Console.WriteLine($"Between 3.00 and 3.99: {percent3to399:f2}%");
Console.WriteLine($"Fail: {percent2to299:f2}%");
Console.WriteLine($"Average: {averageTotal:f2}");