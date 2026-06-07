using MongoChangeStreamWorker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
