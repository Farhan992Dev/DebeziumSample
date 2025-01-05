using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Microsoft.Data.SqlClient;
using Producer.Events;

string text;
while ((text = Console.ReadLine()) != "q")

{
    try
    {
        var schemaRegistry = new CachedSchemaRegistryClient(new SchemaRegistryConfig
        {
            Url = "http://localhost:8081"
        });

        Console.WriteLine("Enter user name : ");
        var userName= Console.ReadLine();

        var loginEvent = new LoginAction { UserName = userName, LoginTime = DateTime.Now.ToString() };


        var avroSerializerConfig = new AvroSerializerConfig
        {
            SubjectNameStrategy = SubjectNameStrategy.Record
        };

        var avroSerializer = new AvroSerializer<LoginAction>(schemaRegistry, avroSerializerConfig);



        var payload = await avroSerializer.SerializeAsync(loginEvent, SerializationContext.Empty);



        var sqlClient = new SqlConnection("Persist Security Info=False;User ID=sa;Password=Password!;Initial Catalog=OutboxCDC;Data Source=.,14333;Encrypt=True;TrustServerCertificate=true;");

        sqlClient.Open();

        var command = sqlClient.CreateCommand();
        command.CommandText = "INSERT INTO dbo.Outbox  VALUES (@Key,@EventType,@Payload,@CreatedAt)";

        command.Parameters.AddWithValue("@Key", loginEvent.GetType().Name);
        command.Parameters.AddWithValue("@EventType", loginEvent.GetType().Name);
        command.Parameters.AddWithValue("@Payload", payload);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString());

        command.ExecuteNonQuery();

        sqlClient.Close();

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}