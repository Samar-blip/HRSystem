using Domain.Entity;
using Domain.Repository;
using SqlCore;
using SqlSugar;

namespace EFCore.Repositorys
{
    public class EngageResumeRepositorys : IEngageresumeRepository
    {
        private readonly SqlSugarUsersContext _context;

        public EngageResumeRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public int Add(EngageResume resume)
        {
            return _context.sqlSugarClient.Insertable(resume)
                .ExecuteCommand();
        }





        public EngageResume GetById(short id)
        {
            return _context.sqlSugarClient.Queryable<EngageResume>()
                .First(r => r.Res_id == id);
        }



        public int AddResume(EngageResume resultDto)
        {
            try
            {
                // 开启事务
                _context.sqlSugarClient.Ado.BeginTran();

                // 1. 检查身份证是否存在
                var exists = _context.sqlSugarClient.Queryable<EngageResume>()
                    .Any(r => r.Human_idcard == resultDto.Human_idcard);

                if (exists)
                {
                    _context.sqlSugarClient.Ado.RollbackTran();
                    return 0; // 返回0表示已存在
                }

                // 2. 添加简历
                var result = _context.sqlSugarClient.Insertable(resultDto)
                    .ExecuteCommand();

                // 3. 提交事务
                _context.sqlSugarClient.Ado.CommitTran();

                return result;
            }
            catch (Exception)
            {
                _context.sqlSugarClient.Ado.RollbackTran();
                throw;
            }
        }

        public FenYe<EngageResume> Select(EngageResume selectConditionDto, int page = 1, int pageSize = 10)
        {
            var fenye = new FenYe<EngageResume>();

            try
            {
                var query = _context.sqlSugarClient.Queryable<EngageResume>();

                // 使用查询条件
                if (!string.IsNullOrEmpty(selectConditionDto.Human_major_kind_name))
                {
                    query = query.Where(r => r.Human_major_kind_name == selectConditionDto.Human_major_kind_name);
                }

                if (!string.IsNullOrEmpty(selectConditionDto.Human_major_name))
                {
                    query = query.Where(r => r.Human_major_name == selectConditionDto.Human_major_name);
                }

                if (!string.IsNullOrEmpty(selectConditionDto.Human_name))
                {
                    query = query.Where(r => r.Human_name.Contains(selectConditionDto.Human_name));
                }

                if (selectConditionDto.Regist_time.HasValue)
                {
                    query = query.Where(r => r.Regist_time >= selectConditionDto.Regist_time.Value);
                }

                // 分页查询实体
                fenye.Total = query.Count();
                fenye.Data = query.OrderBy(r => r.Regist_time, SqlSugar.OrderByType.Desc)
                                  .ToPageList(page, pageSize);

                return fenye;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询失败: {ex.Message}");
                fenye.Total = 0;
                fenye.Data = new List<EngageResume>();
                return fenye;
            }
        }

        public List<EngageResume> SelectId(short Res_id)
        {
            var result = _context.sqlSugarClient.Queryable<EngageResume>()
        .Where(r => r.Res_id == Res_id)
        .First();

            return new List<EngageResume> { result };
        }

        public int UpdateCheckStatus(EngageResume engageResume)
        {
            try
            {
                var result = _context.sqlSugarClient.Updateable<EngageResume>()
                    .SetColumns(r => new EngageResume
                    {
                        Check_status = engageResume.Check_status,
                        Pass_checker = engageResume.Pass_checker,
                        Pass_check_time = engageResume.Pass_check_time,
                        Recomandation = engageResume.Recomandation
                    })
                    .Where(r => r.Res_id == engageResume.Res_id)
                    .ExecuteCommand();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"更新复核状态失败: {ex.Message}");
            }
        }

        public int UpdateResume(short Res_id, EngageResume engageResume)
        {
            engageResume.Res_id = Res_id;

            // 使用SqlSugar更新整个实体
            var result = _context.sqlSugarClient.Updateable(engageResume)
                .Where(r => r.Res_id == Res_id)
                .ExecuteCommand();

            return result;
        }

        public FenYe<EngageResume> SelectCheck(int page = 1, int size = 1)
        {
            var fenye = new FenYe<EngageResume>();

            try
            {
                var query = _context.sqlSugarClient.Queryable<EngageResume>()
                    .Where(r => r.Check_status == 2);  // 只查询复核通过的


                // 分页查询
                fenye.Total = query.Count();
                fenye.Data = query.OrderBy(r => r.Regist_time, SqlSugar.OrderByType.Desc)
                                  .ToPageList(page, size);

                return fenye;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询失败: {ex.Message}");
                fenye.Total = 0;
                fenye.Data = new List<EngageResume>();
                return fenye;
            }
        }

        public List<EngageResume> SelectName(string human_name)
        {
            var result = _context.sqlSugarClient.Queryable<EngageResume>()
       .Where(r => r.Human_name == human_name)
       .First();

            return new List<EngageResume> { result };
        }

        public int UpdatePassStatus(EngageResume engageResume)
        {
            return _context.sqlSugarClient.Updateable<EngageResume>()
         .SetColumns(r => new EngageResume
         {
             Pass_check_status = engageResume.Pass_check_status,
             Pass_checkComment = engageResume.Pass_passComment,
         })
         .Where(r => r.Res_id == engageResume.Res_id)
         .ExecuteCommand();
        }

  
    }
    }


