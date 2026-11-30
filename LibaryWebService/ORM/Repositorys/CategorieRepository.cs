using DtoMeatDelivery;
using System.Data;

namespace MeatDeliveryWebService.ORM
{
    public class CategorieRepository: Repository, IRepository<Categorie>
    {
        public CategorieRepository(DbContext dbContext, UOWModelCreators modelCreators) : base(dbContext, modelCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = $"DELETE FROM [Categories] WHERE CategorieId = {id}";
            return this.dbContext.ChangeDb(sql) > 0;
        }

        public bool Insert(Categorie categorie)
        {
            string sql = $@"INSERT INTO [Categories] ( CategorieName, CategorieImage) 
                            VALUES (@CategorieName, @CategoriesImage)";
            this.dbContext.AddParameter("@CategorieName", categorie.CategorieName);
            this.dbContext.AddParameter("@CategorieImage", categorie.CategorieImage);
            return this.dbContext.ChangeDb(sql) > 0;
        }

        public Categorie Select(string id)
        {
            string sql = $"SELECT * FROM [Categories] WHERE CategorieId = {id}";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                reader.Read();
                return this.modelCreators.CategoriesCreator.CreateModel(reader);
            }

            return null;

        }

        public List<Categorie> SelectAll()
        {
            List<Categorie> categories = new List<Categorie>();
            string sql = "SELECT * FROM [Categories]";
            using (IDataReader reader = this.dbContext.Select(sql))
            {
                while (reader.Read())
                {
                    categories.Add(this.modelCreators.CategoriesCreator.CreateModel(reader));

                }
                return categories;
            }
            return null;
        }

        public bool Update(Categorie model)
        {
            string sql = $@"UPDATE [Categories] SET CategorieName = @CategorieName, CategorieImage = @CategorieImage WHERE CategorieId = @CategorieId";
            this.dbContext.AddParameter("@CategorieName", model.CategorieName);
            this.dbContext.AddParameter("@CategorieImage", model.CategorieImage);
  
            return this.dbContext.ChangeDb(sql) > 0;
        }
    }
}
