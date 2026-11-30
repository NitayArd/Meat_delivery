using DtoMeatDelivery;
using System.Data;
namespace MeatDeliveryWebService

{
    public class CategoriesCreator : IModelCreator<Categorie>
    {
        public Categorie CreateModel(IDataReader dataReader)
        {
            Categorie categorie = new Categorie()
            {
                CategorieId = Convert.ToInt16(dataReader["CategoriesId"]),
                CategorieName = dataReader["CategoriesName"].ToString(),
                CategorieImage = dataReader["CategorieImage"].ToString()
            };
            return categorie;
        }

        
    }
}
