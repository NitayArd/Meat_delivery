namespace MeatDeliveryWebService
{
    public class UOWModelCreators
    {
        UserCreator userCreator;
        ProductCreator productCreator;
        OrderCreator orderCreator;
        CityCreator cityCreator;
        CategoriesCreator categoriesCreator;
        ProductShoppingBasketCreator productShoppingBasketCreator;

        public UserCreator UserCreator
        {
            get
            {
                if (userCreator == null)
                {
                    userCreator = new UserCreator();
                }
                return this.userCreator;
            }

        }
        public ProductCreator ProductCreator
        {
            get
            {
                if (productCreator == null)
                {
                    productCreator = new ProductCreator();
                }
                return this.productCreator;
            }
        }
        public OrderCreator OrderCreator
        {
            get
            {
                if (orderCreator == null)
                {
                    orderCreator = new OrderCreator();
                }
                return this.orderCreator;
            }
        }
        public CityCreator CityCreator
        {
            get
            {
                if (cityCreator == null)
                {
                    cityCreator = new CityCreator();
                }
                return this.cityCreator;
            }
        }
        public CategoriesCreator CategoriesCreator
        {
            get
            {
                if (categoriesCreator == null)
                {
                    categoriesCreator = new CategoriesCreator();
                }
                return this.categoriesCreator;
            }

        }
        public ProductShoppingBasketCreator ProductShoppingBasketCreator
        {
            get
            {
                if (productShoppingBasketCreator == null)
                {
                    productShoppingBasketCreator = new ProductShoppingBasketCreator();
                }
                return this.productShoppingBasketCreator;
            }
        }

    }
}
