// EFCore/Repositorys/PositionRepositorys.cs
using Domain.Entity;
using Domain.Repository;
using SqlCore;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class PositionRepositorys : IPositionRepository
    {
        private readonly SqlSugarUsersContext _context;

        public PositionRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        // 返回类型改为 List<Position>
        public List<Position> GetAllPosition()
        {
            return _context.sqlSugarClient.Queryable<Position>()
                .Where(p => p.P_status == 1)
                .ToList();
        }

        public Position GetPositionById(int positionId)
        {
            return _context.sqlSugarClient.Queryable<Position>()
                .Where(p => p.P_id == positionId)
                .First();
        }

        public List<Position> GetPositionPageList(int page, int pageSize, string positionName, int? status, out int total)
        {
            var db = _context.sqlSugarClient;

            var queryable = db.Queryable<Position>();

            if (!string.IsNullOrEmpty(positionName))
            {
                queryable = queryable.Where(p => p.P_name.Contains(positionName));
            }

            if (status.HasValue && status.Value != -1)
            {
                queryable = queryable.Where(p => p.P_status == status.Value);
            }

            total = queryable.Count();

            var list = queryable
                .OrderBy(p => p.P_id)
                .ToPageList(page, pageSize);

            return list;
        }

        public bool CheckPositionNameExists(string positionName, int? excludeId = null)
        {
            var db = _context.sqlSugarClient;
            var query = db.Queryable<Position>().Where(p => p.P_name == positionName);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.P_id != excludeId.Value);
            }

            return query.Any();
        }

        public int AddPosition(Position position)
        {
            var db = _context.sqlSugarClient;
            var result = db.Insertable(position).ExecuteReturnIdentity(); 
            return result; 
        }

        public int UpdatePosition(Position position)
        {
            var db = _context.sqlSugarClient;
            var result = db.Updateable(position).ExecuteCommand();
            return result > 0 ? 1 : 0;
        }

        public int UpdatePositionStatus(int positionId, int status)
        {
            var db = _context.sqlSugarClient;
            var result = db.Updateable<Position>()
                .SetColumns(p => p.P_status == status)
                .Where(p => p.P_id == positionId)
                .ExecuteCommand();
            return result > 0 ? 1 : 0;
        }

        public int DeletePosition(int positionId)
        {
            var db = _context.sqlSugarClient;
            var result = db.Deleteable<Position>()
                .Where(p => p.P_id == positionId)
                .ExecuteCommand();
            return result > 0 ? 1 : 0;
        }

        public bool CheckPositionHasUsers(int positionId)
        {
            var db = _context.sqlSugarClient;
            return db.Queryable<Users>()
                .Where(u => u.P_id == positionId)
                .Any();
        }
    }
}