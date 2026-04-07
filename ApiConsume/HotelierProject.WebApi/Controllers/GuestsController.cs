using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.GuestDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;
        private readonly IMapper _mapper;

        public GuestsController(IGuestService GuestService, IMapper mapper)
        {
            _guestService = GuestService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GuestList()
        {
            var values = _guestService.TGetList();
            return Ok(_mapper.Map<List<ResultGuestDto>>(values));
        }
        [HttpPost]
        public IActionResult AddGuest(CreateGuestDto createGuestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<Guest>(createGuestDto);
            _guestService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateGuest(UpdateGuestDto updateGuestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<Guest>(updateGuestDto);
            _guestService.TUpdate(values);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteGuest(int id)
        {
            var value = _guestService.TGetById(id);
            _guestService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetService(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _guestService.TGetById(id);
            return Ok(_mapper.Map<GetGuestByIdDto>(value));
        }
    }
}
