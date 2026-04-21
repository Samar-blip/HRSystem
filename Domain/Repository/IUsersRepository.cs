using Domain.Entity;

namespace Domain.Repository
{
    public interface IUsersRepository
    {
        // 登录
        Users Login(Users users);

        // 根据职位ID获取职位信息
        Position GetPositionById(int positionId);

        // 获取用户列表
        object GetUserList(int page, int pageSize);

        // 根据ID获取用户
        Users GetUserById(int userId);

        // 添加用户
        int AddUser(Users user);

        // 更新用户
        int UpdateUser(Users user);

        // 删除用户
        int DeleteUser(int userId);
        List<Users> GetAllUsers();
    }
}