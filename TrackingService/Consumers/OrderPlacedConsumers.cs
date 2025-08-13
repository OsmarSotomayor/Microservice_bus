using MassTransit;
using SharedMessages.Message;

namespace TrackingService.Consumers
{
    public class OrderPlacedConsumers: IConsumer<OrderPlaced>
    {
        public Task Consume(ConsumeContext<OrderPlaced> context)
        {
            //Aqui ira la logica para manejar los mensajes
            Console.WriteLine($"TrackingService: Order Recived for shippement  {context.Message.orderId}");
            return Task.CompletedTask;
        }
    }
}
