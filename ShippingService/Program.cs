using MassTransit;
using ShippingService.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        }); //donde encontrar rabbit server

        //configuramos las colas
        //creamos el binding entre el queue y el exchange
        cfg.ReceiveEndpoint("shipping-order-queue", e => //Se crea una cola llamada order-placed. MassTransit automáticamente la declara en RabbitMQ si no existe.
        {
            e.Consumer<OrderPlacedConsumers>();
            e.Durable = true;

            //Agregamos la el bind al exchange 
            e.Bind("order-placed-exchange",  x=>
            {
                x.RoutingKey = "order.shipping";
                x.ExchangeType = "direct";
            });
        });
    });
});
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
