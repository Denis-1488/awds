using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

class Client
{
    public string Name { get; set; }
    public string Purpose { get; set; }

    public Client(string name, string purpose)
    {
        Name = name;
        Purpose = purpose;
    }
}

class Program
{
    static ConcurrentQueue<Client> queue = new ConcurrentQueue<Client>();
    static bool isWorking = true;

    static void Main()
    {
        // Поток обслуживания
        Task serviceTask = Task.Run(() => ServeClients());

        // Несколько потоков добавления клиентов
        Task[] producers = new Task[3];

        for (int i = 0; i < producers.Length; i++)
        {
            int id = i;
            producers[i] = Task.Run(() => AddClients(id));
        }

        Task.WaitAll(producers);

        // После добавления клиентов останавливаем обслуживание
        isWorking = false;
        serviceTask.Wait();

        Console.WriteLine("Банк закрито.");
    }

    static void AddClients(int threadId)
    {
        string[] purposes = { "Кредит", "Оплата", "Консультація" };

        for (int i = 0; i < 5; i++)
        {
            var client = new Client($"Client_{threadId}_{i}", purposes[i % purposes.Length]);
            queue.Enqueue(client);

            Console.WriteLine($"[Потік {threadId}] Додано: {client.Name}");
            Thread.Sleep(500);
        }
    }

    static void ServeClients()
    {
        while (isWorking || !queue.IsEmpty)
        {
            if (queue.TryDequeue(out Client client))
            {
                Console.WriteLine($"Обслуговується: {client.Name} ({client.Purpose})");
                Thread.Sleep(1000);
            }
        }
    }
}