using MassTransit;
using SharedMessages.Message;

namespace ShippingService.Consumers
{
    /*
     * Es un consumidor de mensajes que implementa la interfaz IConsumer<T> de MassTransit, donde T es el tipo de mensaje que espera recibir.
OrderPlaced es el evento o mensaje publicado por otro microservicio (por ejemplo, el OrderService).
Esta clase se ejecutará automáticamente cuando llegue un mensaje a la cola configurada con ese tipo (OrderPlaced).
Dentro del método Consume, se puede ejecutar cualquier lógica de negocio (guardar en BD, enviar un correo, crear un envío, etc.).
     */
    //esta clase consumira los eventos que vienen de la cola
    //Heredamos la clase mass transit, esta clase va manejar los eventos
    public class OrderPlacedConsumers : IConsumer<OrderPlaced>
    {
        public Task Consume(ConsumeContext<OrderPlaced> context)
        {
            //Aqui ira la logica para manejar los mensajes
            Console.WriteLine($"Order Recived for shippement  {context.Message.orderId}");
            return Task.CompletedTask;
        }
    }
}
