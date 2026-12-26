using System;

using ZACHETD;
int[] masiv = { 125, 135, 128, 140, 155, 150, 160, 170, 165, 180, 190, 185, 200, 210, 205, 215, 230, 225, 240, 250, 245, 260, 270, 265, 280, 290, 285, 300, 310, 305 };

Analiz a = new Analiz(masiv);

Console.WriteLine("День с максимальной посещаемостью: " + a.MaxDen());
Console.WriteLine("Количество посетителей: " + masiv[a.MaxDen() - 1]);
Console.WriteLine("Средняя посещаемость: " + a.Srednee());
Console.WriteLine("Дней выше среднего: " + a.DneiVisheSrednego());
Console.WriteLine("Самая длинная возрастающая последовательность: " + a.Vozrastanie());
Console.WriteLine("Разница между максимумом и минимумом: " + a.Raznica());
