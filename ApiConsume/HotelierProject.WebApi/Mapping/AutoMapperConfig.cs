using AutoMapper;
using HotelierProject.DtoLayer.Dtos.AboutDtos;
using HotelierProject.DtoLayer.Dtos.BookingDtos;
using HotelierProject.DtoLayer.Dtos.ContactDtos;
using HotelierProject.DtoLayer.Dtos.GuestDtos;
using HotelierProject.DtoLayer.Dtos.RoomDtos;
using HotelierProject.DtoLayer.Dtos.ServiceDtos;
using HotelierProject.DtoLayer.Dtos.StaffDtos;
using HotelierProject.DtoLayer.Dtos.SubscribeDtos;
using HotelierProject.DtoLayer.Dtos.AppUserDtos;
using HotelierProject.DtoLayer.Dtos.MessageCategoryDtos;
using HotelierProject.DtoLayer.Dtos.WorkLocationDtos;
using HotelierProject.DtoLayer.Dtos.SendMessageDtos;
using HotelierProject.DtoLayer.Dtos.TestimonialDtos;
using HotelierProject.EntityLayer.Concrete;

namespace HotelierProject.WebApi.Mapping
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<ResultRoomDto, Room>().ReverseMap();
            CreateMap<UpdateRoomDto, Room>().ReverseMap();
            CreateMap<CreateRoomDto, Room>().ReverseMap();
            CreateMap<GetRoomByIdDto, Room>().ReverseMap();

            CreateMap<ResultServiceDto, Service>().ReverseMap();
            CreateMap<UpdateServiceDto, Service>().ReverseMap();
            CreateMap<CreateServiceDto, Service>().ReverseMap();
            CreateMap<GetServiceByIdDto, Service>().ReverseMap();

            CreateMap<ResultTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<UpdateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<CreateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<GetTestimonialByIdDto, Testimonial>().ReverseMap();

            CreateMap<ResultSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<UpdateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<CreateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<GetSubscribeByIdDto, Subscribe>().ReverseMap();

            CreateMap<ResultStaffDto, Staff>().ReverseMap();
            CreateMap<UpdateStaffDto, Staff>().ReverseMap();
            CreateMap<CreateStaffDto, Staff>().ReverseMap();
            CreateMap<GetStaffByIdDto, Staff>().ReverseMap();

            CreateMap<ResultAboutDto, About>().ReverseMap();
            CreateMap<UpdateAboutDto, About>().ReverseMap();
            CreateMap<CreateAboutDto, About>().ReverseMap();
            CreateMap<GetAboutByIdDto, About>().ReverseMap();

            CreateMap<ResultBookingDto, Booking>().ReverseMap();
            CreateMap<UpdateBookingDto, Booking>().ReverseMap();
            CreateMap<CreateBookingDto, Booking>().ReverseMap();
            CreateMap<GetBookingByIdDto, Booking>().ReverseMap();

            CreateMap<ResultGuestDto, Guest>().ReverseMap();
            CreateMap<UpdateGuestDto, Guest>().ReverseMap();
            CreateMap<CreateGuestDto, Guest>().ReverseMap();
            CreateMap<GetGuestByIdDto, Guest>().ReverseMap();

            CreateMap<ResultContactDto, Contact>().ReverseMap();
            CreateMap<UpdateContactDto, Contact>().ReverseMap();
            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<GetContactByIdDto, Contact>().ReverseMap();

            CreateMap<ResultSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<UpdateSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<CreateSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<GetSendMessageByIdDto, SendMessage>().ReverseMap();

            CreateMap<ResultMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<UpdateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<CreateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<GetMessageCategoryByIdDto, MessageCategory>().ReverseMap();

            CreateMap<ResultWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<CreateWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<UpdateWorkLocationDto, WorkLocation>().ReverseMap();
            CreateMap<GetWorkLocationByIdDto, WorkLocation>().ReverseMap();

            CreateMap<AppUser, ResultAppUserDto>()
                .ForMember(dest => dest.WorkLocationName,
                           opt => opt.MapFrom(src => src.WorkLocation != null ? src.WorkLocation.WorkLocationName : null))
                .ForMember(dest => dest.WorkLocationCity,
                            opt => opt.MapFrom(src => src.WorkLocation != null ? src.WorkLocation.WorkLocationCity : null))
                .ReverseMap();
            CreateMap<CreateAppUserDto, AppUser>().ReverseMap();
            CreateMap<UpdateAppUserDto, AppUser>().ReverseMap();
            CreateMap<GetAppUserByIdDto, AppUser>().ReverseMap();
        }
    }
}
