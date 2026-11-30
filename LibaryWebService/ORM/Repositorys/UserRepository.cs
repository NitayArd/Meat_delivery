using DtoMeatDelivery;
using MeatDeliveryWebService;
using System.Collections.Generic;
using System.Data;

namespace MeatDeliveryWebService
{
    public class UserRepository : Repository, IRepository<User>
    {

        public UserRepository(DbContext dbContext, UOWModelCreators modelCreators) : base(dbContext, modelCreators)
        {

        }



        public bool Delete(string id)
        {
            string sql = $"DELETE FROM [User] WHERE UserId = {id}";
            return this.dbContext.ChangeDb(sql) > 0;
        }

        public bool Insert(User user)
        {
            //string sql = $@"INSERT INTO Users (UserId, UserName, Email, UserPassword, UserPhone, CityId, Addresses) 
            //                VALUES ('{user.UserId}'
            //                    ,'{user.UserName}'
            //                    ,'{user.UserEmail}' 
            //                    ,'{user.UserPassword}'
            //                    ,'{user.UserPhone}'
            //                    ,{user.CityId}
            //                    ,'{user.Addresses}')";
            string sql = $@"INSERT INTO [User] (UserId, UserName, Email, UserPassword, UserPhone, CityId, Addresses) 
                            VALUES (@UserId, @UserName, @Email, @UserPassword, @UserPhone, @CityId, @Addresses)";
            this.dbContext.AddParameter("@UserId", user.UserId);
            this.dbContext.AddParameter("@UserName", user.UserName);
            this.dbContext.AddParameter("@Email", user.UserEmail);
            this.dbContext.AddParameter("@UserPassword", user.UserPassword);
            this.dbContext.AddParameter("@UserPhone", user.UserPhone);
            this.dbContext.AddParameter("@CityId", user.CityId);
            this.dbContext.AddParameter("@Addresses", user.Addresses);

            return this.dbContext.ChangeDb(sql) > 0;
        }
        public User Select(string id)
        {
            string sql = $"SELECT * FROM [User] WHERE UserId  = {id}";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.UserCreator.CreateModel(reader);
            }

            return null;
        }
        public User GetUser(string UserName, string password)
        {
            string sql = $"SELECT * FROM [User] WHERE UserName = {UserName} AND UserPassword = {password}";
            using(IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.UserCreator.CreateModel(reader);
            }

            return null;
                        
            
        }

        public List<User> SelectAll()
        {
            List<User> users = new List<User>();
            string sql = "SELECT * FROM [User]";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    users.Add(this.modelCreators.UserCreator.CreateModel(reader));

                }
                return users;
            }
            return null;
        }
      

        public bool Update(User user)
        {
            string sql = $@"UPDATE [User] SET 
                            UserName = @UserName, 
                            Email = @Email, 
                            UserPassword = @UserPassword, 
                            UserPhone = @UserPhone, 
                            CityId = @CityId, 
                            Addresses = @Addresses
                        WHERE UserId = @UserId";
            this.dbContext.AddParameter("@UserName", user.UserName);
            this.dbContext.AddParameter("@Email", user.UserEmail);
            this.dbContext.AddParameter("@UserPassword", user.UserPassword);
            this.dbContext.AddParameter("@UserPhone", user.UserPhone);
            this.dbContext.AddParameter("@CityId", user.CityId);
            this.dbContext.AddParameter("@Addresses", user.Addresses);
            this.dbContext.AddParameter("@UserId", user.UserId);
            return this.dbContext.ChangeDb(sql) > 0;
        }
    }
}
