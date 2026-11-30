using DtoMeatDelivery.Models.Atribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DtoMeatDelivery
{
    public class Categorie
    {
        public int CategorieId { get; set; }

        [Required(ErrorMessage = "Field must be filled.")]
        public string CategorieName { get; set; }
        [Required(ErrorMessage = "Field must be filled.")]
        [ImgCheck(ErrorMessage = "Your Image is invalid.")]
        public string CategorieImage { get; set; }
        
    }
}
