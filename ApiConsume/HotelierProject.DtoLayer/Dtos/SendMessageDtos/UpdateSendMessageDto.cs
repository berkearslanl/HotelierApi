using System;
using System.ComponentModel.DataAnnotations;

namespace HotelierProject.DtoLayer.Dtos.SendMessageDtos
{
    public class UpdateSendMessageDto
    {
        public int SendMessageId { get; set; }

        [Required(ErrorMessage = "Başlık giriniz!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Alıcı adını giriniz!")]
        public string ReceiverName { get; set; }

        [Required(ErrorMessage = "Alıcı e-postasını giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string ReceiverMail { get; set; }

        [Required(ErrorMessage = "Mesaj içeriği giriniz!")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Gönderici adını giriniz!")]
        public string SenderName { get; set; }

        [Required(ErrorMessage = "Gönderici e-postasını giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string SenderMail { get; set; }

        public DateTime Date { get; set; }
    }
}
