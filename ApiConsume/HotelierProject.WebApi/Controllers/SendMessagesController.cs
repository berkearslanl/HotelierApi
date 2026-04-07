using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.SendMessageDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMessagesController : ControllerBase
    {
        private readonly ISendMessageService _sendMessageService;
        private readonly IMapper _mapper;

        public SendMessagesController(ISendMessageService SendMessageService, IMapper mapper)
        {
            _sendMessageService = SendMessageService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult SendMessageList()
        {
            var values = _sendMessageService.TGetList();
            return Ok(_mapper.Map<List<ResultSendMessageDto>>(values));
        }
        [HttpPost]
        public IActionResult AddSendMessage(CreateSendMessageDto createSendMessageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<SendMessage>(createSendMessageDto);
            _sendMessageService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateSendMessage(UpdateSendMessageDto updateSendMessageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<SendMessage>(updateSendMessageDto);
            _sendMessageService.TUpdate(values);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteSendMessage(int id)
        {
            var value = _sendMessageService.TGetById(id);
            _sendMessageService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetSendMessage(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _sendMessageService.TGetById(id);
            return Ok(_mapper.Map<GetSendMessageByIdDto>(value));
        }
    }
}
