using AutoMapper;
using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DtoLayer.Dtos.WorkLocationDtos;
using HotelierProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkLocationsController : ControllerBase
    {
        private readonly IWorkLocationService _WorkLocationService;
        private readonly IMapper _mapper;

        public WorkLocationsController(IWorkLocationService WorkLocationService, IMapper mapper)
        {
            _WorkLocationService = WorkLocationService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult WorkLocationList()
        {
            var values = _WorkLocationService.TGetList();
            return Ok(_mapper.Map<List<ResultWorkLocationDto>>(values));
        }
        [HttpPost]
        public IActionResult AddWorkLocation(CreateWorkLocationDto createWorkLocationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<WorkLocation>(createWorkLocationDto);
            _WorkLocationService.TInsert(values);
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateWorkLocation(UpdateWorkLocationDto updateWorkLocationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var values = _mapper.Map<WorkLocation>(updateWorkLocationDto);
            _WorkLocationService.TUpdate(values);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteWorkLocation(int id)
        {
            var value = _WorkLocationService.TGetById(id);
            _WorkLocationService.TDelete(value);
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetWorkLocation(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var value = _WorkLocationService.TGetById(id);
            return Ok(_mapper.Map<GetWorkLocationByIdDto>(value));
        }
    }
}
