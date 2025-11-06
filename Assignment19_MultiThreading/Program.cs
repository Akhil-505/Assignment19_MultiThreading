internal class Program
{
    static void PrintNumbers()
    {
        for (int i = 1; i <= 26; i++)
        {
            Console.WriteLine($"[Thread] {Thread.CurrentThread.ManagedThreadId} Number {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine($"[Thread] {Thread.CurrentThread.ManagedThreadId} Finished");
    }
    static void PrintAlphabets()
    {
        for (char i = 'A'; i <= 'Z'; i++)
        {
            Console.WriteLine($"[Thread] {Thread.CurrentThread.ManagedThreadId} Alphabet {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine($"[Thread] {Thread.CurrentThread.ManagedThreadId} Finished");
    }
    private static void Main(string[] args)
    {
        Thread thread1 = new Thread(PrintNumbers);
        Thread thread2 = new Thread(PrintAlphabets);
        Console.WriteLine("Thread 1 Started");
        thread1.Start();
        Console.WriteLine("Thread 2 Started");
        thread2.Start();
        thread1.Join();
        thread2.Join();
        Console.WriteLine("Task Finished");

    }
}