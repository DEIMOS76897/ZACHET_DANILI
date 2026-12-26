namespace ZACHETD;

class Pravila
{
    public static bool EstCifru(Parol p)
    {
        for (int i = 0; i < p.znach.Length; i++)
        {
            if (char.IsDigit(p.znach[i]))
                return true;
        }

        return false;
    }

    public static bool DataVerna(Bron b)
    {
        return b.data.Date >= DateTime.Today;
    }

    public static Func<Parol, bool> MinDlin(int minDlin)
    {
        return p => p.znach.Length >= minDlin;
    }
}