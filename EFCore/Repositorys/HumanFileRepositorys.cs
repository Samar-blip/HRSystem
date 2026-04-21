using Domain.Entity;
using Domain.Repository;
using SqlCore;
using SqlSugar;

namespace EFCore.Repositorys
{
    public class HumanFileRepositorys : IHumanFileRepository
    {
        private readonly SqlSugarUsersContext _context;

        public HumanFileRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public int Add(HumanFile entity)
        {
            return _context.sqlSugarClient.Insertable(entity).ExecuteCommand();
        }

        public int Update(HumanFile entity)
        {
            return _context.sqlSugarClient.Updateable(entity).ExecuteCommand();
        }

        public int Delete(short id)
        {
            return _context.sqlSugarClient.Deleteable<HumanFile>()
                .Where(x => x.Huf_id == id)
                .ExecuteCommand();
        }

        public HumanFile GetById(short id)
        {
            return _context.sqlSugarClient.Queryable<HumanFile>()
                .First(x => x.Huf_id == id);
        }

        public HumanFile GetByHumanId(string humanId)
        {
            return _context.sqlSugarClient.Queryable<HumanFile>()
                .First(x => x.Human_id == humanId);
        }

        public List<HumanFile> GetList(string keyword = "", short? checkStatus = null)
        {
            var query = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.Human_file_status == true);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Human_name.Contains(keyword) ||
                    x.Human_id.Contains(keyword) ||
                    x.Human_id_card.Contains(keyword));
            }

            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            return query.ToList();
        }
        public List<HumanFile> GetDeletedList(string keyword = "")
        {
            var query = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.Human_file_status == false);  // 只查询已删除的

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Human_name.Contains(keyword) ||
                    x.Human_id.Contains(keyword) ||
                    x.Human_id_card.Contains(keyword));
            }

            return query.ToList();
        }

        public int GetTotalCount(string keyword = "", short? checkStatus = null)
        {
            var query = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.Human_file_status == true);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Human_name.Contains(keyword) ||
                    x.Human_id.Contains(keyword) ||
                    x.Human_id_card.Contains(keyword));
            }

            if (checkStatus.HasValue)
            {
                query = query.Where(x => x.Check_status == checkStatus.Value);
            }

            return query.Count();
        }

        public int LogicDelete(short id, string deleter)
        {
            var entity = GetById(id);
            if (entity == null) return 0;

            entity.Human_file_status = false;
            entity.Delete_time = DateTime.Now;
            return _context.sqlSugarClient.Updateable(entity)
                .UpdateColumns(x => new { x.Human_file_status, x.Delete_time })
                .ExecuteCommand();
        }

        public int Recover(short id, string recoverer)
        {
            var entity = GetById(id);
            if (entity == null) return 0;

            entity.Human_file_status = true;
            entity.Recovery_time = DateTime.Now;
            return _context.sqlSugarClient.Updateable(entity)
                .UpdateColumns(x => new { x.Human_file_status, x.Recovery_time })
                .ExecuteCommand();
        }

        public int Check(short id, short status, string checker, string checkComment = "")
        {
            var entity = GetById(id);
            if (entity == null) return 0;

            entity.Check_status = status;
            entity.Checker = checker;
            entity.Check_time = DateTime.Now;
            return _context.sqlSugarClient.Updateable(entity)
                .UpdateColumns(x => new { x.Check_status, x.Checker, x.Check_time })
                .ExecuteCommand();
        }

        public string GenerateHumanId()
        {
            var today = DateTime.Now.ToString("yyyyMMdd");
            var maxId = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(x => x.Human_id.StartsWith(today))
                .Max(x => x.Human_id);

            if (string.IsNullOrEmpty(maxId))
            {
                return today + "0001";
            }

            var serial = int.Parse(maxId.Substring(8)) + 1;
            return today + serial.ToString().PadLeft(4, '0');
        }

        public bool IsHumanIdExists(string humanId)
        {
            return _context.sqlSugarClient.Queryable<HumanFile>()
                .Any(x => x.Human_id == humanId);
        }

        public FenYe<HumanFile> SelectInfo(
            string first_kind_name,
            string second_kind_name,
            string third_kind_name,
            DateTime? startDate,
            DateTime? endDate,
            int pageSize,
            int pageNum)
        {
            var dbQuery = _context.sqlSugarClient.Queryable<HumanFile>()
                .Where(t => t.Human_file_status == true);

            // 1. 一级机构
            if (!string.IsNullOrEmpty(first_kind_name))
            {
                dbQuery = dbQuery.Where(t => t.First_kind_name.Contains(first_kind_name));
            }

            // 2. 二级机构
            if (!string.IsNullOrEmpty(second_kind_name))
            {
                dbQuery = dbQuery.Where(t => t.Second_kind_name.Contains(second_kind_name));
            }

            // 3. 三级机构
            if (!string.IsNullOrEmpty(third_kind_name))
            {
                dbQuery = dbQuery.Where(t => t.Third_kind_name.Contains(third_kind_name));
            }

            // 4. 开始日期
            if (startDate.HasValue)
            {
                dbQuery = dbQuery.Where(t => t.Regist_time >= startDate.Value);
            }

            // 5. 结束日期
            if (endDate.HasValue)
            {
                var endDatePlus = endDate.Value.AddDays(1);
                dbQuery = dbQuery.Where(t => t.Regist_time < endDatePlus);
            }

            int total = dbQuery.Count();

            var list = dbQuery
                .OrderBy(t => t.Regist_time, OrderByType.Desc)
                .ToPageList(pageNum, pageSize);

            return new FenYe<HumanFile>
            {
                Total = total,
                Data = list
            };
        }
    }
}
