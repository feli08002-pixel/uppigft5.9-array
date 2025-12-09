using System;

namespace uppigft5._9_array
{
    class Program
    {
        static void Main()
        {
            string[] namn = new string[1000];
            int antalNamn = 0;

            while (antalNamn < namn.Length)
            {
                Console.Write("Skriv ett namn: ");
                namn[antalNamn] = Console.ReadLine();
                antalNamn++;

                Console.Write("Vill du lägga till fler namn? (j/n): ");
                string svar = Console.ReadLine().ToLower();
                if (svar == "n")
                    break;
            }

            Console.WriteLine();
            Console.Write("Vilket namn vill du söka efter? ");
            string namnSök = Console.ReadLine();

            int förekomster = 0;

            for (int i = 0; i < antalNamn; i++)
            {
                if (namn[i] == namnSök)
                {
                    förekomster++;
                }
            }

            Console.WriteLine($"Namnet {namnSök} förekommer {förekomster} gånger.");
        }
    }
}
