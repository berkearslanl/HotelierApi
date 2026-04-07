using System.ComponentModel.DataAnnotations;

namespace HotelierProject.WebUI.Dtos.RoomDtos
{
    public class UpdateRoomDto
    {
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Lütfen oda numarasını giriniz!")]
        public string RoomNumber { get; set; }

        [Required(ErrorMessage = "Lütfen oda görselini giriniz!")]
        public string RoomCoverImage { get; set; }

        [Required(ErrorMessage = "Lütfen fiyat bilgisi giriniz!")]
        public int Price { get; set; }

        [Required(ErrorMessage = "Lütfen oda başlığı giriniz!")]
        [StringLength(100, ErrorMessage = "Oda başlığı en fazla 100 karakter olmalıdır!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Lütfen yatak sayısını giriniz!")]
        public int BedCount { get; set; }

        [Required(ErrorMessage = "Lütfen banyo sayısını giriniz!")]
        public int BathCount { get; set; }

        public string Wifi { get; set; }

        [Required(ErrorMessage = "Lütfen bir açıklama giriniz!")]
        public string Description { get; set; }
    }
}
