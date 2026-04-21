using Domain.Entity;
using Domain.Repository;
using SqlCore;
using SqlSugar;

namespace EFCore.Repositorys
{
    public class MajorChangeRepositorys : IMajorChangeRepository
    {

        public readonly SqlSugarUsersContext sqlSugarUsersContext;
        public MajorChangeRepositorys(SqlSugarUsersContext sqlSugarUsersContext)
        {
            this.sqlSugarUsersContext = sqlSugarUsersContext;
        }

        public int Add(MajorChange majorChange)
        {
            majorChange.Check_status = 0;
            majorChange.Regist_time = DateTime.Now;

            // 同步插入
            return sqlSugarUsersContext.sqlSugarClient.Insertable(majorChange).ExecuteCommand();
        }

        public MajorChange GetById(int id)
        {
            return sqlSugarUsersContext.sqlSugarClient.Queryable<MajorChange>()
       .Where(m => m.Mch_id == id)
       .First();
        }

        public FenYe<MajorChange> Query(
         string newFirstKindId, string newFirstKindName,
         string newSecondKindId, string newSecondKindName,
         string newThirdKindId, string newThirdKindName,
         string newMajorKindId, string newMajorKindName,
         string newMajorId, string newMajorName,
         DateTime? startDate, DateTime? endDate,
         int pageNum, int pageSize)
        {
            var total = 0;

            var list = sqlSugarUsersContext.sqlSugarClient.Queryable<MajorChange>()
                // 一级机构 → 查调动后的新机构
                .WhereIF(!string.IsNullOrEmpty(newFirstKindId),
                    m => m.New_first_kind_id == newFirstKindId)
                .WhereIF(!string.IsNullOrEmpty(newFirstKindName),
                    m => m.New_first_kind_name == newFirstKindName)
                // 二级机构 → 查调动后的新机构
                .WhereIF(!string.IsNullOrEmpty(newSecondKindId),
                    m => m.New_second_kind_id == newSecondKindId)
                .WhereIF(!string.IsNullOrEmpty(newSecondKindName),
                    m => m.New_second_kind_name == newSecondKindName)
                // 三级机构 → 查调动后的新机构
                .WhereIF(!string.IsNullOrEmpty(newThirdKindId),
                    m => m.New_third_kind_id == newThirdKindId)
                .WhereIF(!string.IsNullOrEmpty(newThirdKindName),
                    m => m.New_third_kind_name == newThirdKindName)
                // 职位分类 → 查调动后的新职位分类
                .WhereIF(!string.IsNullOrEmpty(newMajorKindId),
                    m => m.New_major_kind_id == newMajorKindId)
                .WhereIF(!string.IsNullOrEmpty(newMajorKindName),
                    m => m.New_major_kind_name == newMajorKindName)
                // 职位 → 查调动后的新职位
                .WhereIF(!string.IsNullOrEmpty(newMajorId),
                    m => m.New_major_id == newMajorId)
                .WhereIF(!string.IsNullOrEmpty(newMajorName),
                    m => m.New_major_name == newMajorName)
                // 日期范围（登记时间）
                .WhereIF(startDate.HasValue,
                    m => m.Regist_time >= startDate.Value)
                .WhereIF(endDate.HasValue,
                    m => m.Regist_time <= endDate.Value.AddDays(1).AddSeconds(-1))
                // 只查询已审核通过的调动记录
                .Where(m => m.Check_status == 1)
                // 排序分页
                .OrderBy(m => m.Regist_time, OrderByType.Desc)
                .ToPageList(pageNum, pageSize, ref total);

            return new FenYe<MajorChange> { Total = total, Data = list };
        }
        public FenYe<MajorChange> SelectAll(int PageSize, int PageNum, short check_status)
        {
            var total = 0;
            var list = sqlSugarUsersContext.sqlSugarClient.Queryable<MajorChange>()
                .Where(m => m.Check_status == check_status)
                .OrderBy(m => m.Regist_time, OrderByType.Desc)
                .ToPageList(PageNum, PageSize, ref total);

            return new FenYe<MajorChange> { Total = total, Data = list };
        }

        public int Update(MajorChange updateDto)
        {
            return sqlSugarUsersContext.sqlSugarClient.Ado.UseTran(() =>
            {
                // 1. 更新调动申请表
                sqlSugarUsersContext.sqlSugarClient.Updateable<MajorChange>()
                    .SetColumns(it => new MajorChange
                    {
                        Check_status = updateDto.Check_status,
                        Check_reason = updateDto.Check_reason,
                        Checker = updateDto.Checker,
                        Check_time = updateDto.Check_time ?? DateTime.Now
                    })
                    .Where(it => it.Mch_id == updateDto.Mch_id)
                    .ExecuteCommand();

                // 2. 审核通过时更新人力资源档案表
                if (updateDto.Check_status == 1)
                {
                    // 查询调动申请信息
                    var majorChange = sqlSugarUsersContext.sqlSugarClient.Queryable<MajorChange>()
                        .Where(m => m.Mch_id == updateDto.Mch_id)
                        .First();

                    if (majorChange != null)
                    {
                        // 查询当前人力资源档案中的调动次数
                        var currentAmount = sqlSugarUsersContext.sqlSugarClient.Queryable<HumanFile>()
                            .Where(h => h.Human_id == majorChange.Human_id)
                            .Select(h => h.Major_change_amount)
                            .First();

                        // 更新人力资源档案表
                        sqlSugarUsersContext.sqlSugarClient.Updateable<HumanFile>()
                            .SetColumns(it => new HumanFile
                            {
                                // 机构信息
                                First_kind_id = majorChange.New_first_kind_id,
                                First_kind_name = majorChange.New_first_kind_name,
                                Second_kind_id = majorChange.New_second_kind_id,
                                Second_kind_name = majorChange.New_second_kind_name,
                                Third_kind_id = majorChange.New_third_kind_id,
                                Third_kind_name = majorChange.New_third_kind_name,
                                // 职位信息
                                Human_major_kind_id = majorChange.New_major_kind_id,
                                Human_major_kind_name = majorChange.New_major_kind_name,
                                Human_major_id = majorChange.New_major_id,
                                Hunma_major_name = majorChange.New_major_name,
                                // 薪酬信息
                                Salary_standard_id = majorChange.New_salary_standard_id,
                                Salary_standard_name = majorChange.New_salary_standard_name,
                                Salary_sum = majorChange.New_salary_sum,
                                // 变更信息
                                Changer = updateDto.Checker,
                                Change_time = DateTime.Now,
                                Lastly_change_time = DateTime.Now,
                                // 调动次数+1
                                Major_change_amount = (short?)((currentAmount ?? 0) + 1)
                            })
                            .Where(it => it.Human_id == majorChange.Human_id)
                            .ExecuteCommand();
                    }
                }

                return 1;
            }).Data;
        }
    }
}
