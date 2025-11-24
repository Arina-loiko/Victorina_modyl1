namespace Викторина_модульная1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            QuizGame game = new QuizGame();
            game.StartGame();
            Console.WriteLine("Нажмите что угодно");
            Console.ReadKey();
        }
    }
}
