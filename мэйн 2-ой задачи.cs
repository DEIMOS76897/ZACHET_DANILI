using System;

using ZACHETD;
int[] masiv = { 245, 210, 198, 230, 185, 220, 205, 190, 250, 215, 180, 235, 200, 195, 225 };
int[] a = Sortirovka.Kopiya(masiv);
int[] b = Sortirovka.Kopiya(masiv);
int srav1 = 0;
int obmen1 = 0;
int srav2 = 0;
int obmen2 = 0;
Sortirovka.Shuf(a, 0, a.Length - 1, true, ref srav1, ref obmen1);
Sortirovka.Shuf(b, 0, b.Length - 1, false, ref srav2, ref obmen2);

Console.WriteLine("По возрастанию:");
Sortirovka.Pechat(a);
Console.WriteLine("По убыванию:");
Sortirovka.Pechat(b);
Console.WriteLine("Сравнения по возрастанию: " + srav1);
Console.WriteLine("Обмены по возрастанию: " + obmen1);
Console.WriteLine("Сравнения по убыванию: " + srav2);
Console.WriteLine("Обмены по убыванию: " + obmen2);
Console.WriteLine("Пять лучших результатов:");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine(a[i] + " секунд");
}