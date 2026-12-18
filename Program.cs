string[] namen = { "Schleim", "Goblin", "Ork", "Drache" };
int[] gegnerHP = { 30, 45, 80, 150 };
int[] gegnerAngriff = { 6, 9, 13, 20 };
int maxLeben = 100, angriff = 12;
Random zufall = new Random();

while (true)
{
    Console.WriteLine($"\nDeine Stats: {maxLeben} Leben, {angriff} Angriff");
    for (int i = 0; i < namen.Length; i++)
        Console.WriteLine($"{i + 1}) {namen[i]} ({gegnerHP[i]} Leben, {gegnerAngriff[i]} Angriff)");
    Console.Write("Gegner wählen (0 = Ende): ");

    if (!int.TryParse(Console.ReadLine(), out int wahl) || wahl < 0 || wahl > namen.Length)
    {
        Console.WriteLine("Ungültig.");
        continue;
    }
    if (wahl == 0) break;

    int g = wahl - 1;
    int leben = maxLeben, hp = gegnerHP[g];

    while (leben > 0 && hp > 0)
    {
        Console.WriteLine($"\nDu: {leben} | {namen[g]}: {hp}");
        Console.Write("1) Angreifen  2) Heilen: ");
        var aktion = Console.ReadLine();

        if (aktion == "1") hp -= angriff + zufall.Next(-2, 4);
        else if (aktion == "2") leben = Math.Min(maxLeben, leben + 20);
        else continue;

        if (hp > 0) leben -= gegnerAngriff[g] + zufall.Next(-2, 4);
    }

    if (leben > 0)
    {
        Console.WriteLine("Gewonnen! +10 Leben, +3 Angriff");
        maxLeben += 10;
        angriff += 3;
    }
    else Console.WriteLine("Verloren!");
}
