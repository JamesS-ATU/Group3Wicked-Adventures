using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WickedAdventures.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Customer reference is required.")]
        [StringLength(254, ErrorMessage = "Customer reference cannot exceed 254 characters.")]
        [Display(Name = "Customer Reference")]
        public string? CustomerRef { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd@HH:mm}")]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Adventure Type")]
        [Required(ErrorMessage = "Adventure type is required.")]
        public string? AdventureType { get; set; }

        [Display(Name = "Price ")]
        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 100)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal Price { get; set; } = decimal.Zero;


    }
}