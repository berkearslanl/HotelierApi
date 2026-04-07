using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.AppUserDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUsersController : ControllerBase
    {
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;

        public AppUsersController(IAppUserService AppUserService, IMapper mapper)
        {
            _appUserService = AppUserService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult AppUserList()
        {
            var values = _appUserService.TGetList();
            return Ok(_mapper.Map<List<ResultAppUserDto>>(values));
        }
        [HttpGet("GetUsersWithLocation")]
        public IActionResult GetUsersWithLocation()
        {
            var AppUsers = _mapper.Map<List<ResultAppUserDto>>(_appUserService.TUserListWithWorkLocation());
            return Ok(AppUsers);
        }
        [HttpPost]
        public IActionResult AddAppUser(CreateAppUserDto createAppUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<AppUser>(createAppUserDto);
            _appUserService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            // Önce mevcut kullanıcıyı DB'den çek (ConcurrencyStamp korunsun)
            var existingUser = _appUserService.TGetById(updateAppUserDto.Id);
            if (existingUser == null)
                return NotFound();

            existingUser.Name = updateAppUserDto.Name;
            existingUser.Surname = updateAppUserDto.Surname;
            existingUser.UserName = updateAppUserDto.UserName;
            existingUser.NormalizedUserName = updateAppUserDto.UserName?.ToUpper();
            existingUser.Email = updateAppUserDto.Email;
            existingUser.NormalizedEmail = updateAppUserDto.Email?.ToUpper();
            existingUser.City = updateAppUserDto.City;
            existingUser.Country = updateAppUserDto.Country;
            existingUser.Gender = updateAppUserDto.Gender;
            existingUser.WorkDepartment = updateAppUserDto.WorkDepartment;
            existingUser.WorkLocationId = updateAppUserDto.WorkLocationId;

            _appUserService.TUpdate(existingUser);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteAppUser(int id)
        {
            var value = _appUserService.TGetById(id);
            _appUserService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetAppUser(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _appUserService.TGetById(id);
            return Ok(_mapper.Map<GetAppUserByIdDto>(value));
        }
    }
}