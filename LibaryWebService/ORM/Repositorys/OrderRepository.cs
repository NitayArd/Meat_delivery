using DtoMeatDelivery;
using System.Data;

namespace MeatDeliveryWebService.ORM
{
    public class OrderRepository : Repository, IRepository<Order>
    {
        public OrderRepository(DbContext dbContext, UOWModelCreators modelCreators) : base(dbContext, modelCreators)
        {
        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM [Order] WHERE OrderId = {id}";
            return this.dbContext.ChangeDb(sql) > 0;
        }

        public bool Insert(Order order)
        {
            string sql = $@"INSERT INTO [Order] ( UserId, OrderDate, OrderShipment, OrderStatusprovided, OrderStatusPayment ) 
                            VALUES ( @UserId, @OrderDate, @OrderShipment, @OrderStatusprovided, @OrderStatusPayment)";
            
            this.dbContext.AddParameter("@UserId", order.UserId);
            this.dbContext.AddParameter("@OrderDate", order.OrderDate);
            this.dbContext.AddParameter("@OrderShipment", order.OrderShipment);
            this.dbContext.AddParameter("@OrderStatusprovided", order.OrderStatusprovided);
            this.dbContext.AddParameter("@OrderStatusPayment", order.OrderStatusPayment);

            return this.dbContext.ChangeDb(sql) > 0;
        }

        public Order Select(string id)
        {
            string sql = $"SELECT * FROM [Order] WHERE OrderId = {id}";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.OrderCreator.CreateModel(reader);
            }

            return null;
        }

        public List<Order> SelectAll()
        {
            List<Order> orders = new List<Order>();
            string sql = "SELECT * FROM [Order]";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    orders.Add(this.modelCreators.OrderCreator.CreateModel(reader));

                }
                return orders;
            }
            return null;
        }

        public bool Update(Order model)
        {
            string sql = $@"UPDATE [Order] SET 
                            UserId = @UserId, 
                            OrderDate = @OrderDate, 
                            OrderShipment = @OrderShipment, 
                            OrderStatusprovided = @OrderStatusprovided, 
                            OrderStatusPayment = @OrderStatusPayment
                        WHERE OrderId = @OrderId";
            this.dbContext.AddParameter("@UserId", model.UserId);
            this.dbContext.AddParameter("@OrderDate", model.OrderDate);
            this.dbContext.AddParameter("@OrderShipment", model.OrderShipment);
            this.dbContext.AddParameter("@OrderStatusprovided", model.OrderStatusprovided);
            this.dbContext.AddParameter("@OrderStatusPayment", model.OrderStatusPayment);
            this.dbContext.AddParameter("@OrderId", model.OrderId);

            return this.dbContext.ChangeDb(sql) > 0;
        }

        internal List<Order> GetOrderByUserId(string userId)
        {
            List<Order> orders = new List<Order>();
            string sql = $@"SELECT
    Order.OrderID,
    Order.OrderDate,
    Order.OrderShipment,
    Order.OrderStatusprovided,
    Order.UserId,
    Order.OrderStatusPayment
FROM
    [Order]
WHERE
    (((Order.UserId) = ""{userId}""));";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    orders.Add(this.modelCreators.OrderCreator.CreateModel(reader));

                }
                
                return orders;
            }
            return null;
        }

        internal bool MakePayment(int orderId, bool orderShipment)
        {
           string sql = $@"UPDATE [Order] SET 
                            OrderShipment = @OrderShipment, 
                            OrderStatusPayment = @OrderStatusPayment
                        WHERE OrderId = @OrderId";
            this.dbContext.AddParameter("@OrderShipment", orderShipment);
            this.dbContext.AddParameter("@OrderStatusPayment", true);
            this.dbContext.AddParameter("@OrderId", orderId);
            return this.dbContext.ChangeDb(sql) > 0;
        }
    }
}
