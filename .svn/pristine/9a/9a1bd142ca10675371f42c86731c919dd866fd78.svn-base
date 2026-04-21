using Application.CacheService;
using Domain.Entity;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.SalaryGrantReviewService
{
    public class SalaryGrantReviewService : ISalaryGrantReviewService
    {
        private readonly ISalaryGrantReviewRepository _repository;
        private readonly ICacheService _cacheService;

        public SalaryGrantReviewService(
            ISalaryGrantReviewRepository repository,
            ICacheService cacheService)
        {
            _repository = repository;
            _cacheService = cacheService;
        }

        public FenYe<SalaryGrantReviewListDto> GetList(SalaryGrantReviewQueryDto query)
        {
            var list = _repository.GetSalaryGrantList(
                query.SalaryGrantId, query.OrgName, query.CheckStatus,
                query.Page, query.Size, out int total);

            var dtoList = list.Select(x => new SalaryGrantReviewListDto
            {
                SgrId = x.Sgr_id,
                SalaryGrantId = x.Salary_grant_id,
                FirstKindName = x.First_kind_name,
                SecondKindName = x.Second_kind_name,
                ThirdKindName = x.Third_kind_name,
                HumanAmount = x.Human_amount ?? 0,
                SalaryStandardSum = x.Salary_standard_sum,
                SalaryPaidSum = x.Salary_paid_sum,
                Register = x.Register,
                RegistTime = x.Regist_time?.ToString("yyyy-MM-dd HH:mm:ss"),
                CheckStatus = x.Check_status
            }).ToList();

            return new FenYe<SalaryGrantReviewListDto>
            {
                Total = total,
                Data = dtoList
            };
        }

        public SalaryGrantReviewDetailDto GetDetail(int sgrId)
        {
            var entity = _repository.GetSalaryGrantById(sgrId);
            if (entity == null) return null;

            return new SalaryGrantReviewDetailDto
            {
                SgrId = entity.Sgr_id,
                SalaryGrantId = entity.Salary_grant_id,
                SalaryStandardId = entity.Salary_standard_id,
                FirstKindName = entity.First_kind_name,
                SecondKindName = entity.Second_kind_name,
                ThirdKindName = entity.Third_kind_name,
                HumanAmount = entity.Human_amount ?? 0,
                SalaryStandardSum = entity.Salary_standard_sum,
                SalaryPaidSum = entity.Salary_paid_sum,
                Register = entity.Register,
                RegistTime = entity.Regist_time?.ToString("yyyy-MM-dd HH:mm:ss"),
                CheckStatus = entity.Check_status,
                CheckTime = entity.Check_time?.ToString("yyyy-MM-dd HH:mm:ss"),
                Checker = entity.Checker
            };
        }

        public List<SalaryGrantPersonDetailDto> GetPersonList(string salaryGrantId)
        {
            var details = _repository.GetSalaryGrantDetails(salaryGrantId);

            return details.Select(x => new SalaryGrantPersonDetailDto
            {
                HumanId = x.Human_id,
                HumanName = x.Human_name,
                SalaryStandardSum = x.Salary_standard_sum,
                BonusSum = x.Bouns_sum,
                SaleSum = x.Sale_sum,
                DeductSum = x.Deduct_sum,
                SalaryPaidSum = x.Salary_paid_sum
            }).ToList();
        }

        /// <summary>
        /// 复核薪酬发放（成功后清除缓存）
        /// </summary>
        public bool Check(SalaryGrantReviewCheckDto checkDto)
        {
            var entity = _repository.GetSalaryGrantById(checkDto.SgrId);
            if (entity == null) return false;

            bool result = _repository.CheckSalaryGrant(
                checkDto.SgrId, checkDto.Status, checkDto.Checker, checkDto.CheckComment);

            if (result)
            {
                string yearMonth = entity.Regist_time?.ToString("yyyy-MM") ?? DateTime.Now.ToString("yyyy-MM");

                // 使用 CacheKeyHelper 清除缓存
                _cacheService.Remove(CacheKeyHelper.MonthPaidStatus(
                    entity.First_kind_id, entity.Second_kind_id, entity.Third_kind_id, yearMonth));

                _cacheService.Remove(CacheKeyHelper.HasPendingRecord(
                    entity.First_kind_id, entity.Second_kind_id, entity.Third_kind_id, yearMonth));

                _cacheService.RemoveByPattern(CacheKeyHelper.AllSalaryStats());
            }

            return result;
        }

        /// <summary>
        /// 检查当月是否已发放薪酬（已复核）- 带缓存
        /// </summary>
        public bool IsMonthPaid(string firstKindId, string secondKindId, string thirdKindId, string yearMonth)
        {
            string cacheKey = CacheKeyHelper.MonthPaidStatus(firstKindId, secondKindId, thirdKindId, yearMonth);

            return _cacheService.GetOrCreate(cacheKey,
                () => _repository.IsMonthPaid(firstKindId, secondKindId, thirdKindId, yearMonth),
                CacheKeys.ShortExpiry);
        }

        /// <summary>
        /// 检查当月是否有待复核记录 - 带缓存
        /// </summary>
        public bool HasPendingRecord(string firstKindId, string secondKindId, string thirdKindId, string yearMonth)
        {
            string cacheKey = CacheKeyHelper.HasPendingRecord(firstKindId, secondKindId, thirdKindId, yearMonth);

            return _cacheService.GetOrCreate(cacheKey,
                () => _repository.HasPendingRecord(firstKindId, secondKindId, thirdKindId, yearMonth),
                CacheKeys.ShortExpiry);
        }

        public bool IsMonthPaidExclude(string firstKindId, string secondKindId, string thirdKindId, string yearMonth, int? excludeSgrId)
        {
            return _repository.IsMonthPaidExclude(firstKindId, secondKindId, thirdKindId, yearMonth, excludeSgrId);
        }
    }
}