using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using System.Linq;

namespace Application.UsersService
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IPositionPermissionRepository _positionPermissionRepository;
        private readonly IMapper mapper;

        public UsersService(IUsersRepository usersRepository,
                            IPositionPermissionRepository positionPermissionRepository,
                            IMapper mapper)
        {
            _usersRepository = usersRepository;
            _positionPermissionRepository = positionPermissionRepository;
            this.mapper = mapper;
        }

        public LoginResponseDto Login(UsersLoginDto users)
        {
            var user = _usersRepository.Login(mapper.Map<Users>(users));
            if (user == null)
            {
                return null;
            }

            var position = _usersRepository.GetPositionById(user.P_id);
            if (position == null || position.P_status != 1)
            {
                return null;
            }

            var permissions = _positionPermissionRepository.GetMenuTreeByPositionId(user.P_id);

            var response = new LoginResponseDto
            {
                U_id = user.U_id,
                U_name = user.U_name,
                U_true_name = user.U_true_name,
                P_id = user.P_id,
                P_name = position?.P_name,
                Permissions = permissions
            };

            return response;
        }

        public object GetUserList(int page, int pageSize)
        {
            return _usersRepository.GetUserList(page, pageSize);
        }

        public object GetUserById(int userId)
        {
            return _usersRepository.GetUserById(userId);
        }

        public int AddUser(UserAddDto userDto)
        {
            var user = new Users
            {
                U_name = userDto.U_name,
                U_true_name = userDto.U_true_name,
                U_password = userDto.U_password,
                P_id = userDto.P_id
            };

            return _usersRepository.AddUser(user);
        }
        public List<UsersSelectInfoDto> GetAllUsersForSelect()
        {
            var users = _usersRepository.GetAllUsers();
            return users.Select(u => new UsersSelectInfoDto
            {
                U_id = u.U_id,
                U_name = u.U_name,
                U_true_name = u.U_true_name
            }).ToList();
        }

        public int UpdateUser(UserUpdateDto userDto)
        {
            var user = new Users
            {
                U_id = userDto.U_id,
                U_name = userDto.U_name,
                U_true_name = userDto.U_true_name,
                P_id = userDto.P_id
            };

            if (!string.IsNullOrEmpty(userDto.U_password))
            {
                user.U_password = userDto.U_password;
            }

            return _usersRepository.UpdateUser(user);
        }

        public int DeleteUser(int userId)
        {
            return _usersRepository.DeleteUser(userId);
        }
    }
}