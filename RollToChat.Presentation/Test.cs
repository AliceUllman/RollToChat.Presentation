namespace RollToChat.Presentation
{
    public static class Test
    {
        public static void msg<T>(T msg)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }

}
