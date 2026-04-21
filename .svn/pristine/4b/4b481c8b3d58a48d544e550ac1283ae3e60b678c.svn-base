using Domain.Entity;
using Domain.Repository;
using SqlCore;
using SqlSugar;

namespace EFCore.Repositorys
{
    public class EngageInterviewRepositorys : IEngageInterviewResitory
    {
        private readonly SqlSugarUsersContext _context;
        public EngageInterviewRepositorys(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public int Add(EngageInterview engageInterview)
        {
            var result = _context.sqlSugarClient.Insertable(engageInterview).ExecuteCommand();
            return result;
        }

        public int Delete(EngageInterview interview)
        {
            var result = _context.sqlSugarClient.Deleteable<EngageInterview>()
        .Where(r => r.Ein_id == interview.Ein_id)
        .ExecuteCommand();

            return result;
        }

        public EngageInterview GetDetailById(short einId)
        {
            var result = _context.sqlSugarClient.Queryable<EngageInterview, EngageResume>(
                    (i, r) => new JoinQueryInfos(JoinType.Inner, i.Resume_id == r.Res_id))
                .Where((i, r) => i.Ein_id == einId)
                .Select((i, r) => new EngageInterview
                {
                    // Interview 表字段
                    Ein_id = i.Ein_id,
                    Human_name = i.Human_name,
                    Interview_amount = i.Interview_amount,
                    Human_major_kind_id = i.Human_major_kind_id,
                    Human_major_kind_name = i.Human_major_kind_name,
                    Human_major_id = i.Human_major_id,
                    Human_major_name = i.Human_major_name,
                    Image_degree = i.Image_degree,
                    Native_language_degree = i.Native_language_degree,
                    Foreign_language_degree = i.Foreign_language_degree,
                    Response_speed_degree = i.Response_speed_degree,
                    EQ_degree = i.EQ_degree,
                    IQ_degree = i.IQ_degree,
                    Multi_quality_degree = i.Multi_quality_degree,
                    Register = i.Register,
                    Checker = i.Checker,
                    Regist_time = i.Regist_time,
                    Check_time = i.Check_time,
                    Resume_id = i.Resume_id,
                    Result = i.Result,
                    Interview_comment = i.Interview_comment,
                    Check_comment = i.Check_comment,
                    Interview_status = i.Interview_status,
                    Check_status = i.Check_status,

                    // 导航属性 - Resume
                    Resume = r
                })
                .First();

            return result;
        }



        public List<EngageInterview> SelectNum(short Ein_id)
        {
            try
            {
                var result = _context.sqlSugarClient.Queryable<EngageInterview>()
                    .Where(r => r.Ein_id == Ein_id)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"查询面试记录失败: {ex.Message}");
            }
        }

        public FenYe<EngageInterview> SelectReviewStatus(short PassCheckStatus, int pageIndex, int pageSize)
        {
            int totalCount = 0;

            var list = _context.sqlSugarClient.Queryable<EngageInterview, EngageResume>(
                    (i, r) => new JoinQueryInfos(JoinType.Inner, i.Resume_id == r.Res_id))
                .Where((i, r) => r.Pass_check_status == PassCheckStatus)
                .OrderByDescending((i, r) => i.Regist_time)
                .Select((i, r) => new EngageInterview
                {
                    // Interview 表字段
                    Ein_id = i.Ein_id,
                    Human_name = i.Human_name,
                    Interview_amount = i.Interview_amount,
                    Human_major_kind_id = i.Human_major_kind_id,
                    Human_major_kind_name = i.Human_major_kind_name,
                    Human_major_id = i.Human_major_id,
                    Human_major_name = i.Human_major_name,
                    Image_degree = i.Image_degree,
                    Native_language_degree = i.Native_language_degree,
                    Foreign_language_degree = i.Foreign_language_degree,
                    Response_speed_degree = i.Response_speed_degree,
                    EQ_degree = i.EQ_degree,
                    IQ_degree = i.IQ_degree,
                    Multi_quality_degree = i.Multi_quality_degree,
                    Register = i.Register,
                    Checker = i.Checker,
                    Regist_time = i.Regist_time,
                    Check_time = i.Check_time,
                    Resume_id = i.Resume_id,
                    Result = i.Result,
                    Interview_comment = i.Interview_comment,
                    Check_comment = i.Check_comment,
                    Interview_status = i.Interview_status,
                    Check_status = i.Check_status,

                    // 导航属性 - Resume
                    Resume = r
                })
                .ToPageList(pageIndex, pageSize, ref totalCount);

            return new FenYe<EngageInterview>
            {
                Total = totalCount,  // 改成 Total
                Data = list          // 改成 Data
            };
        }
        public FenYe<EngageInterview> Selectstatus(short Interview_status, int pageIndex, int pageSize)
        {
            try
            {
                var query = _context.sqlSugarClient.Queryable<EngageInterview>()
                    .Where(r => r.Check_status == 0)
                    .Where(r => Interview_status == 1);

                int total = query.Count();

                var list = query
                    .OrderByDescending(r => r.Regist_time)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new FenYe<EngageInterview>
                {
                    Total = total,
                    Data = list
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"查询待筛选面试记录失败: {ex.Message}");
            }

        }


        /// <summary>
        /// 获取录用申请列表（返回带导航属性的实体类）
        /// </summary>
        public FenYe<EngageInterview> SelectStatusInfo(short Check_status, int pageIndex, int pageSize)
        {
            try
            {
                // 使用 Includes 自动关联简历表
                var query = _context.sqlSugarClient.Queryable<EngageInterview>()
                    .Includes(i => i.Resume)  // 自动关联简历表
                    .Where(i => i.Check_status == Check_status);

                int total = query.Count();

                var list = query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new FenYe<EngageInterview>
                {
                    Data = list,
                    Total = total
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"查询录用申请列表失败: {ex.Message}");
            }
        }

        public int Update(EngageInterview engageInterview)
        {
            var result = _context.sqlSugarClient.Updateable<EngageInterview>()
                         .SetColumns(r => new EngageInterview
                         {
                             Check_status = engageInterview.Check_status,
                             Checker = engageInterview.Checker,
                             Check_time = engageInterview.Check_time,
                             Check_comment = engageInterview.Check_comment
                         })
                         .Where(r => r.Ein_id == engageInterview.Ein_id)
                         .ExecuteCommand();

            return result;
        }

        public int UpdateStatus(EngageInterview engageInterview)
        {
            return _context.sqlSugarClient.Updateable<EngageInterview>()
      .SetColumns(r => new EngageInterview
      {
          Check_status = engageInterview.Check_status,

          Check_comment = engageInterview.Check_comment
      })
      .Where(r => r.Ein_id == engageInterview.Ein_id)
      .ExecuteCommand();
        }
    }
}