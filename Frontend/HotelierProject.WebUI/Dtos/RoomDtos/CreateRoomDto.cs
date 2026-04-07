using System.ComponentModel.DataAnnotations;

namespace HotelierProject.WebUI.Dtos.RoomDtos
{
    public class CreateRoomDto
    {
        [Required(ErrorMessage = "Lütfen oda numarasını giriniz!")]
        public string RoomNumber { get; set; }

        public string RoomCoverImage { get; set; }

        [Required(ErrorMessage = "Lütfen fiyat bilgisi giriniz!")]
        public int Price { get; set; }

        [Required(ErrorMessage = "Lütfen oda başlığı giriniz!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Lütfen yatak sayısını giriniz!")]
        public int BedCount { get; set; }

        [Required(ErrorMessage = "Lütfen banyo sayısını giriniz!")]
        public int BathCount { get; set; }

        public string Wifi { get; set; }
        public string Description { get; set; }
    }
}
