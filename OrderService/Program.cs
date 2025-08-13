using MassTransit;
using SharedMessages.Message;

var builder = WebApplication.CreateBuilder(args);

//Agregamos configuracion para mass transient , a si se agrega a los servicios 
builder.Services.AddMassTransit((x) =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq://localhost"); //donde encontrar rabbit server
        //Esta lienea dice que este exchange recibira mensajes de este tipo
        cfg.Message<OrderPlaced>(x => x.SetEntityName("order-placed-exchange"));
        //Agregamos el tipo de exchange
        cfg.Publish<OrderPlaced>(x => x.ExchangeType = "direct");
    });

});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapPost("/orders", async (OrderRequest order, IBus bus) =>
{
    var orderPlacedMessage = new OrderPlaced(order.orderId, order.quantuty);

    await bus.Publish(orderPlacedMessage, context =>
    {
        context.SetRoutingKey(order.quantuty > 10 ? "order.shipping" : "order.tracking");
    });

    return Results.Created($"/orders/{order.orderId}", orderPlacedMessage);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public record OrderRequest(Guid orderId, int quantuty);