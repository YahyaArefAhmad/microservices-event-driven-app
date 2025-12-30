using MassTransit;
using Shared.Messages;

public class BasketConsumer : IConsumer<ProductCreated>
{
    public virtual async Task Consume(ConsumeContext<ProductCreated> context)
    {
        Console.WriteLine($"[سلة التسوق] تم تحديث قائمة المنتجات المتوفرة: {context.Message.Name}");
        await Task.CompletedTask;
    }
}