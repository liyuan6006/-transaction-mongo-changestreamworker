namespace MongoChangeStreamWorker;

public class MongoSettings
{
    public string ConnectionString { get; set; }

    public string DatabaseName { get; set; }

    public string TransactionCollection { get; set; }
}