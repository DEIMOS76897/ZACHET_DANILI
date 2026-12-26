namespace ZACHETD;
class Analiz
{
    public int[] visitori;

    public Analiz(int[] v)
    {
        visitori = v;
    }

    public int MaxDen()
    {
        int max = visitori[0];
        int den = 0;

        for (int i = 1; i < visitori.Length; i++)
        {
            if (visitori[i] > max)
            {
                max = visitori[i];
                den = i;
            }
        }

        return den + 1;
    }

    public double Srednee()
    {
        int summa = 0;

        for (int i = 0; i < visitori.Length; i++)
        {
            summa += visitori[i];
        }

        return (double)summa / visitori.Length;
    }

    public int DneiVisheSrednego()
    {
        double sred = Srednee();
        int kol = 0;

        for (int i = 0; i < visitori.Length; i++)
        {
            if (visitori[i] > sred)
                kol++;
        }

        return kol;
    }

    public int Vozrastanie()
    {
        int tek = 1;
        int max = 1;

        for (int i = 1; i < visitori.Length; i++)
        {
            if (visitori[i] > visitori[i - 1])
            {
                tek++;

                if (tek > max)
                    max = tek;
            }
            else
            {
                tek = 1;
            }
        }

        return max;
    }

    public int Raznica()
    {
        int max = visitori[0];
        int min = visitori[0];

        for (int i = 1; i < visitori.Length; i++)
        {
            if (visitori[i] > max)
                max = visitori[i];

            if (visitori[i] < min)
                min = visitori[i];
        }

        return max - min;
    }
}