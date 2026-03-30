namespace RockPaperScissors
{
    /// <summary>
    /// A spin on the classic game of rock-paper-scissors.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            char selection;

            do
            {
                Game.PrintLargeWelcomeMessage();
                selection = Game.ShowMenu();

                switch (selection)
                {
                    case '1':
                        Game.OnePlayerMode();
                        break;
                    case '2':
                        Game.TwoPlayerMode();
                        break;
                    case '3':
                        Game.RulesMode();
                        break;
                    case '4':
                        Game.ExitOption();
                        break;
                }
            } while (selection != '4');
        }
    }

    /// <summary>
    /// This class contains static utility methods.
    /// </summary>
    static class Prompt
    {
        /// <summary>
        /// A method that given a message prompt will, print the message, allow the user to enter a value, and without pressing enter, return the char value to the user.
        /// </summary>
        /// <param name="messagePrompt">A string that will be printed to the console and prompts the user to enter a value.</param>
        /// <returns></returns>
        public static char ForChar(string messagePrompt)
        {
            Console.Write(messagePrompt);
            return Console.ReadKey().KeyChar;
        }

        /// <summary>
        /// A method that given a message prompt will, print the message, allow the user to enter a value, and without pressing enter, return the char value to the user.
        /// The value entered by the user shall not be shown on the screen.
        /// </summary>
        /// <param name="messagePrompt">A string that will be printed to the console and prompts the user to enter a value.</param>
        /// <returns></returns>
        public static char ForCharHidden(string messagePrompt)
        {
            Console.Write(messagePrompt);
            return Console.ReadKey(intercept: true).KeyChar;
        }

        /// <summary>
        /// Prints the prompt, allows the user to enter a string, returns the string value entered by the user.
        /// </summary>
        /// <param name="messagePrompt">A string that will be printed to the console and prompts the user to enter a value.</param>
        /// <returns></returns>
        public static string ForString(string messagePrompt)
        {
            Console.Write(messagePrompt);
            return Console.ReadLine();
        }

        /// <summary>
        /// Prints a message to “press any key to continue” and waits for the user to press enter.
        /// </summary>
        public static void ForAnyKey()
        {
            Console.Write("Press any key to continue.");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// This class contains game logic and user interface methods.
    /// </summary>
    static class Game
    {
        /// <summary>
        /// Given two player choices [‘1’,’2’,’3’], the method will return a byte value, 1 for player one, 2 for player two, or a 0 for a tie.
        /// Fiery Belch ['1'] beats Enchanted Napkins ['2']
        /// Enchanted Napkins ['2'] beats Chunky Water ['3']
        /// Chunky Water ['3'] beats Fiery Belch ['1']
        /// </summary>
        /// <param name="playerOneChoice">Represents player one's selected number.</param>
        /// <param name="playerTwoChoice">Represents player two's selected number.</param>
        /// <returns></returns>
        static byte CalculateWinner(char playerOneChoice, char playerTwoChoice)
        {
            // Return a tie if both players pick the same option.
            if (playerOneChoice == playerTwoChoice)
            {
                return 0;
            }
            // Continue if not a tie.
            else if (playerOneChoice == '1')
            {
                // If player one picked 1 and player two picked 2 then player one wins the round.
                if (playerTwoChoice == '2')
                {
                    return 1;
                }
                // If player one picked 1 and player two did not pick 1 or 2 then it must been 3. Player two wins the round.
                else
                {
                    return 2;
                }
            }
            else if (playerOneChoice == '2')
            {
                // If player one picked 2 and player two picked 1 then player two wins the round.
                if (playerTwoChoice == '1')
                {
                    return 2;
                }
                // If player one picked 2 and player two did not pick 2 or 1 then it must be 3. Player one wins the round.
                else
                {
                    return 1;
                }
            }
            // If player one's choice was neither 1 nor 2 then it must be 3.
            else
            {
                // If player one picked 3 and player two picked 1, then player one wins the round.
                if (playerTwoChoice == '1')
                {
                    return 1;
                }
                // If player one picked 3 and player two did not pick 3 or 1 then it must be 2. Player two wins the round.
                else
                {
                    return 2;
                }
            }
        }

        /// <summary>
        /// Given two player names, and their choices. This method will print the results of a match.
        /// It will use CalculateWinner() to make the decision on how to print the results.
        /// </summary>
        /// <param name="playerOneName">Represents player one's inputted name.</param>
        /// <param name="playerOneChoice">Represents player one's selected number.</param>
        /// <param name="playerTwoName">Represents player two's inputted name.</param>
        /// <param name="playerTwoChoice">Represents player two's selected number.</param>
        static void PrintResults(string playerOneName, char playerOneChoice, string playerTwoName, char playerTwoChoice)
        {
            string playerOneChoiceName = Game.ConvertChoiceToName(playerOneChoice);
            string playerTwoChoiceName = Game.ConvertChoiceToName(playerTwoChoice);

            Console.WriteLine($"{playerOneName} casted {playerOneChoiceName}!");
            Console.WriteLine($"{playerTwoName} casted {playerTwoChoiceName}!");
            Console.WriteLine();

            byte result = Game.CalculateWinner(playerOneChoice, playerTwoChoice);

            // True if a tie
            if (result == 0)
            {
                Console.WriteLine($"{playerOneChoiceName} and {playerTwoChoiceName} cancelled each other out!\n");
                Console.WriteLine($"It's a tie!\n");
            }
            // True if player one wins
            else if (result == 1)
            {
                Console.WriteLine($"{playerOneChoiceName} beats {playerTwoChoiceName}!\n");
                Console.WriteLine($"{playerOneName} wins!\n");
            }
            // If not a tie or player one's win then player two wins
            else
            {
                Console.WriteLine($"{playerTwoChoiceName} beats {playerOneChoiceName}!\n");
                Console.WriteLine($"{playerTwoName} wins!\n");
            }
        }

        /// <summary>
        /// Given a character choice[‘1’,’2’,’3’], the method will return the corresponding character choice.
        /// ['1' = Fiery Belch, '2' = Enchanted Napkins, '3' = Chunky Water]
        /// </summary>
        /// <param name="playerChoice"></param>
        static string ConvertChoiceToName(char playerChoice)
        {
            if (playerChoice == '1')
            {
                return "Fiery Belch";
            }
            else if (playerChoice == '2')
            {
                return "Enchanted Napkins";
            }
            else
            {
                return "Chunky Water";
            }
        }

        /// <summary>
        /// A method that prints the main game banner, with the name of your game.
        /// </summary>
        public static void PrintLargeWelcomeMessage()
        {
            // ASCII art generated using https://www.asciiart.eu/text-to-ascii-art
            Console.WriteLine(@"+===============================================================+");
            Console.WriteLine(@"|                                                               |");
            Console.WriteLine(@"|  ___                                          _ _     _       |");
            Console.WriteLine(@"| |_ _|_ __ _ __ ___  ___ _ __   ___  _ __  ___(_) |__ | | ___  |");
            Console.WriteLine(@"|  | || '__| '__/ _ \/ __| '_ \ / _ \| '_ \/ __| | '_ \| |/ _ \ |");
            Console.WriteLine(@"|  | || |  | | |  __/\__ \ |_) | (_) | | | \__ \ | |_) | |  __/ |");
            Console.WriteLine(@"| |___|_|  |_|  \___||___/ .__/ \___/|_| |_|___/_|_.__/|_|\___| |");
            Console.WriteLine(@"|                        |_|                                    |");
            Console.WriteLine(@"|             \ \      / (_)______ _ _ __ __| |___              |");
            Console.WriteLine(@"|              \ \ /\ / /| |_  / _` | '__/ _` / __|             |");
            Console.WriteLine(@"|               \ V  V / | |/ / (_| | | | (_| \__ \             |");
            Console.WriteLine(@"|                \_/\_/  |_/___\__,_|_|  \__,_|___/             |");
            Console.WriteLine(@"|                                                               |");
            Console.WriteLine(@"+===============================================================+");
            Console.WriteLine();
            Console.WriteLine("A group of wizards who have had too many fizzy lifting potions");
            Console.WriteLine("meet up in the parking lot of a McGonagall's during the witching hour");
            Console.WriteLine("and one of them just insulted the other's pointy hat.");
            Console.WriteLine();
        }

        /// <summary>
        /// A method that prints the name of your game, all on one line. This will be used at the top of more than one game screen.
        /// </summary>
        static void PrintSmallHeader()
        {
            Console.WriteLine($"+===================+ Irresponsible Wizards +===================+\n");
        }

        /// <summary>
        /// This method will show the menu options, prompt the user for a char key (visible).
        /// Once it receives input, it should clear the console, and return the char value entered by the user.
        /// The char value will correlate to the menu choice.
        /// </summary>
        /// <returns></returns>
        public static char ShowMenu()
        {
            Console.WriteLine("   1. 1P Game");
            Console.WriteLine("   2. 2P Game");
            Console.WriteLine("   3. Rules");
            Console.WriteLine("   4. Exit");
            Console.WriteLine();
            Console.Write("Choose [1-4]: ");
            return Console.ReadKey().KeyChar;
        }

        /// <summary>
        /// A method that prints the rules of your game, indicating which hands win or lose.
        /// </summary>
        static void PrintRules()
        {
            Console.WriteLine();
            Console.WriteLine("In Irresponsible Wizards, your goal is to defeat the other wizard.");
            Console.WriteLine("You can only recall three spells in your fit of rage and upset stomach:");
            Console.WriteLine();
            Console.WriteLine("   Fiery Belch which can burn up Enchanted Napkins");
            Console.WriteLine("   Enchanted Napkins which can clean up Chunky Water");
            Console.WriteLine("   Chunky Water which can extinguish a Fiery Belch");
            Console.WriteLine();
            Console.WriteLine("May the best wizard win!");
            Console.WriteLine();
        }

        /// <summary>
        /// Generates a random name for an opponent and chooses a spell randomly. Enables one player mode.
        /// </summary>
        public static void OnePlayerMode()
        {
            char playAgain;
            char[] randomChoice = { '1', '2', '3' };
            string[] playerNames =
            {
                "Fluffernut Sparklepuff",
                "Balthazar Bumbleboots",
                "Ziggy Wobblewand",
                "Muffinwick Glitterdust",
                "Drizzle McWhiskerpants",
                "Fizzleton Fizzlebang",
                "Snizzlewick Tinkleblip",
                "Sir Hoots-a-Lot",
                "Wobbleton Bumbershoot",
                "Bingo McFluffypants"
            };

            Console.Clear();
            Game.PrintSmallHeader();
            Console.WriteLine();
            string playerOneName = Prompt.ForString("   Enter P1 Name: ");
            string playerTwoName = Utility.GetRandomString(playerNames);

            do
            {
                Console.Clear();
                Game.PrintSmallHeader();
                Console.WriteLine($"   Wizard {playerOneName} -vs- Wizard {playerTwoName}");
                Console.WriteLine();
                Game.PrintRules();
                Console.WriteLine("Cast a spell: [1] Fiery Belch [2] Enchanted Napkins [3] Chunky Water");

                char playerOneChoice, playerTwoChoice;

                do
                {
                    Console.WriteLine();
                    playerOneChoice = Prompt.ForCharHidden($"   {playerOneName} -> ");
                }
                while (playerOneChoice != '1' && playerOneChoice != '2' && playerOneChoice != '3');

                playerTwoChoice = Utility.GetRandomChar(randomChoice);

                Console.Clear();
                Game.PrintSmallHeader();
                Game.PrintResults(playerOneName, playerOneChoice, playerTwoName, playerTwoChoice);
                playAgain = Prompt.ForChar("Play again? (Y/N): ");
                playAgain = Char.ToUpper(playAgain);
            } while (playAgain == 'Y');

            Console.Clear();
        }

        /// <summary>
        /// Starts the game in two player mode.
        /// </summary>
        public static void TwoPlayerMode()
        {
            char playAgain;

            Console.Clear();
            Game.PrintSmallHeader();
            Console.WriteLine();
            string playerOneName = Prompt.ForString("   Enter P1 Name: ");
            string playerTwoName = Prompt.ForString("   Enter P2 Name: ");

            do
            {
                Console.Clear();
                Game.PrintSmallHeader();
                Console.WriteLine($"   Wizard {playerOneName} -vs- Wizard {playerTwoName}");
                Console.WriteLine();
                Game.PrintRules();
                Console.WriteLine("Cast a spell: [1] Fiery Belch [2] Enchanted Napkins [3] Chunky Water");

                char playerOneChoice, playerTwoChoice;

                do
                {
                    Console.WriteLine();
                    playerOneChoice = Prompt.ForCharHidden($"   {playerOneName} -> ");
                }
                while (playerOneChoice != '1' && playerOneChoice != '2' && playerOneChoice != '3');

                do
                {
                    Console.WriteLine();
                    playerTwoChoice = Prompt.ForCharHidden($"   {playerTwoName} -> ");
                }
                while (playerTwoChoice != '1' && playerTwoChoice != '2' && playerTwoChoice != '3');

                Console.Clear();
                Game.PrintSmallHeader();
                Game.PrintResults(playerOneName, playerOneChoice, playerTwoName, playerTwoChoice);
                playAgain = Prompt.ForChar("Play again? (Y/N): ");
                playAgain = Char.ToUpper(playAgain);
            } while (playAgain == 'Y');

            Console.Clear();
        }

        /// <summary>
        /// Shows the game's rules
        /// </summary>
        public static void RulesMode()
        {
            Console.Clear();
            Game.PrintSmallHeader();
            Game.PrintRules();
            Prompt.ForAnyKey();
            Console.Clear();
        }

        /// <summary>
        /// Exits the game
        /// </summary>
        public static void ExitOption()
        {
            Console.Clear();
            Game.PrintLargeWelcomeMessage();
            Console.WriteLine();
            Console.WriteLine("Thank you for playing!");
            Console.WriteLine();
            Thread.Sleep(2000);
            Console.Clear();
        }

    }

    /// <summary>
    /// Contains utility methods that return random values
    /// </summary>
    static class Utility
    {
        /// <summary>
        /// Takes an array of string values and returns a string value from a random index
        /// </summary>
        /// <param name="strings">Array of random player names</param>
        /// <returns></returns>
        public static string GetRandomString(string[] strings)
        {
            Random random = new Random();

            string? randomString = strings[random.Next(0, strings.Length)];

            return randomString;
        }

        /// <summary>
        /// Takes an array of char values and returns a char value from a random index
        /// </summary>
        /// <param name="chars">Array of char values</param>
        /// <returns></returns>
        public static char GetRandomChar(char[] chars)
        {
            Random random = new Random();

            char randomSelection = chars[random.Next(0, chars.Length)];

            return randomSelection;
        }
    }
}