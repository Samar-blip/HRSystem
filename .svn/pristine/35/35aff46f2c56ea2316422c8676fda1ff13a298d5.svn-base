using Domain.Entity;
using Domain.Repository;
using System.Linq;

namespace Application.SalaryGrantQueryService
{
    public class SalaryGrantQueryService : ISalaryGrantQueryService
    {
        private readonly ISalaryGrantQueryRepository _repository;

        public SalaryGrantQueryService(ISalaryGrantQueryRepository repository)
        {
            _repository = repository;
        }

        public FenYe<SalaryGrantQueryListDto> GetList(SalaryGrantQueryDto query)
        {
            var list = _repository.GetCheckedSalaryGrantList(
                query.SalaryGrantId,
                query.Keyword,
                query.StartTime,
                query.EndTime,
                query.Page,
                query.Size,
                out int total);

            var dtoList = list.Select(x => new SalaryGrantQueryListDto
            {
                SgrId = x.Sgr_id,
                SalaryGrantId = x.Salary_grant_id,
                FirstKindId = x.First_kind_id,
                FirstKindName = x.First_kind_name,
                SecondKindId = x.Second_kind_id,
                SecondKindName = x.Second_kind_name,
                ThirdKindId = x.Third_kind_id,
                ThirdKindName = x.Third_kind_name,
                HumanAmount = x.Human_amount ?? 0,
                SalaryStandardSum = x.Salary_standard_sum,
                SalaryPaidSum = x.Salary_paid_sum,
                Register = x.Register,
                RegistTime = x.Regist_time?.ToString("yyyy-MM-dd HH:mm:ss"),
                CheckStatus = x.Check_status
            }).ToList();

            return new FenYe<SalaryGrantQueryListDto>
            {
                Total = total,
                Data = dtoList
            };
        }
    }
}