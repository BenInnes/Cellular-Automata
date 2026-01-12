namespace Cellular_Automata
{
    internal class Program
    {
        public static Dictionary<string, char> patternRuleSet = new Dictionary<string, char>();
        public static int size = 10;

        static void Main(string[] args)
        {
            Random rng = new Random();
            int ruleNum = 0;

            Console.WriteLine("Enter a rule number (base 10, number between 0 and 255)");
            ruleNum = Int32.Parse(Console.ReadLine());
            string ruleBin = Convert.ToString(ruleNum, 2).PadLeft(8, '0');

            Console.WriteLine("How large do you want the grid to be");
            size = Int32.Parse(Console.ReadLine());


            char[] currentLive = new char[size];

            for (int i  = 0; i < size; i++)
            {
                currentLive[i] = '0';
            }

            currentLive[currentLive.Length/2] = '1';


            for (int i = 0; i < 8; i++) //populate patternruleset
            {
                patternRuleSet.Add(Convert.ToString(7-i, 2).PadLeft(3, '0'), ruleBin[i]);
            }

            Console.WriteLine("How many repetitions do you want");
            int reps = Int32.Parse(Console.ReadLine());

            Console.WriteLine("How much delay between new lines do you want (ms)");
            int delay = Int32.Parse(Console.ReadLine());

            Console.WriteLine("do you want a random initial start (y/N)");
            string choice = Console.ReadLine().ToLower();

            if (choice == "y")
            {
                for (int i = 0; i < size; i++)
                {
                    if (rng.Next(2) == 0)
                    {
                        currentLive[i] = '1';
                    }
                }
            }

            Console.Clear();

            while (reps > 0)
            {
                drawScreen(currentLive);


                currentLive = (char[])nextState(currentLive).Clone();

                Console.WriteLine();

                Thread.Sleep(delay);

                reps--;
            }
        }

        static void drawScreen(char[] line)
        {
            var frameBuffer = new ConsoleColor[line.Length]; // defaults to black


            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '0')
                {
                    frameBuffer[i] = ConsoleColor.White;
                }
                else if (line[i] == '1')
                {
                    frameBuffer[i] = ConsoleColor.Black;
                }
                else //error
                {
                    frameBuffer[i] = ConsoleColor.Red;
                }
            }

            for (int y = 0; y < frameBuffer.Length; y++)
            {
                Console.BackgroundColor = frameBuffer[y];
                Console.Write("  ");
            }
        }

        static char[] nextState(char[] currentLive)
        {
            char[] newLive = new char[currentLive.Length];

            for (int i = 0; i < currentLive.Length; i++)
            {
                patternRuleSet.TryGetValue(getPattern(currentLive, i), out newLive[i]);
            }

            return newLive;
        }

        static string getPattern(char[] line, int i)
        {
            string pattern = "";

            if (i - 1 >=0)
            {
                pattern = string.Concat(pattern, (line[i-1]));
            }
            else
            {
                pattern = string.Concat(pattern, "0");
            }

            pattern = string.Concat(pattern, line[i]);

            if (i+1 < line.Length)
            {
                pattern = string.Concat(pattern, (line[i+1]));
            }
            else
            {
                pattern = string.Concat(pattern, "0");
            }

            return pattern;
        }
    }
}
