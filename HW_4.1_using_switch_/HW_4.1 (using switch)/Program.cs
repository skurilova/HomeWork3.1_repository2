using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int minNumber = 1;
const int maxNumber = 7;

Console.Write($"Введіть число від {minNumber} до {maxNumber}: ");
int userNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine();

string day;

switch (userNumber)
{
    case 1:
        day = "Понеділок";
        break;
    case 2:
        day = "Вівторок";
        break;
    case 3:
        day = "Середа";
        break;
    case 4:
        day = "Четвер";
        break;
    case 5:
        day = "П'ятниця";
        break;
    case 6:
        day = "Субота";
        break;
    case 7:
        day = "Неділя";
        break;
    default:
        day = "Невірне число";
        break;
}

Console.WriteLine($"{day}");