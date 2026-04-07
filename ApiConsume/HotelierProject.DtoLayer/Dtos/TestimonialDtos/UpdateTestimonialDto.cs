using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.TestimonialDtos
{
    public class UpdateTestimonialDto
    {
        public int TestimonialId { get; set; }

        [Required(ErrorMessage = "Misafir adını giriniz!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Unvan giriniz!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Yorum içeriği giriniz!")]
        public string Description { get; set; }

        public string Image { get; set; }
    }
}
