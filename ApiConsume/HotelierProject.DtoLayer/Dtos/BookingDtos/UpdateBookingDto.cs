using System;
using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.BookingDtos
{
    public class UpdateBookingDto
    {
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Adınızı giriniz!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-posta adresinizi giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Giriş tarihini giriniz!")]
        public DateTime CheckIn { get; set; }

        [Required(ErrorMessage = "Çıkış tarihini giriniz!")]
        public DateTime CheckOut { get; set; }

        [Required(ErrorMessage = "Yetişkin sayısını giriniz!")]
        public string AdultCount { get; set; }

        [Required(ErrorMessage = "Çocuk sayısını giriniz!")]
        public string ChildCount { get; set; }

        [Required(ErrorMessage = "Oda sayısını giriniz!")]
        public string RoomCount { get; set; }

        public string? SpecialRequest { get; set; }

        //public string Description { get; set; }

        public string Status { get; set; }
    }
}
