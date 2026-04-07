using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.GuestDtos
{
    public class UpdateGuestDto
    {
        public int GuestId { get; set; }

        [Required(ErrorMessage = "Misafir adını giriniz!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Misafir soyadını giriniz!")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Şehir giriniz!")]
        public string City { get; set; }
    }
}
