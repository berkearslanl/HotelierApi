namespace HotelierProject.DtoLayer.Dtos.AppUserDtos
{
    public class CreateAppUserDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string WorkDepartment { get; set; }
        public int WorkLocationId { get; set; }
        public string Country { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; }
    }
}
