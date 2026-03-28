using System.Runtime.ConstrainedExecution;

class Player
{
    public int energie;
    public bool are_cheie_usa;
    public bool are_cod_usa;
    public bool cheie_de_sub_pat;
    public bool cod_sertar;
    public bool loc_perete;
    public bool cheie_bec;
    public bool scapat;
    public bool obiect_in_buzunar;

    public Player()
    {
        energie = 35;
        are_cheie_usa = false;
        are_cod_usa = false;
        cheie_de_sub_pat = false;
        cod_sertar = false;
        loc_perete = false;
        cheie_bec = false;
        scapat = false;
        obiect_in_buzunar = false;
    }
    public void CautareSertar()
    {
        if (cheie_de_sub_pat == true)
        {
            Console.WriteLine("You found a note: Remember 2007, 2012, 2023\n");//71223
            energie -= 5;
            cod_sertar = true;
            obiect_in_buzunar = true;
        }
        else
        {
            Console.WriteLine("The drawer is locked\n");
            energie -= 5;
        }
    }
    public void CautarePat()
    {
        cheie_de_sub_pat = true;
        obiect_in_buzunar = true;
        energie -= 5;
        Console.WriteLine("You found a key under the bed\n");
    }
    public void CautareOglinda()
    {
        loc_perete = true;
        obiect_in_buzunar = true;
        energie -= 3;
        Console.WriteLine("The mirror showed you a spot in the wall\n");
    }
    public void CautareCovor()
    {
        energie -= 5;
        Console.WriteLine("It seems there's nothing under the carpet\n");
    }
    public void BatePerete()
    {
        if (loc_perete == true)
        {
            energie -= 5;
            Console.WriteLine("You found a door. It asks for a 5-digit code: ");
            bool final = false;
            while (scapat == false && final == false)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                int x = Convert.ToInt32(Console.ReadLine());
                Console.ForegroundColor = ConsoleColor.Cyan;
                switch (x)
                {
                    case 71223:
                        scapat = true;
                        break;
                    default:
                        Console.WriteLine("The code is wrong. Do you want to try again? yes/no");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        string alegere = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        if (alegere == "da")
                        {
                            Console.WriteLine("Enter the code: ");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        else
                        {
                            final = true;
                            Console.Clear();
                        }
                        break;
                }
            }
        }
        else
        {
            energie -= 5;
            Console.WriteLine("It looks like a normal wall\n");
        }
    }
    public void CautareBec()
    {
        energie -= 4;
        Console.WriteLine("It looks like a normal lamp\n");
    }
}

class Game
{
    static void Main(string[] args)
    {
        Player player = new Player();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("You wake up on a cold floor. Your head is buzzing, and an oppressive silence surrounds you.\nA single dim lamp lights a small room with no windows.\nThe door is missing. You have limited energy. If you waste it... you’ll stay here.\n");
        while (player.energie > 2 && player.scapat == false)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Knowledge:");
            if (player.obiect_in_buzunar == false)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("You have nothing\n");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                if (player.cheie_de_sub_pat == true)
                    Console.WriteLine("You have a key");
                if (player.cod_sertar == true)
                    Console.WriteLine("You have a code");
                if (player.loc_perete == true)
                    Console.WriteLine("You know a spot in the wall");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("1. Search the drawer (5 energy)\n2. Search under the bed (5 energy)\n3. Look in the mirror (3 energy)\n4. Search under the carpet (5 energy)\n5. Knock on the wall (5 energy)\n6. Check the lamp (4 energy)\n");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"You have {player.energie} energy left. Choose an action: ");
            Console.ForegroundColor = ConsoleColor.White;
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            switch (x)
            {
                case 1:
                    if (player.energie < 5)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.CautareSertar();
                    break;
                case 2:
                    if (player.energie < 5)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.CautarePat();
                    break;
                case 3:
                    if (player.energie < 3)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.CautareOglinda();
                    break;
                case 4:
                    if (player.energie < 5)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.CautareCovor();
                    break;
                case 5:
                    if (player.energie < 5)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.BatePerete();
                    break;
                case 6:
                    if (player.energie < 4)
                        Console.WriteLine("You don’t have enough energy for this action");
                    else
                        player.CautareBec();
                    break;
                default:
                    Console.WriteLine("Invalid option, try again:");
                    break;
            }
        }
        if (player.scapat == true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nThe code worked! You escaped the room!");
        }
        else
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nYou fainted...");
        }

        Console.ForegroundColor = ConsoleColor.White;
    }
}