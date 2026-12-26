namespace ZACHETD;
class Sortirovka
{
    public static void Obmen(int[] masiv, int i, int j, ref int obmen)
    {
        if (i != j)
        {
            int temp = masiv[i];
            masiv[i] = masiv[j];
            masiv[j] = temp;

            obmen++;
        }
    }

    public static int Razdelit(
        int[] masiv,
        int lev,
        int prav,
        bool vozrast,
        ref int srav,
        ref int obmen)
    {
        int opora = masiv[prav];
        int i = lev - 1;

        for (int j = lev; j < prav; j++)
        {
            srav++;

            bool usl;

            if (vozrast)
                usl = masiv[j] <= opora;
            else
                usl = masiv[j] >= opora;

            if (usl)
            {
                i++;
                Obmen(masiv, i, j, ref obmen);
            }
        }

        Obmen(masiv, i + 1, prav, ref obmen);

        return i + 1;
    }

    public static void Shuf(
        int[] masiv,
        int lev,
        int prav,
        bool vozrast,
        ref int srav,
        ref int obmen)
    {
        if (lev < prav)
        {
            int p = Razdelit(
                masiv, lev, prav, vozrast,
                ref srav, ref obmen
            );

            Shuf(masiv, lev, p - 1, vozrast, ref srav, ref obmen);
            Shuf(masiv, p + 1, prav, vozrast, ref srav, ref obmen);
        }
    }

    public static int[] Kopiya(int[] masiv)
    {
        int[] b = new int[masiv.Length];

        for (int i = 0; i < masiv.Length; i++)
        {
            b[i] = masiv[i];
        }

        return b;
    }

    public static void Pechat(int[] masiv)
    {
        for (int i = 0; i < masiv.Length; i++)
        {
            Console.Write(masiv[i] + " ");
        }

        Console.WriteLine();
    }
}