using DtoMeatDelivery;
using System.Data;
namespace MeatDeliveryWebService
{
    public class ProductCreator : IModelCreator<Product>
    {
        public Product CreateModel(IDataReader dataReader)
        {
            Product product = new Product()
            {
                ProductId = Convert.ToInt16(dataReader["ProductId"]),
                ProductName = dataReader["ProductName"].ToString(),
                ProductDescription = dataReader["ProductDescription"].ToString(),
                ProductPrice = Convert.ToDouble(dataReader["ProductPrice"]),
                ProductWeight = dataReader["ProductWeight"].ToString(),
                ProductInventory = Convert.ToInt32(dataReader["ProductInventory"]),
                ProductImage = dataReader["ProductImage"].ToString(),
                CategoriesId = Convert.ToInt16(dataReader["CategoriesId"])
            };
            return product;
        }
    

    }
}
