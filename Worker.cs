using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Transactions;

namespace MongoChangeStreamWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IMongoCollection<TransactionEvent>
    _transactions;
    public Worker(
          ILogger<Worker> logger,
          IOptions<MongoSettings> settings)
    {
        _logger = logger;

        var client =
            new MongoClient(
                settings.Value.ConnectionString);

        var database =
            client.GetDatabase(
                settings.Value.DatabaseName);

        _transactions =
            database.GetCollection<TransactionEvent>(
                settings.Value.TransactionCollection);
    }

    protected override async Task ExecuteAsync( CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Mongo Change Stream Started");

        using var cursor =
            await _transactions.WatchAsync(
                cancellationToken: stoppingToken);

        await cursor.ForEachAsync(
            change =>
            {
                if (change.OperationType ==
                    ChangeStreamOperationType.Insert)
                {
                    var transaction =
                        change.FullDocument;

                    Console.WriteLine(
                        $"New Transaction: {transaction.TransactionId}");
                }
            },
            stoppingToken);
    }
}
