namespace MeatDeliveryWebService.ORM
{
    public class UOWRepositorys
    {
        UserRepository userRepository;
        ProductRepository productRepository;
        OrderRepository orderRepository;
        CityRepository cityRepository;
        CategorieRepository categorieRepository;

        DbContext dbContext;
        UOWModelCreators uowModelCreators;

        public UOWRepositorys(DbContext dbContext, UOWModelCreators uowModelCreators)
        {
            this.dbContext = dbContext;
            this.uowModelCreators = uowModelCreators;
            
        }

        public UserRepository UserRepository
        {
            get
            {
                if (this.userRepository == null)
                {
                    return new UserRepository(this.dbContext, this.uowModelCreators);
                }
                return this.userRepository;
            }
        }
        public ProductRepository ProductRepository
        {
            get
            {
                if (this.productRepository == null)
                {
                    return new ProductRepository(this.dbContext, this.uowModelCreators);
                }
                return this.productRepository;
            }
        }
        public OrderRepository OrderRepository
        {
            get
            {
                if (this.orderRepository == null)
                {
                    return new OrderRepository(this.dbContext, this.uowModelCreators);
                }
                return this.orderRepository;
            }
        }
        public CityRepository CityRepository
        {
            get
            {
                if (this.cityRepository == null)
                {
                    return new CityRepository(this.dbContext, this.uowModelCreators);
                }
                return this.cityRepository;
            }
        }
        public CategorieRepository CategorieRepository
        {
            get
            {
                if (this.categorieRepository == null)
                {
                    return new CategorieRepository(this.dbContext, this.uowModelCreators);
                }
                return this.categorieRepository;
            }
        }
        public void BeginTransaction()
        {
            this.dbContext.BeginTransaction();
        }
        public void Commit()
        {
            this.dbContext.Commit();
        }

        public void Rollback()
        {
            this.dbContext.RollBack();
        }

    }
}
