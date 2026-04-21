using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System.Linq;

namespace EFCore.Repositorys
{
    public class UsersRepositorys : IUsersRepository
    {
        private readonly SqlSugarUsersContext _context;

        public UsersRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }
        public List<Users> GetAllUsers()
        {
            return _context.sqlSugarClient.Queryable<Users>()
               .ToList();
        }
        public Users Login(Users users)
        {
            return _context.sqlSugarClient.Queryable<Users>()
                .LeftJoin<Position>((u, p) => u.P_id == p.P_id)
                .Where((u, p) => u.U_name == users.U_name && u.U_password == users.U_password)
                .Where((u, p) => p.P_status == 1)
                .Select((u, p) => u)
                .First();
        }

        public Position GetPositionById(int positionId)
        {
            return _context.sqlSugarClient.Queryable<Position>()
                .Where(p => p.P_id == positionId)
                .First();
        }

        public object GetUserList(int page, int pageSize)
        {
            var total = _context.sqlSugarClient.Queryable<Users>().Count();

            var list = _context.sqlSugarClient.Queryable<Users>()
                .LeftJoin<Position>((u, p) => u.P_id == p.P_id)
                .Select((u, p) => new
                {
                    u.U_id,
                    u.U_name,
                    u.U_true_name,
                    u.U_password,
                    u.P_id,
                    p_name = p.P_name,
                    p_status = p.P_status
                })
                .OrderBy(u => u.U_id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new { list = list, total = total };
        }

        public Users GetUserById(int userId)
        {
            return _context.sqlSugarClient.Queryable<Users>()
                .LeftJoin<Position>((u, p) => u.P_id == p.P_id)
                .Where(u => u.U_id == userId)
                .Select((u, p) => new Users
                {
                    U_id = u.U_id,
                    U_name = u.U_name,
                    U_true_name = u.U_true_name,
                    U_password = u.U_password,
                    P_id = u.P_id,
                    Position = p
                })
                .First();
        }

        public int AddUser(Users user)
        {
            // 检查用户名是否已存在
            var exist = _context.sqlSugarClient.Queryable<Users>()
                .Any(u => u.U_name == user.U_name);

            if (exist) return 0;

            // 检查职位是否存在且启用
            var position = _context.sqlSugarClient.Queryable<Position>()
                .First(p => p.P_id == user.P_id && p.P_status == 1);

            if (position == null) return -1;

            var result = _context.sqlSugarClient.Insertable(user).ExecuteCommand();
            return result > 0 ? 1 : -1;
        }

        public int UpdateUser(Users user)
        {
            // 检查用户名是否已被其他用户使用
            var exist = _context.sqlSugarClient.Queryable<Users>()
                .Any(u => u.U_name == user.U_name && u.U_id != user.U_id);

            if (exist) return 0;

            // 检查职位是否存在且启用
            var position = _context.sqlSugarClient.Queryable<Position>()
                .First(p => p.P_id == user.P_id && p.P_status == 1);

            if (position == null) return -1;

            // 构建更新数据
            var updateData = new Users
            {
                U_id = user.U_id,
                U_name = user.U_name,
                U_true_name = user.U_true_name,
                P_id = user.P_id
            };

            // 只有当密码不为空时才更新密码
            if (!string.IsNullOrEmpty(user.U_password))
            {
                updateData.U_password = user.U_password;
            }

            var result = _context.sqlSugarClient.Updateable(updateData)
                .IgnoreColumns(ignoreAllNullColumns: true)
                .WhereColumns(u => u.U_id)
                .ExecuteCommand();

            return result > 0 ? 1 : -1;
        }

        public int DeleteUser(int userId)
        {
            var result = _context.sqlSugarClient.Deleteable<Users>()
                .Where(u => u.U_id == userId)
                .ExecuteCommand();

            return result > 0 ? 1 : 0;
        }
    }
}