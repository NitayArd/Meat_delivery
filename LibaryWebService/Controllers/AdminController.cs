using DtoMeatDelivery;
using MeatDeliveryWebService.ORM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace MeatDeliveryWebService.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        DbContext dbContext;
        UOWRepositorys uOWRepositorys;
        UOWModelCreators uOWModelCreators;
        public AdminController()
        {
            this.dbContext = new DbContext();
            this.uOWModelCreators = new UOWModelCreators();
            this.uOWRepositorys = new UOWRepositorys(this.dbContext, this.uOWModelCreators);
        }

        [HttpPost]
        public bool UpdateProduct(Product product)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepositorys.ProductRepository.Update(product);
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
        [HttpPost]
        public bool AddProduct(Product product)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepositorys.ProductRepository.Insert(product);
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
        [HttpGet]
        public List<Order> GetOrderByUserId(string userId)
        {
            try
            {
                this.dbContext.OpenConnection();
                return this.uOWRepositorys.OrderRepository.GetOrderByUserId(userId);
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

    }
}
