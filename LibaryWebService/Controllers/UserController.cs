using DtoMeatDelivery;
using MeatDeliveryWebService.ORM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MeatDeliveryWebService.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        DbContext dbContext;
        UOWRepositorys uOWRepositorys;
        UOWModelCreators uOWModelCreators;
        public UserController()
        {
            this.dbContext = new DbContext();
            this.uOWModelCreators = new UOWModelCreators();
            this.uOWRepositorys = new UOWRepositorys(this.dbContext, this.uOWModelCreators);
        }


        [HttpGet]
        
        public List<ProductShoppingBasket> GetShoppingBasket(string userId)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uOWRepositorys.ProductRepository.GetShoppingBasket(userId);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }
        [HttpGet]
        public bool MakePayment (int orderId, bool OrderShipment)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepositorys.OrderRepository.MakePayment(orderId, OrderShipment);
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                this.dbContext.CloseConnection();
            }
        }


    }
}
