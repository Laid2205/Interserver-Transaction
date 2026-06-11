using MassTransit;
using ServiceA;
using Transaction.Contracts;
using Transaction.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(bus =>
{
    bus.AddConsumer<ServiceAProbeConsumer>();
    bus.AddRequestClient<ServiceAProbeRequested>(new Uri("queue:service-a"));
    bus.AddRequestClient<ServiceBProbeRequested>(new Uri("queue:service-b"));

    bus.UsingRabbitMq((context, cfg) =>
    {
        var options = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqOptions>() ?? new RabbitMqOptions();

        cfg.Host(options.Host, options.VirtualHost, host =>
        {
            host.Username(options.Username);
            host.Password(options.Password);
        });

        cfg.ReceiveEndpoint("service-a", endpoint =>
        {
            endpoint.ConfigureConsumer<ServiceAProbeConsumer>(context);
        });
    });
});

builder.Services
    .AddGrpcClient<TransactionValidator.TransactionValidatorClient>(client =>
    {
        client.Address = new Uri(builder.Configuration["Grpc:ServiceCUrl"] ?? "http://localhost:5003");
    });

var app = builder.Build();

app.MapPost("/transactions", async (
    IRequestClient<ServiceAProbeRequested> serviceAClient,
    IRequestClient<ServiceBProbeRequested> serviceBClient,
    TransactionValidator.TransactionValidatorClient serviceCClient,
    CancellationToken cancellationToken) =>
{
    var transactionId = Guid.NewGuid();

    var serviceAResponseTask = serviceAClient.GetResponse<ServiceAProbeCompleted>(
        new ServiceAProbeRequested(transactionId),
        cancellationToken);

    var serviceBResponseTask = serviceBClient.GetResponse<ServiceBProbeCompleted>(
        new ServiceBProbeRequested(transactionId),
        cancellationToken);

    await Task.WhenAll(serviceAResponseTask, serviceBResponseTask);

    var serviceAResponse = serviceAResponseTask.Result.Message;
    var serviceBResponse = serviceBResponseTask.Result.Message;

    var serviceCResponse = await serviceCClient.ValidateAsync(
        new ValidateTransactionRequest
        {
            TransactionId = transactionId.ToString(),
            ServiceAOk = serviceAResponse.Success,
            ServiceBOk = serviceBResponse.Success
        },
        cancellationToken: cancellationToken);

    var result = new TransactionResult(
        transactionId,
        serviceAResponse.Success,
        serviceBResponse.Success,
        serviceCResponse.Success,
        serviceAResponse.Success && serviceBResponse.Success && serviceCResponse.Success,
        serviceCResponse.Message);

    return Results.Ok(result);
});

app.MapGet("/", () => Results.Ok(new { service = "A", endpoint = "POST /transactions" }));

app.Run();
