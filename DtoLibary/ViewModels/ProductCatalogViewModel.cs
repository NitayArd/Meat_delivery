using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DtoMeatDelivery
{
    public class ProductCatalogViewModel
    {
        public List<Product> Products { get; set; }
        public List<Categorie> Categories { get; set; }

        public int currentCatgoryId { get; set; }   
        public int page { get; set; }
        public int productsPerPage { get; set; }
        public int PagesCount { get; set; }
    }
}
