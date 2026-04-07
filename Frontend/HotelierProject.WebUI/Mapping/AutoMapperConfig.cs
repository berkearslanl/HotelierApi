using AutoMapper;
using HotelierProject.EntityLayer.Concrete;
using HotelierProject.WebUI.Dtos.AboutDtos;
using HotelierProject.WebUI.Dtos.BookingDtos;
using HotelierProject.WebUI.Dtos.ContactDtos;
using HotelierProject.WebUI.Dtos.GuestDtos;
using HotelierProject.WebUI.Dtos.LoginDtos;
using HotelierProject.WebUI.Dtos.RegisterDtos;
using HotelierProject.WebUI.Dtos.RoomDtos;
using HotelierProject.WebUI.Dtos.ServiceDtos;
using HotelierProject.WebUI.Dtos.StaffDtos;
using HotelierProject.WebUI.Dtos.AppUserDtos;
using HotelierProject.WebUI.Dtos.MessageCategoryDtos;
using HotelierProject.WebUI.Dtos.WorkLocationDtos;
using HotelierProject.WebUI.Dtos.SendMessageDtos;
using HotelierProject.WebUI.Dtos.SubscribeDtos;
using HotelierProject.WebUI.Dtos.TestimonialDtos;

namespace HotelierProject.WebUI.Mapping
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<ResultServiceDto, Service>().ReverseMap();
            CreateMap<CreateServiceDto, Service>().ReverseMap();
            CreateMap<UpdateServiceDto, Service>().ReverseMap();
            CreateMap<GetServiceByIdDto, Service>().ReverseMap();

            CreateMap<ResultRoomDto, Room>().ReverseMap();
            CreateMap<CreateRoomDto, Room>().ReverseMap();
            CreateMap<UpdateRoomDto, Room>().ReverseMap();
            CreateMap<GetRoomByIdDto, Room>().ReverseMap();

            CreateMap<ResultStaffDto, Staff>().ReverseMap();
            CreateMap<CreateStaffDto, Staff>().ReverseMap();
            CreateMap<UpdateStaffDto, Staff>().ReverseMap();
            CreateMap<GetStaffByIdDto, Staff>().ReverseMap();

            CreateMap<ResultTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<CreateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<UpdateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<GetTestimonialByIdDto, Testimonial>().ReverseMap();

            CreateMap<CreateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<ResultSubscribeDto, Subscribe>().ReverseMap();

            CreateMap<ResultAboutDto, About>().ReverseMap();
            CreateMap<CreateAboutDto, About>().ReverseMap();
            CreateMap<UpdateAboutDto, About>().ReverseMap();
            CreateMap<GetAboutByIdDto, About>().ReverseMap();

            CreateMap<ResultBookingDto, Booking>().ReverseMap();
            CreateMap<CreateBookingDto, Booking>().ReverseMap();
            CreateMap<UpdateBookingDto, Booking>().ReverseMap();
            CreateMap<GetBookingByIdDto, Booking>().ReverseMap();

            CreateMap<ResultGuestDto, Guest>().ReverseMap();
            CreateMap<CreateGuestDto, Guest>().ReverseMap();
            CreateMap<UpdateGuestDto, Guest>().ReverseMap();
            CreateMap<GetGuestByIdDto, Guest>().ReverseMap();

            CreateMap<ResultContactDto, Contact>().ReverseMap();
            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<UpdateContactDto, Contact>().ReverseMap();
            CreateMap<GetContactByIdDto, Contact>().ReverseMap();

            CreateMap<ResultSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<CreateSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<UpdateSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<GetSendMessageByIdDto, SendMessage>().ReverseMap();

            CreateMap<ResultMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<CreateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<UpdateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<GetMessageCategoryByIdDto, MessageCategory>().ReverseMap();

            CreateMap<ResultWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<CreateWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<UpdateWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<GetWorkLocationByIdDto, WorkLocation>().ReverseMap();

            CreateMap<CreateNewUserDto, AppUser>().ReverseMap();
            CreateMap<LoginUserDto, AppUser>().ReverseMap();
            CreateMap<ResultAppUserDto, AppUser>().ReverseMap();
            CreateMap<UpdateAppUserDto, AppUser>().ReverseMap();
            CreateMap<GetAppUserByIdDto, AppUser>().ReverseMap();
        }
    }
}
