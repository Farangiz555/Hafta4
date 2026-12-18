using System;

class Program
{
    static void Main()
    {
        Console.Write("To'plagan ballingizni kiriting (0-100): ");
        int ball = int.Parse(Console.ReadLine());

        if (ball >= 86 && ball <= 100)
        {
            Console.WriteLine("Sizning bahoingiz: 5");
        }
        else if (ball >= 71 && ball <= 85)
        {
            Console.WriteLine("Sizning bahoingiz: 4");
        }
        else if (ball >= 56 && ball <= 70)
        {
            Console.WriteLine("Sizning bahoingiz: 3");
        }
        else if (ball >= 0 && ball <= 55)
        {
            Console.WriteLine("Sizning bahoingiz: 2");
        }
        else
        {
            Console.WriteLine("Noto'g'ri ball kiritildi! 0 dan 100 gacha son kiriting.");
        }
    }
}
