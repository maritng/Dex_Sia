using Dex.api.Dto;
using Dex.api.Entities;
using Dex.api.Interfaces;
using Dex.api.Services;
using Microsoft.AspNetCore.Mvc;


namespace Dex.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController:ControllerBase
    {
        private readonly ICategoryServices _serviceCategoy;

        public CategoryController(ICategoryServices service) => _serviceCategoy = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAll()
       => Ok(await _serviceCategoy.GetAllAsync());


    }
}
