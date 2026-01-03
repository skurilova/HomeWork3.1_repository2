using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int minNumber = 1;
const int maxNumber = 7;

Console.Write($"Напишіть число від {minNumber} до {maxNumber}: ");
int userNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine();

if (userNumber == 1)
{
    Console.WriteLine("Понеділок");
}
else if (userNumber == 2)
{
    Console.WriteLine("Вівторок");
}
else if (userNumber == 3)
{
    Console.WriteLine("Середа");
}
else if (userNumber == 4)
{
    Console.WriteLine("Четвер");
}
else if (userNumber == 5)
{
    Console.WriteLine("П'ятниця");
}
else if (userNumber == 6)
{
    Console.WriteLine("Субота");
}
else if (userNumber == 7)
{
    Console.WriteLine("Неділя");
}
else
{
    Console.WriteLine("Невірне число");
}