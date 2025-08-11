using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedMessages.Message
{
    //Este record es lo que se comparte entre apps
    //Se creara record por cuestion de la inmutabilidad
    public sealed record OrderPlaced(Guid orderId, int Quantity);
}
