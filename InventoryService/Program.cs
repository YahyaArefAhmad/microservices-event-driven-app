using MassTransit;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    // نخبر النظام بوجود مستهلك (Consumer) في هذه الخدمة
    x.AddConsumer<ProductCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context); // إعداد النقاط الطرفية تلقائياً
    });
});

var app = builder.Build();
app.Run();