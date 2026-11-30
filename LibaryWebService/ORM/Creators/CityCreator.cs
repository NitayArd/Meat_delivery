using DtoMeatDelivery;
using System.Data;
namespace MeatDeliveryWebService
{
    public class CityCreator : IModelCreator<City>
    {
        public City CreateModel(IDataReader dataReader)
        {
            City city = new City()
            {
                CityId = Convert.ToInt16(dataReader["CityId"]),
                CityName = dataReader["CityName"].ToString(),
                
            };
            return city;
        }
    }
    

    
}
