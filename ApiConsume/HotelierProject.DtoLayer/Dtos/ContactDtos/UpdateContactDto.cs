using System;
using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.ContactDtos
{
    public class UpdateContactDto
    {
        public int ContactId { get; set; }

        [Required(ErrorMessage = "Adınızı giriniz!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-posta adresinizi giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Konu giriniz!")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesajınızı giriniz!")]
        public string Content { get; set; }

        public DateTime Date { get; set; }
        public int MessageCategoryId { get; set; }
    }
}
