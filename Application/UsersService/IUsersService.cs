using Domain.Entity;

namespace Application.UsersService
{
    public interface IUsersService
    {
        // 登录
        LoginResponseDto Login(UsersLoginDto users);

        // 获取用户列表
        object GetUserList(int page, int pageSize);

        // 根据ID获取用户
        object GetUserById(int userId);

        // 添加用户（使用 DTO）
        int AddUser(UserAddDto userDto);

        // 更新用户（使用 DTO）
        int UpdateUser(UserUpdateDto userDto);

        // 删除用户
        int DeleteUser(int userId);  // 获取所有用户（用于下拉框）
        List<UsersSelectInfoDto> GetAllUsersForSelect();
    }
}