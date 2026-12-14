using Confluent.Kafka;
using System.Threading.Tasks;
using System;

namespace BookStore.BL.Kafka
{
    public interface IKafkaProducer
    {
        Task ProduceAsync(string topic, string message);
    }

    public class KafkaProducer : IKafkaProducer, IDisposable
    {
        private readonly IProducer<Null, string> _producer;

        public KafkaProducer()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task ProduceAsync(string topic, string message)
        {
            try
            {
                var result = await _producer.ProduceAsync(topic, new Message<Null, string> { Value = message });
                Console.WriteLine($"[Kafka Producer] Sent to {result.TopicPartitionOffset}");
            }
            catch (ProduceException<Null, string> e)
            {
                Console.WriteLine($"[Kafka Producer] Delivery failed: {e.Error.Reason}");
            }
        }

        public void Dispose()
        {
            _producer.Dispose();
        }
    }
}