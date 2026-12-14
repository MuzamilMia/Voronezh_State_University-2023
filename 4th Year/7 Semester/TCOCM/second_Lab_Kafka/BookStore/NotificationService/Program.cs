using Confluent.Kafka;
using System;
using System.Threading;

namespace BookStore.NotificationService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Notification Service is starting...");

            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "notification-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Null, string>(config).Build();
            consumer.Subscribe("book-created");

            Console.WriteLine("Listening to Kafka topic 'book-created'...");

            // This infinite loop keeps the service running
            while (true)
            {
                try
                {
                    var consumeResult = consumer.Consume(CancellationToken.None);
                    if (consumeResult != null)
                    {
                        Console.WriteLine($"[Notification Service] Received event: {consumeResult.Message.Value}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Kafka Error: {ex.Message}");
                }
            }
        }
    }
}