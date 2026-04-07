using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.StaffDtos
{
    public class UpdateStaffDto
    {
        public int StaffId { get; set; }

        [Required(ErrorMessage = "Personel adını giriniz!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Personel unvanını giriniz!")]
        public string Title { get; set; }
        public string ImageUrl { get; set; }

        public string SocialMedia1 { get; set; }
        public string SocialMedia2 { get; set; }
        public string SocialMedia3 { get; set; }
    }
}
