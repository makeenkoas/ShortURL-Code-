namespace WebApplication1.Models
{
    public static class ShortCodeGenerator
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        private static Random random = new Random();

        public static string Generate(int length = 6)
        {
            var result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = Alphabet[random.Next(Alphabet.Length)];
            }
            return new string(result);
        }
    }
}
