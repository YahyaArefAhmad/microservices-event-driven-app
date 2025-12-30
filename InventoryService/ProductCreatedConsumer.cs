using MassTransit;
using Shared.Messages;

public class ProductCreatedConsumer : IConsumer<ProductCreated>
{
    public async Task Consume(ConsumeContext<ProductCreated> context)
    {
        // هنا نكتب ما سيحدث عند استلام الرسالة
        Console.WriteLine($"[استلام بنجاح] تم إضافة منتج جديد: {context.Message.Name}");
        await Task.CompletedTask;
    }
}