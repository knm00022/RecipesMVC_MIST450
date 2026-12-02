using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace RecipesMVC_MIST450.Models
{
    public class Recipe
    {
        [Key]
        public int RecipeId { get; set; }
        [DisplayName("Recipe Name")]
        public string RecipeName { get; set; }

        [DisplayName("Description")]
        public string RecipeDescription { get; set; }

        public string Category { get; set; }

        [DisplayName("Cooking Method")]
        public string CookingMethod { get; set; }   // Oven, Stovetop, Grill, No-Cook

        [DisplayName("Prep Time (minutes)")]
        public int PrepTime { get; set; }

        [DataType(DataType.Date)]
        [DisplayName("Date Added")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime DateAdded { get; set; }

    }

}