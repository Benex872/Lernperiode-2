Console.WriteLine("================================");
Console.WriteLine("==========PLAYER-STATS==========");
Console.WriteLine("================================");
Console.WriteLine("Von welchem Spieler möchtest du die Stats sehen?");
Console.WriteLine("Zur auswahl stehen folgende Spieler: John Doe, Jane Smith, Max Mustermann");
string selectedPlayer = Console.ReadLine();
do
{
    
        if (selectedPlayer == "John Doe")
    {
        Console.WriteLine("Player Name: John Doe");
        Console.WriteLine("Health: 100");
        Console.WriteLine("Mana: 50");
        Console.WriteLine("Level: 10");
        Console.WriteLine("Experience: 1000");
    }
    else if (selectedPlayer == "Jane Smith")
    {
        Console.WriteLine("Player Name: Jane Smith");
        Console.WriteLine("Health: 80");
        Console.WriteLine("Mana: 70");
        Console.WriteLine("Level: 12");
        Console.WriteLine("Experience: 1200");
    }
    else if (selectedPlayer == "Max Mustermann")
    {
        Console.WriteLine("Player Name: Max Mustermann");
        Console.WriteLine("Health: 90");
        Console.WriteLine("Mana: 60");
        Console.WriteLine("Level: 11");
        Console.WriteLine("Experience: 1100");
    }
}while (selectedPlayer != "John Doe" && selectedPlayer != "Jane Smith" && selectedPlayer != "Max Mustermann");


Console.WriteLine("Wollen sie einem Spieler einen Buff geben? (ja/nein)");
string Antwort = Console.ReadLine();
if (Antwort == "ja")
{
    Console.WriteLine("Welchem Spieler möchten Sie einen Buff geben?");
    string selectedPlayerToBuff = Console.ReadLine();

    if (selectedPlayerToBuff == "John Doe")
    {
        Console.WriteLine("John Doe erhält einen Buff!");
    }
    else if (selectedPlayerToBuff == "Jane Smith")
    {
        Console.WriteLine("Jane Smith erhält einen Buff!");
    }
    else if (selectedPlayerToBuff == "Max Mustermann")
    {
        Console.WriteLine("Max Mustermann erhält einen Buff!");
    }
    else
    {
        Console.WriteLine("Ungültiger Spielername. Bitte wähle einen der angegebenen Spieler.");
    }
}
else if (Antwort == "nein")
{
    Console.WriteLine("Kein Buff wird gegeben.");
}
else
{
    Console.WriteLine("Ungültige Eingabe. Bitte antworte mit 'ja' oder 'nein'.");
}
 Console.WriteLine(" Wollen sie einen Komplett neuen Spieler erstellen? (ja/nein)");

String Antwort2 = Console.ReadLine();
if (Antwort2 == "ja")
{
    Console.WriteLine("Wie Soll der neue Spieler heißen?");
    string newPlayerName = Console.ReadLine();
    Console.WriteLine("Wie viel HP soll der Spieler haben?");
    int newPlayerHealth = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Wie viel Mana soll der Soieler haben?");
    int newPlayerMana = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(" Der Neue Spieler Startet beim Level 1 ");
    Console.WriteLine(" Sein Start XP beträgt 0 ");
    Console.WriteLine("Der neue Spieler wurde erfolgreich erstellt!");


}

Console.WriteLine(" Wollen sie nun mit dem neuen Spieler spielen? (ja/nein)");

string Option = Console.ReadLine();
do
{
    
    if (Option == "ja")
    {
        string newPlayerName = Console.ReadLine();

        Console.WriteLine("Ihnen Stehen folgende Spieler zur Verfügung:");
        Console.WriteLine("John Doe, Jane Smith, Max Mustermann, " + newPlayerName );
        string Spielerwahl = Console.ReadLine();
        if (Spielerwahl == "John Doe")
        {
            Console.WriteLine("Sie spielen nun mit John Doe");
        }
        else if (Spielerwahl == "Jane Smith")
        {
            Console.WriteLine("Sie spielen nun mit Jane Smith");
        }
        else if (Spielerwahl == "Max Mustermann")
        {
            Console.WriteLine("Sie spielen nun mit Max Mustermann");
        }
        else if (Spielerwahl == "newPlayerName")
        {
            Console.WriteLine("Sie spielen nun mit " + "newPlayerName");
        }
    }
} while ("Spielerwahl" != "John Doe" && "Spielerwahl" != "Jane Smith" && "Spielerwahl" != "Max Mustermann" && "Spielerwahl" != "newPlayerName");


    Console.WriteLine(" Sie starten nun mit dem Spieler " + "Spielerwahl");
    Console.WriteLine(" Sie haben nun die Möglichkeit den Spieler zu leveln, Buffs zu geben oder die Stats zu sehen");
    String Spieleroption = Console.ReadLine();
    if (Spieleroption == "leveln")
    {
        Console.WriteLine("Sie haben den Spieler erfolgreich gelevelt!");
    }
    else if (Spieleroption == "Buffs geben")
    {
        Console.WriteLine("Sie haben dem Spieler erfolgreich einen Buff gegeben!");
    }
    else if (Spieleroption == "Stats sehen")
    {
        Console.WriteLine("Hier sind die Stats des Spielers:");
        Console.WriteLine("Name: " + "Spielerwahl");
        Console.WriteLine("Health: " + "newPlayerHealth");
        Console.WriteLine("Mana: " + "newPlayerMana");
        Console.WriteLine("Level: 1");
        Console.WriteLine("Experience: 0");
    }
    else
    {
        Console.WriteLine("Ungültige Eingabe. Bitte wähle eine der angegebenen Optionen.");
    }

    Console.WriteLine("Sie beginnen nun mit dem Spiel");
    Console.WriteLine("Sie begegnen nun einem goblin!!!");
    Console.WriteLine("Wollen sie den goblin bekämpfen oder fliehen? (bekämpfen/fliehen)"); 
    string fightOption = Console.ReadLine();
    if (fightOption == "bekämpfen")
    {
        Console.WriteLine("Wollen sie die Stats des goblins sehen? (ja/nein)");
        string statsOption = Console.ReadLine();
        if (statsOption == "ja")
        {
            Console.WriteLine("Hier sind die Stats des goblins:");
            Console.WriteLine("Health: 50");
            Console.WriteLine("Mana: 15");
            Console.WriteLine("Level: 1");
            Console.WriteLine("Experience: 10");
            Console.WriteLine("Welchen Angriff wollen sie benutzen? (Schwert, Magie, Bogen)");
            string attackOption = Console.ReadLine();
            if (attackOption == "Schwert")
            {
                Console.WriteLine("Sie haben den goblin mit dem Schwert einen kritischen Treffer gegeben!");
                Console.WriteLine("Der Goblin hat nun 10 Health übrig!");
                Console.WriteLine("Der Goblin greift nun sie an mit einem Magischen Feuerball!!");
                Console.WriteLine("Der Goblin hat ihnen ein kritischen Treffer gegeben und sie haben nun nur noch 20 Health übrig!");
                Console.WriteLine("Sie können nun keine Longrange-Angriffe mehr ausführen!!");
                Console.WriteLine("Ihnen steht nur noch ein Angriff mit dem Schwert zur Verfügung!");
                Console.WriteLine("Wollen sie ihn angreifen oder fliehen? (angreifen/fliehen)");
                string fightOption2 = Console.ReadLine();
                if (fightOption2 == "angreifen")
                {
                    Console.WriteLine("Sie haben den goblin mit dem Schwert einen kritischen Treffer gegeben!");
                    Console.WriteLine("Der Goblin hat nun 0 Health übrig!");
                    Console.WriteLine("Sie haben den goblin besiegt und erhalten 10 Erfahrungspunkte!");
                }
                else if (fightOption2 == "fliehen")
                {
                    Console.WriteLine("Sie fliehen vor dem goblin!");
                    Console.WriteLine("Sie sind entkommen und haben keine Erfahrungspunkte erhalten.");
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte wähle eine der angegebenen Optionen.");
                }
            }
            else if (attackOption == "Magie")
            {
                Console.WriteLine("Sie haben den goblin mit Magie einen kritischen Treffer gegeben!!");
                Console.WriteLine("Der Goblin hat nun 10 Health übrig!");
                Console.WriteLine("Der Goblin hat ihnen ein kritischen Treffer gegeben und sie haben nun nur noch 20 Health übrig!");
                Console.WriteLine("Sie können nun keine Longrange-Angriffe mehr ausführen!!");
                Console.WriteLine("Ihnen steht nur noch ein Angriff mit dem Schwert zur Verfügung!");
                Console.WriteLine("Wollen sie ihn angreifen oder fliehen? (angreifen/fliehen)");
                string fightOption2 = Console.ReadLine();
                if (fightOption2 == "angreifen")
                {
                    Console.WriteLine("Sie haben den goblin mit dem Schwert einen kritischen Treffer gegeben!");
                    Console.WriteLine("Der Goblin hat nun 0 Health übrig!");
                    Console.WriteLine("Sie haben den goblin besiegt und erhalten 10 Erfahrungspunkte!");
                }
                else if (fightOption2 == "fliehen")
                {
                    Console.WriteLine("Sie fliehen vor dem goblin!");
                    Console.WriteLine("Sie sind entkommen und haben keine Erfahrungspunkte erhalten.");
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte wähle eine der angegebenen Optionen.");
                }

            }
            else if (attackOption == "Bogen")
            {
                Console.WriteLine("Sie haben den goblin mit dem Bogen einen kritischen Treffer gegeben!");
                Console.WriteLine("Der Goblin hat nun 10 Health übrig!");
                Console.WriteLine("Der Goblin hat ihnen ein kritischen Treffer gegeben und sie haben nun nur noch 20 Health übrig!");
                Console.WriteLine("Sie können nun keine Longrange-Angriffe mehr ausführen!!");
                Console.WriteLine("Ihnen steht nur noch ein Angriff mit dem Schwert zur Verfügung!");
                Console.WriteLine("Wollen sie ihn angreifen oder fliehen? (angreifen/fliehen)");
                string fightOption2 = Console.ReadLine();
                if (fightOption2 == "angreifen")
                {
                    Console.WriteLine("Sie haben den goblin mit dem Schwert einen kritischen Treffer gegeben!");
                    Console.WriteLine("Der Goblin hat nun 0 Health übrig!");
                    Console.WriteLine("Sie haben den goblin besiegt und erhalten 10 Erfahrungspunkte!");
                }
                else if (fightOption2 == "fliehen")
                {
                    Console.WriteLine("Sie fliehen vor dem goblin!");
                    Console.WriteLine("Sie sind entkommen und haben keine Erfahrungspunkte erhalten.");
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte wähle eine der angegebenen Optionen.");
                }
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe. Bitte wähle eine der angegebenen Optionen.");
            }
        }
        else
        {
            Console.WriteLine("Sie fliehen vor dem goblin!");
            Console.WriteLine("Sie sind entkommen und haben keine Erfahrungspunkte erhalten.");
        }


    }
    