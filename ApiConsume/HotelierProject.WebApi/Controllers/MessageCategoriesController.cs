using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.MessageCategoryDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageCategoriesController : ControllerBase
    {
        private readonly IMessageCategoryService _messageCategoryService;
        private readonly IMapper _mapper;

        public MessageCategoriesController(IMessageCategoryService MessageCategoryService, IMapper mapper)
        {
            _messageCategoryService = MessageCategoryService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult MessageCategoryList()
        {
            var values = _messageCategoryService.TGetList();
            return Ok(_mapper.Map<List<ResultMessageCategoryDto>>(values));
        }
        [HttpPost]
        public IActionResult AddMessageCategory(CreateMessageCategoryDto createMessageCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<MessageCategory>(createMessageCategoryDto);
            _messageCategoryService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateMessageCategory(UpdateMessageCategoryDto updateMessageCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<MessageCategory>(updateMessageCategoryDto);
            _messageCategoryService.TUpdate(values);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteMessageCategory(int id)
        {
            var value = _messageCategoryService.TGetById(id);
            _messageCategoryService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetMessageCategory(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _messageCategoryService.TGetById(id);
            return Ok(_mapper.Map<GetMessageCategoryByIdDto>(value));
        }
    }
}
