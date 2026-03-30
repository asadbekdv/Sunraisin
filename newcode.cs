using System;

class Sana
{
    int kun;
    int oy;
    int yil;

    public Sana(int k, int o, int y)
    {
        kun = k;
        oy = o;
        yil = y;
    }

    // 1-metod: yilni 1 ga oshirish
    public void YilniOshirish()
    {
        yil += 1;
    }

    // 2-metod: sanani 2 kunga kamaytirish
    public void IkkiKunKamaytirish()
    {
        DateTime sana = new DateTime(yil, oy, kun);
        sana = sana.AddDays(-2);

        kun = sana.Day;
        oy = sana.Month;
        yil = sana.Year;
    }

    public void Info()
    {
        Console.WriteLine($"Sana: {kun}.{oy}.{yil}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Kun kiriting: ");
        int k = int.Parse(Console.ReadLine());

        Console.Write("Oy kiriting: ");
        int o = int.Parse(Console.ReadLine());

        Console.Write("Yil kiriting: ");
        int y = int.Parse(Console.ReadLine());

        Sana s = new Sana(k, o, y);

        Console.WriteLine("\nBoshlang‘ich sana:");
        s.Info();

        // 1-metod
        s.YilniOshirish();
        Console.WriteLine("\nYil 1 ga oshirildi:");
        s.Info();

        // 2-metod
        s.IkkiKunKamaytirish();
        Console.WriteLine("\n2 kun kamaytirildi:");
        s.Info();
    }
}