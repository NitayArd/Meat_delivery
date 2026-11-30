using DtoMeatDelivery;
using System.Data;
namespace MeatDeliveryWebService
{
    public class OrderCreator : IModelCreator<Order>
    {
       public Order CreateModel(IDataReader dataReader)
        {
            Order order = new Order()
            {
                OrderId = Convert.ToInt32(dataReader["OrderId"]),
                UserId = dataReader["UserId"].ToString(),
                OrderDate = dataReader["OrderDate"].ToString(),
                OrderShipment = Convert.ToBoolean(dataReader["OrderShipment"]),
                OrderStatusprovided = Convert.ToBoolean(dataReader["OrderStatusprovided"]),
                OrderStatusPayment = Convert.ToBoolean(dataReader["OrderStatusPayment"])
            };
            return order;
        }
    }
}
