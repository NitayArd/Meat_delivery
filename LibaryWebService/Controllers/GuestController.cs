using DtoMeatDelivery;
using DtoMeatDelivery.ViewModels;
using MeatDeliveryWebService.ORM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace MeatDeliveryWebService.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        DbContext dbContext;
        UOWRepositorys uOWRepositorys;
        UOWModelCreators uOWModelCreators;
        public GuestController()
        {
            this.dbContext = new DbContext();
            this.uOWModelCreators = new UOWModelCreators();
            this.uOWRepositorys = new UOWRepositorys(this.dbContext, this.uOWModelCreators);
        }
        [HttpGet]
        public ProductCatalogViewModel GetProductCatalog(int page = 1, int currentCatgoryId = 0)
        {
            try
            {
                this.dbContext.OpenConnection();

                ProductCatalogViewModel productCatalogViewModel = new ProductCatalogViewModel();
                productCatalogViewModel.page = page;
                productCatalogViewModel.productsPerPage = 9;
                productCatalogViewModel.Categories = this.uOWRepositorys.CategorieRepository.SelectAll();
                productCatalogViewModel.currentCatgoryId = currentCatgoryId;

                if (currentCatgoryId == 0)
                {
                    productCatalogViewModel.Products = this.uOWRepositorys.ProductRepository.GetProsuctByPage(productCatalogViewModel.page, productCatalogViewModel.productsPerPage);
                }
                else if (currentCatgoryId != 0)
                {
                    productCatalogViewModel.Products = this.uOWRepositorys.ProductRepository.GetProsuctByCatgory(productCatalogViewModel.page, currentCatgoryId, productCatalogViewModel.productsPerPage);
                }

                productCatalogViewModel.PagesCount = uOWRepositorys.ProductRepository.AllProduct / productCatalogViewModel.productsPerPage;

                if (productCatalogViewModel.Products.Count % productCatalogViewModel.productsPerPage > 0)
                {
                    productCatalogViewModel.PagesCount++;
                }

                return productCatalogViewModel;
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
        [HttpPost]
        public bool sighnUp(User user)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uOWRepositorys.UserRepository.Insert(user);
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
        public string sighnIn(string userName, string password)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uOWRepositorys.UserRepository.GetUser(userName, password).UserId;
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
        public Product GetProduct(string productId)
        {
            try
            {
                this.dbContext.OpenConnection();

                return this.uOWRepositorys.ProductRepository.Select(productId);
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

