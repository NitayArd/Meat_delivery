using DtoMeatDelivery;
using System.Data;
namespace MeatDeliveryWebService
{
    public class ProductShoppingBasketCreator : IModelCreator<ProductShoppingBasket>
    {
        public ProductShoppingBasket CreateModel(IDataReader dataReader)
        {
            ProductShoppingBasket productShoppingBasket = new ProductShoppingBasket()

            {
                ProductId = Convert.ToInt16(dataReader["ProductId"]),
                ProductName = dataReader["ProductName"].ToString(),
                ProductPrice = Convert.ToDouble(dataReader["ProductPrice"]),
                ProductImage = dataReader["ProductImage"].ToString(),
                ProductQuantity = Convert.ToInt16(dataReader["ProductQuantity"])
            };
            return productShoppingBasket;
        }

    }
}
