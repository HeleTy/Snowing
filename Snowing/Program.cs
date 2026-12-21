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
