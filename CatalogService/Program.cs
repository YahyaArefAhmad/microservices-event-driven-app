using MassTransit;
using Shared.Messages;;

var builder = WebApplication.CreateBuilder(args);

// إعداد MassTransit للربط مع RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

var app = builder.Build();

// اختبار إرسال رسالة عند تشغيل الخدمة (فقط للتأكد من الربط)
app.MapGet("/test-publish", async (IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new ProductCreated(Guid.NewGuid(), "منتج تجريبي"));
    return Results.Ok("تم إرسال الرسالة إلى RabbitMQ بنجاح!");
});

app.Run();