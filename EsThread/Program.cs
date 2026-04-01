namespace EsThread
{
    internal class Program
    {
        static Thread[] utenti = new Thread[5];
        static SemaphoreSlim stampanti = new SemaphoreSlim(2, 2);
        static Random r = new Random();
        static void Main(string[] args)
        {
            for (int i = 0; i < utenti.Length; i++)
            {
                int idUtente = i + 1;
                utenti[i] = new Thread(() => Stampa(idUtente));
                utenti[i].Start();
            }
            for (int i = 0; i < utenti.Length; i++)
            {
                utenti[i].Join();
            }

            Console.WriteLine("Gli utenti hanno finito di stampare");
        }

        static void Stampa(int utenteT)
        {
            stampanti.Wait();
            Console.WriteLine($"L'utente {utenteT} sta stampando...");
            int tempoStampante = r.Next(800, 2500);
            Thread.Sleep(tempoStampante);
            Console.WriteLine($"Stampato. Si è liberata una stampante...");
            stampanti.Release();
            Console.WriteLine($"Stampanti libere: {stampanti.CurrentCount}");
        }
    }
}
