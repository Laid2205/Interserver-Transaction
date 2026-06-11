using MassTransit;
using ServiceB;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(bus =>
{
    bus.AddConsumer<ServiceBProbeConsumer>();

    bus.UsingRabbitMq((context, cfg) =>
    {
        var options = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqOptions>() ?? new RabbitMqOptions();

        cfg.Host(options.Host, options.VirtualHost, host =>
        {
            host.Username(options.Username);
            host.Password(options.Password);
        });

        cfg.ReceiveEndpoint("service-b", endpoint =>
        {
            endpoint.ConfigureConsumer<ServiceBProbeConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();
