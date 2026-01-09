using System.ComponentModel.DataAnnotations;

namespace CinemaSeatBooking.Models
{
    public class UserInfo
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Telefon zorunludur.")]
        public string? Phone { get; set; }

        public string? ReferenceCode { get; set; }
    }
}
