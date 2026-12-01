using Microsoft.AspNetCore.Mvc;
using Orders.Core.Dtos;
using Orders.Infrastructure.Services.Resturants;

namespace Orders.API.Controllers
{
    public class ResturantsController : BaseController
    {
        private readonly IResturantsService _resturantService;
        public ResturantsController(IResturantsService resturantService)
        {
            _resturantService = resturantService;
        }

        [HttpGet]
        public ActionResult GetAll(string serachkey)
        {
            var resturantes = _resturantService.GetAll(serachkey);
            return Ok(GetResponse(resturantes));
        }

        [HttpGet]
        public IActionResult NearMe()
        {
            var resturant = _resturantService.NearMe(UserId);
            return Ok(GetResponse(resturant));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateResturantDto dto)
        {
            var savedId = _resturantService.Create(dto);
            return Ok(GetResponse(savedId));
        }
    }
}
