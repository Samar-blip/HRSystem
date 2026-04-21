using Domain.Entity;
using Domain.Repository;
using SqlCore;

namespace EFCore.Repositorys
{
    public class EngagemajorreleaseRepositorys : Iengage_major_releaseRepository
    {
        private readonly SqlSugarUsersContext _context;

        public EngagemajorreleaseRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public int Add(EngageMajorRelease majorRelease)
        {
            return _context.sqlSugarClient.Insertable(majorRelease)
                .ExecuteCommand();
        }

        public int Delete(EngageMajorRelease deleteDto)
        {
            return _context.sqlSugarClient.Deleteable<EngageMajorRelease>()
       .Where(e => e.Mre_id == deleteDto.Mre_id)
       .ExecuteCommand();
        }

        public List<EngageMajorRelease> Select()
        {
            return _context.sqlSugarClient.Queryable<EngageMajorRelease>()
                .ToList();
        }

        public List<EngageMajorRelease> Select(int id)
        {
            return _context.sqlSugarClient.Queryable<EngageMajorRelease>()
         .Where(e => e.Mre_id == id)
         .ToList();
        }

        public FenYe<EngageMajorRelease> SelectByPage(int pageIndex, int pageSize)
        {
            int total = 0;

            // 分页查询
            var data = _context.sqlSugarClient.Queryable<EngageMajorRelease>()
                .ToPageList(pageIndex, pageSize, ref total);

            // 返回分页结果
            return new FenYe<EngageMajorRelease>
            {
                Total = total,
                Data = data
            };
        }

        public int Update(EngageMajorRelease updateDto)
        {
            return _context.sqlSugarClient.Updateable(updateDto)
         .Where(e => e.Mre_id == updateDto.Mre_id)
         .ExecuteCommand();
        }
    }
}