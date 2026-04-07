using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.SubscribeDtos
{
    public class CreateSubscribeDto
    {
        [Required(ErrorMessage = "E-posta adresinizi giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Mail { get; set; }
    }
}
