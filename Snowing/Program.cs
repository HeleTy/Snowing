namespace Snowing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;
            Console.CursorVisible = false;
            Console.OutputEncoding = System.Text.Encoding.UTF8;


            //TODO> preklesleni stare pozice vlocky mezerou
            //TODO> vice vlocek najednou
            //TODO> nahodna pozice x
            //TODO> odstraneni vlocky, ktera dopadne
            //TODO> pridani nove vlocky pri kazde iteraci
            //TODO> pridani nove vlocky s pravdepodobnosti (40 %)
            //TODO> nastaveni ruznych symbolu pro vlocku static char[] symbols = { '❄', '❅', '❆', '✻', '✼', '✽', '*'};
            //TODO> nastaveni barvicek
            //TODO> udelani dopadu snehu a jeho pribyvani  Console.Write('█');
            int x = 15;
            int y = 0;

            while (!Console.KeyAvailable)
            {
                Console.SetCursorPosition(x, y);
                Console.WriteLine('*');

                if (y < height-1)
                {                   
                    y++;
                }

                Thread.Sleep(70);
            }
            Console.CursorVisible = true;
            Console.ResetColor();
        }
    }
}
