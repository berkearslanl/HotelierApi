using FluentValidation;
using HotelierProject.WebUI.Dtos.GuestDtos;

namespace HotelierProject.WebUI.ValidationRules.GuestValidationRules
{
    public class CreateGuestValidator:AbstractValidator<CreateGuestDto>
    {
        public CreateGuestValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().WithMessage("İsim alanı boş geçilemez");
            RuleFor(x=>x.Surname).NotEmpty().WithMessage("Soyad alanı boş geçilemez");
            RuleFor(x=>x.City).NotEmpty().WithMessage("Şehir alanı boş geçilemez");
        }
    }
}
