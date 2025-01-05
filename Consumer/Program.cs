
using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Producer.Events;

var kafkabootstrapServers = "localhost:9093";
var schemaRegistryUrl = "http://localhost:8081";
var topic = "LoginAction";

var config = new ConsumerConfig
{
    BootstrapServers = kafkabootstrapServers,
    GroupId = "test-consumer-group",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false

};

var schemaRegistryConfig = new SchemaRegistryConfig
{
    Url = schemaRegistryUrl
};

var schemaRegistryClient = new CachedSchemaRegistryClient(schemaRegistryConfig);

var allSubjects = schemaRegistryClient.GetAllSubjectsAsync().Result;
var schema = schemaRegistryClient.GetLatestSchemaAsync("Producer.Events.LoginAction").Result;





using (var consumer = new ConsumerBuilder<string, LoginAction>(config)
    .SetValueDeserializer(new AvroDeserializer<LoginAction>(schemaRegistryClient).AsSyncOverAsync())
    .Build())
{
    consumer.Subscribe(topic);
    try
    {
        while (true)
        {
            var consumeResult = consumer.Consume();
            Console.WriteLine($"User '{consumeResult.Message.Value.UserName}' login at: '{consumeResult.Message.Value.LoginTime}'.");
            consumer.Commit(consumeResult);
        }
    }
    catch (OperationCanceledException)
    {
        consumer.Close();
    }
    catch (Exception ex)
    {
        await Console.Out.WriteAsync(ex.ToString());
    }

}

