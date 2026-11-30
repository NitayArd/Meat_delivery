using System.Data;
using DtoMeatDelivery;

namespace MeatDeliveryWebService
{
    public class UserCreator : IModelCreator<User>
    {
        public User CreateModel(IDataReader dataReader)
        {
            User user = new User()
            {
                UserId = dataReader["UserId"].ToString(),
                UserName = dataReader["UserName"].ToString(),
                UserEmail = dataReader["UserEmail"].ToString(),
                UserPassword = dataReader["UserPassword"].ToString(),
                UserPhone = dataReader["UserPhone"].ToString(),
                CityId = Convert.ToInt16(dataReader["CityId"]),
                Addresses = dataReader["Addresses"].ToString()
            };
            return user;

        }
    }
    
    
}
