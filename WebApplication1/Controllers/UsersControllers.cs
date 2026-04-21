using Application.UsersService;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class UsersControllers : Controller
    {
        public readonly IUsersService usersService;

        public UsersControllers(IUsersService usersRepository)
        {
            this.usersService = usersRepository;
        }

        [HttpPost]
        public LoginResponseDto Login(UsersLoginDto users)
        {
            return usersService.Login(users);
        }

        [HttpPost]
        public object GetUserList(int page = 1, int pageSize = 10)
        {
            return usersService.GetUserList(page, pageSize);
        }
        [HttpGet]
        public List<UsersSelectInfoDto> GetAllUsersForSelect()
        {
            return usersService.GetAllUsersForSelect();
        }
        [HttpPost]
        public object GetUserById(int userId)
        {
            return usersService.GetUserById(userId);
        }

        [HttpPut]
        public int AddUser([FromBody] UserAddDto userDto)
        {
            return usersService.AddUser(userDto);
        }

        [HttpPut]
        public int UpdateUser([FromBody] UserUpdateDto userDto)
        {
            return usersService.UpdateUser(userDto);
        }

        [HttpPost]
        public int DeleteUser(int userId)
        {
            return usersService.DeleteUser(userId);
        }

    }
}
