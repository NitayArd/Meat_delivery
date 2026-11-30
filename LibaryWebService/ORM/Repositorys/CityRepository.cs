using DtoMeatDelivery;
using System.Data;

namespace MeatDeliveryWebService.ORM
{
    public class CityRepository: Repository, IRepository<City>
    {
        public CityRepository(DbContext dbContext, UOWModelCreators modelCreators) : base(dbContext, modelCreators)
        {
        }
        public bool Delete(string id)
        {
            string sql = $"DELETE FROM [City] WHERE CityId = {id}";
            return this.dbContext.ChangeDb(sql) > 0;
        }
        public bool Insert(City city)
        {
            string sql = $@"INSERT INTO [Citys] ( CityName) 
                            VALUES ( @CityName)";
            
            this.dbContext.AddParameter("@CityName", city.CityName);
            return this.dbContext.ChangeDb(sql) > 0;
        }
        public City Select(string id)
        {
            string sql = $"SELECT * FROM [Citys] WHERE CityId = {id}";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.CityCreator.CreateModel(reader);
            }

            return null;
        }
        public List<City> SelectAll()
        {
            List<City> cities = new List<City>();
            string sql = "SELECT * FROM [Citys]";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    cities.Add(this.modelCreators.CityCreator.CreateModel(reader));

                }
                return cities;
            }
            return null;
        }
        public bool Update(City city)
        {
            string sql = $@"UPDATE [Citys] SET CityName = @CityName WHERE CityId = {city.CityId}";
            this.dbContext.AddParameter("@CityName", city.CityName);
            return this.dbContext.ChangeDb(sql) > 0;
        }
    
    }
}
