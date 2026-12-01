using Microsoft.AspNetCore.Mvc;
using Orders.Core.Dtos;
using Orders.Core.ViewModels;
using Orders.Infrastructure.Services.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Orders.API.Controllers
{
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(string serachkey)
        {
            var users = await _userService.GetAll(serachkey);
            return Ok(GetResponse(users));
        }

        [HttpGet]
        public async Task<IActionResult> Get(string id)
        {
            var user = await _userService.Get(id);
            return Ok(GetResponse(user));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var savedId = await _userService.Create(dto);
            return Ok(GetResponse(savedId));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUserDto dto)
        {
            var savedId = await _userService.Update(dto);
            return Ok(GetResponse(savedId));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string id)
        {
            var deletedId = await _userService.Delete(id);
            return Ok(GetResponse(deletedId));
        }
    }
}