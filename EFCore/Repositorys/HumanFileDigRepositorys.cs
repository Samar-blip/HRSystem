using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Repositorys
{
    public class HumanFileDigRepositorys : IHumanFileDigRepository  // 类名要匹配
    {
        private readonly SqlSugarUsersContext _context;

        public HumanFileDigRepositorys(SqlSugarUsersContext context)  // 构造函数名要匹配
        {
            _context = context;
        }

        public int Add(HumanFileDig entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        public List<HumanFileDig> GetList(string humanId)
        {
            return _context.sqlSugarClient.Queryable<HumanFileDig>()
                .Where(x => x.Human_id == humanId)
                .OrderBy(x => x.Hfd_id)  // 改为按主键排序
                .ToList();
        }

        public FenYe<HumanFileDig> GetPageList(int page, int size, string humanId)
        {
            var query = _context.sqlSugarClient.Queryable<HumanFileDig>()
                .Where(x => x.Human_id == humanId)
                .OrderBy(x => x.Hfd_id);

            int total = 0;
            var list = query.ToPageList(page, size, ref total);

            return new FenYe<HumanFileDig>
            {
                Total = total,
                Data = list
            };
        }
    }
}