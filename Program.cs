namespace RankingGraczy;

internal class Program
{
    private static void Main()
    {
        Gracz[] ranking =
        [
            new Gracz("Ola", 145),
            new Gracz("Kuba", 210),
            new Gracz("Ania", 185),
            new Gracz("Bartek", 165),
            new Gracz("Zosia", 240),
            new Gracz("Maja", 190)
        ];

        int liczbaPorownan = 0;
        int liczbaZamian = 0;

        Console.WriteLine("Poczatkowy ranking:");
        WypiszRanking(ranking);

        SortujRankingBombelkowo(ranking, ref liczbaPorownan, ref liczbaZamian);

        Console.WriteLine();
        Console.WriteLine("Koncowy ranking:");
        WypiszRanking(ranking);

        Console.WriteLine();
        WypiszTop3(ranking);

        Console.WriteLine();
        Console.WriteLine($"Liczba porownan: {liczbaPorownan}");
        Console.WriteLine($"Liczba zamian: {liczbaZamian}");
    }

    private static void SortujRankingBombelkowo(
        Gracz[] ranking,
        ref int liczbaPorownan,
        ref int liczbaZamian)
    {
        for (int przebieg = 0; przebieg < ranking.Length - 1; przebieg++)
        {
            Gracz[] rankingPrzedPrzebiegiem = (Gracz[])ranking.Clone();
            bool czyBylaZamiana = false;

            for (int i = 0; i < ranking.Length - 1 - przebieg; i++)
            {
                liczbaPorownan++;

                if (ranking[i].Punkty < ranking[i + 1].Punkty)
                {
                    (ranking[i], ranking[i + 1]) = (ranking[i + 1], ranking[i]);
                    liczbaZamian++;
                    czyBylaZamiana = true;
                }
            }

            WypiszZmianyPoPrzebiegu(przebieg + 1, rankingPrzedPrzebiegiem, ranking);

            if (!czyBylaZamiana)
            {
                break;
            }
        }
    }

    private static void WypiszZmianyPoPrzebiegu(
        int numerPrzebiegu,
        Gracz[] rankingPrzedPrzebiegiem,
        Gracz[] rankingPoPrzebiegu)
    {
        Console.WriteLine();
        Console.WriteLine($"Zmiany po przebiegu {numerPrzebiegu}:");

        bool saZmiany = false;

        for (int i = 0; i < rankingPoPrzebiegu.Length; i++)
        {
            Gracz gracz = rankingPoPrzebiegu[i];
            int poprzedniaPozycja = Array.IndexOf(rankingPrzedPrzebiegiem, gracz) + 1;
            int aktualnaPozycja = i + 1;

            if (poprzedniaPozycja != aktualnaPozycja)
            {
                Console.WriteLine($"{gracz.Imie}: {poprzedniaPozycja} -> {aktualnaPozycja}");
                saZmiany = true;
            }
        }

        if (!saZmiany)
        {
            Console.WriteLine("Brak zmian w rankingu.");
        }

        Console.WriteLine("Ranking po tym przebiegu:");
        WypiszRanking(rankingPoPrzebiegu);
    }

    private static void WypiszRanking(Gracz[] ranking)
    {
        for (int i = 0; i < ranking.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {ranking[i].Imie} - {ranking[i].Punkty} pkt");
        }
    }

    private static void WypiszTop3(Gracz[] ranking)
    {
        Console.WriteLine("Top 3 po sortowaniu:");

        int limit = Math.Min(3, ranking.Length);

        for (int i = 0; i < limit; i++)
        {
            Console.WriteLine($"{i + 1}. {ranking[i].Imie} - {ranking[i].Punkty} pkt");
        }
    }
}
