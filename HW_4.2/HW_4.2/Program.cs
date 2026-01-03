using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int a;
string? operation;
int b;
var result = 0;

Console.Write("Введіть перше число: ");
a = Convert.ToInt32(Console.ReadLine());

Console.WriteLine();

Console.Write("Введіть дію: ");
operation = Console.ReadLine();

Console.WriteLine();

Console.Write("Введіть друге число: ");
b = Convert.ToInt32(Console.ReadLine());

Console.WriteLine();

switch (operation)
{
     case "+":
         result = a + b;
         Console.WriteLine($"Результат: {result}");
        break;
     case "-":
         result = a - b;
         Console.WriteLine($"Результат: {result}");
        break;
     case "*":
         result = a * b;
         Console.WriteLine($"Результат: {result}");
        break;
     case "/":
         result = a / b;
         Console.WriteLine($"Результат: {result}");
        break;
     default:
         Console.WriteLine("Невірна дія");
         break;
}