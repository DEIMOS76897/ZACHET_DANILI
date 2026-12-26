using System;
using ZACHETD;

Proverka<Parol> a = new Proverka<Parol>();
int minDlin = 8;

a.DobavPravilo("Минимальная длина", Pravila.MinDlin(minDlin));
a.DobavPravilo("Наличие цифры", Pravila.EstCifru);
a.DobavPravilo("Наличие заглавной буквы",
    delegate (Parol p)
    {
        for (int i = 0; i < p.znach.Length; i++)
        {
            if (char.IsUpper(p.znach[i]))
                return true;
        }

        return false;
    });

a.DobavPravilo("Пароль не пустой",
    p => !string.IsNullOrEmpty(p.znach));
Parol b = new Parol("Abc12345");
Console.WriteLine("Проверка пароля:");
List<string> oshibki = a.Oshibki(b);

if (oshibki.Count == 0)
    Console.WriteLine("Все проверки пройдены");
else
{
    foreach (string s in oshibki)
        Console.WriteLine(s);
}
a.UdalitPravilo("Пароль не пустой");
Proverka<Bron> c = new Proverka<Bron>();
c.DobavPravilo("Дата не в прошлом", Pravila.DataVerna);
c.DobavPravilo("Положительное количество гостей",
    delegate (Bron br) { return br.gosti > 0; });
c.DobavPravilo("Имя не пустое",
    br => !string.IsNullOrWhiteSpace(br.imya));
Bron d = new Bron(
    DateTime.Today.AddDays(5),
    3,
    "Ivan"
);
Console.WriteLine("\nПроверка бронирования:");

List<string> oshibki2 = c.Oshibki(d);

if (oshibki2.Count == 0)
    Console.WriteLine("Все проверки пройдены");
else
{
    foreach (string s in oshibki2)
        Console.WriteLine(s);
}