using System;
using ZACHETD;

Redaktor a = new Redaktor();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - РЕДАКТИРОВАТЬ ДОКУМЕНТ");
    Console.WriteLine("2 - УАЛИТЬ ПОЛСДНЕЕ СЛОВО");
    Console.WriteLine("3 - ОЧИСТИТТ ДОКУМЕНТ");
    Console.WriteLine("4 - ОТМЕНИТЬ ДЕЙЙЙЙЙСВТЕ");
    Console.WriteLine("5 - ПОВТОРИТЬ ДЕЙТСВИЕ");
    Console.WriteLine("6 - ПОКАЗАТЬ ДОКУМЕНТ");
    Console.WriteLine("0 - ВЫХОД");
    Console.Write("ВЫБЕРИТЕ ДЕЙСТВИЕ: ");
    int b;

    if (!int.TryParse(Console.ReadLine(), out b))
    {
        Console.WriteLine("Неверный ввод");
        continue;
    }

    if (b == 0)
        break;
    else if (b == 1)
    {
        Console.Write("Введите текст: ");
        string text = Console.ReadLine() ?? "";
        a.DobavText(text);
    }
    else if (b == 2)
        a.UdalitSlovo();
    else if (b == 3)
        a.Ochistit();
    else if (b == 4)
        a.Otmena();
    else if (b == 5)
        a.Povtor();
    else if (b == 6)
        a.Pokazat();
    else
        Console.WriteLine("Такого действия нет"); }