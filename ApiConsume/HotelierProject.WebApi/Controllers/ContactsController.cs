using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.ContactDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;
        private readonly IMapper _mapper;

        public ContactsController(IContactService ContactService, IMapper mapper)
        {
            _contactService = ContactService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult ContactList()
        {
            var values = _contactService.TGetList();
            return Ok(_mapper.Map<List<ResultContactDto>>(values));
        }
        [HttpPost]
        public IActionResult AddContact(CreateContactDto createContactDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            createContactDto.Date = Convert.ToDateTime(DateTime.Now.ToString());
            var values = _mapper.Map<Contact>(createContactDto);
            _contactService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateContact(UpdateContactDto updateContactDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<Contact>(updateContactDto);
            _contactService.TUpdate(values);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteContact(int id)
        {
            var value = _contactService.TGetById(id);
            _contactService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetContact(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _contactService.TGetById(id);
            return Ok(_mapper.Map<GetContactByIdDto>(value));
        }
        [HttpGet("Last3Messages")]
        public IActionResult Last3Messages()
        {
            var values = _contactService.Last3Messages();
            return Ok(_mapper.Map<List<ResultContactDto>>(values));
        }
    }
}
