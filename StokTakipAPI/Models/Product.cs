using System.ComponentModel.DataAnnotations;

namespace StokTakipAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı boş olamaz.")]   
        public string name { get; set; }
        [Range(0,int.MaxValue, ErrorMessage = "Fiyat sıfır veya negatif olamaz.")]
        public int StockQuantity { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Maliyet sıfır veya negatif olamaz.")]
        public decimal UnitPrice { get; set; }
    }
}
