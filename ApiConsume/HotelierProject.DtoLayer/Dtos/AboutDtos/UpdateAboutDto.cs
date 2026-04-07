using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.AboutDtos
{
    public class UpdateAboutDto
    {
        public int AboutId { get; set; }

        [Required(ErrorMessage = "1. başlığı giriniz!")]
        public string Title1 { get; set; }

        [Required(ErrorMessage = "2. başlığı giriniz!")]
        public string Title2 { get; set; }

        [Required(ErrorMessage = "İçerik giriniz!")]
        public string Content { get; set; }

        public int RoomCount { get; set; }
        public int StaffCount { get; set; }
        public int CustomerCount { get; set; }
    }
}
