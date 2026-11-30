using DtoMeatDelivery;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace MeatDeliveryWebService.ORM
{
    public class ProductRepository : Repository, IRepository<Product>
    {
        int allProduct;
        public int AllProduct
        {
            get { return this.allProduct; }

        }
        public ProductRepository(DbContext dbContext, UOWModelCreators modelCreators) : base(dbContext, modelCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM Product WHERE ProductId = {id}";
            return this.dbContext.ChangeDb(sql) > 0;
        }

        public bool Insert(Product product)
        {
            string sql = $@"INSERT INTO Product (ProductName, ProductDescription, ProductPrice, ProductWeight, ProductInventory, ProductImage, CategoriesId) 
                        VALUES (@ProductName, @ProductDescription, @ProductPrice, @ProductWeight, @ProductInventory, @ProductImage, @CategoriesId)";
            this.dbContext.AddParameter("@ProductName", product.ProductName);
            this.dbContext.AddParameter("@ProductDescription", product.ProductDescription);
            this.dbContext.AddParameter("@ProductPrice", product.ProductPrice);
            this.dbContext.AddParameter("@ProductWeight", product.ProductWeight);
            this.dbContext.AddParameter("@ProductInventory", product.ProductInventory);
            this.dbContext.AddParameter("@ProductImage", product.ProductImage);
            this.dbContext.AddParameter("@CategoriesId", product.CategoriesId);

            return this.dbContext.ChangeDb(sql) > 0;
        }
        public List<ProductShoppingBasket> GetShoppingBasket(string userId)
        {
            List<ProductShoppingBasket> productShoppingBaskets = new List<ProductShoppingBasket>();
            string sql = @$"SELECT
    OrderProduct.OrderID,
    OrderProduct.ProductID,
    OrderProduct.ProductQuantity,
    OrderProduct.ProductPrice,
    Product.ProductName,
    Product.ProductImage,
    Order.UserId,
    Order.OrderStatusPayment
FROM
    Product
    INNER JOIN (
        [Order]
        INNER JOIN OrderProduct ON Order.OrderID = OrderProduct.OrderID
    ) ON Product.ProductId = OrderProduct.ProductID
WHERE
    (
        ((Order.UserId) = ""{userId}"")
        AND ((Order.OrderStatusPayment) = False)
    );";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    productShoppingBaskets.Add(this.modelCreators.ProductShoppingBasketCreator.CreateModel(reader));

                }
                this.allProduct = productShoppingBaskets.Count;
                return productShoppingBaskets;
            }
            return null;
        }
        private List<Product> GetProductList(string sql)
        {
            List<Product> products = new List<Product>();
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    products.Add(this.modelCreators.ProductCreator.CreateModel(reader));
                }
                this.allProduct = products.Count;
            }
            return products;
        }

        public Product Select(string id)
        {
            string sql = $"SELECT * FROM Product WHERE ProductId = {id}";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.ProductCreator.CreateModel(reader);
            }

            return null;
        }


        public List<Product> SelectAll()
        {
            List<Product> products = new List<Product>();
            string sql = "SELECT * FROM Product";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    products.Add(this.modelCreators.ProductCreator.CreateModel(reader));

                }
                this.allProduct = products.Count;
                return products;
            }
            return null;
        }

        public bool Update(Product model)
        {
            string sql = $@"UPDATE Product SET 
                            ProductName = @ProductName, 
                            ProductDescription = @ProductDescription, 
                            ProductPrice = @ProductPrice, 
                            ProductWeight = @ProductWeight, 
                            ProductInventory = @ProductInventory, 
                            ProductImage = @ProductImage, 
                            CategoriesId = @CategoriesId
                        WHERE ProductId = @ProductId";
            this.dbContext.AddParameter("@ProductName", model.ProductName);
            this.dbContext.AddParameter("@ProductDescription", model.ProductDescription);
            this.dbContext.AddParameter("@ProductPrice", model.ProductPrice);
            this.dbContext.AddParameter("@ProductWeight", model.ProductWeight);
            this.dbContext.AddParameter("@ProductInventory", model.ProductInventory);
            this.dbContext.AddParameter("@ProductImage", model.ProductImage);
            this.dbContext.AddParameter("@CategoriesId", model.CategoriesId);
            this.dbContext.AddParameter("@ProductId", model.ProductId);

            return this.dbContext.ChangeDb(sql) > 0;
        }

        internal List<Product> GetProsuctByPage(int page, int productsPerPage)
        {
            List<Product> products = this.SelectAll();
            return GetProductForPage(products, page, productsPerPage);
        }

        internal List<Product> GetProsuctByCatgory(int page, int currentCatgoryId, int productsPerPage)
        {
            string sql = $@"SELECT
    Product.*,
    Product.ProductId,
    Product.ProductName,
    Product.ProductDescription,
    Product.ProductPrice,
    Product.ProductWeight,
    Product.ProductInventory,
    Product.ProductImage,
    Product.CategoriesId
FROM
    Product
WHERE
    (
        ((Product.ProductInventory) > 0)
        AND ((Product.CategoriesId) = {currentCatgoryId})
    );";
            List<Product> products = GetProductList(sql);
            this.allProduct = products.Count;
            return GetProductForPage(products, page, productsPerPage);
        }
        private List<Product> GetProductForPage(List<Product> products, int page, int productsPerPage)
        {
            this.allProduct = products.Count;
            return products.Skip<Product>((page - 1) * productsPerPage).Take(productsPerPage).ToList();

        }

    }
}
