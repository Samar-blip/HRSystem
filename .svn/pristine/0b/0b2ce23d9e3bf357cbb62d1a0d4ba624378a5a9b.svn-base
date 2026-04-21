using Application.CacheService;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.SalaryPaymentMethodService
{
    public class SalaryPaymentMethodService : ISalaryPaymentMethodService
    {
        private readonly ISalaryPaymentMethodRepository _repository;
        private readonly IMapper _mapper;
        private readonly SqlSugarUsersContext _context;
        private readonly ISalaryStandardRepository _salaryStandardRepository;
        private readonly IHumanFileRepository _humanFileRepository;
        private readonly ISalaryGrantRepository _salaryGrantRepository;
        private readonly ICacheService _cacheService;

        public SalaryPaymentMethodService(
            ISalaryPaymentMethodRepository repository,
            IMapper mapper,
            SqlSugarUsersContext context,
            ISalaryStandardRepository salaryStandardRepository,
            IHumanFileRepository humanFileRepository,
            ISalaryGrantRepository salaryGrantRepository,
            ICacheService cacheService)
        {
            _repository = repository;
            _mapper = mapper;
            _context = context;
            _salaryStandardRepository = salaryStandardRepository;
            _humanFileRepository = humanFileRepository;
            _salaryGrantRepository = salaryGrantRepository;
            _cacheService = cacheService;
        }

        /// <summary>
        /// 获取薪酬发放方式分页数据（带缓存）
        /// </summary>
        public FenYe<SalaryPaymentMethodResultDto> GetSalaryStatistics(SalaryPaymentMethodQueryDto query)
        {
            string cacheKey = CacheKeyHelper.SalaryStatistics(query.Level, query.Page, query.Size);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                List<SalaryStatisticsResult> statistics = new List<SalaryStatisticsResult>();

                switch (query.Level?.ToLower())
                {
                    case "level1":
                        statistics = _repository.GetFirstKindStatistics();
                        break;
                    case "level2":
                        statistics = _repository.GetSecondKindStatistics();
                        break;
                    case "level3":
                        statistics = _repository.GetThirdKindStatistics();
                        break;
                    default:
                        statistics = new List<SalaryStatisticsResult>();
                        break;
                }

                var total = statistics.Count;

                var pagedList = statistics
                    .Skip((query.Page - 1) * query.Size)
                    .Take(query.Size)
                    .ToList();

                var dtoList = pagedList.Select(x => new SalaryPaymentMethodResultDto
                {
                    OrgId = x.OrgId,
                    OrgName = x.OrgName,
                    PersonCount = x.PersonCount,
                    TotalSalary = x.TotalSalary,
                    TotalPaidSalary = x.TotalPaidSalary,
                    FirstKindId = x.FirstKindId,
                    SecondKindId = x.SecondKindId,
                    ThirdKindId = x.ThirdKindId
                }).ToList();

                return new FenYe<SalaryPaymentMethodResultDto>
                {
                    Total = total,
                    Data = dtoList
                };
            }, CacheKeys.ShortExpiry);
        }

        /// <summary>
        /// 获取机构人员分页数据（带缓存）
        /// </summary>
        public FenYe<OrgPersonDetailDto> GetOrgPersonList(OrgPersonQueryDto query)
        {
            string cacheKey = CacheKeyHelper.OrgPersonList(query.Level, query.OrgId, query.Page, query.Size);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                List<HumanFile> humanFiles = new List<HumanFile>();

                switch (query.Level?.ToLower())
                {
                    case "level1":
                        humanFiles = _repository.GetHumanFilesByFirstKindId(query.OrgId);
                        break;
                    case "level2":
                        humanFiles = _repository.GetHumanFilesBySecondKindId(query.OrgId);
                        break;
                    case "level3":
                        humanFiles = _repository.GetHumanFilesByThirdKindId(query.OrgId);
                        break;
                    default:
                        humanFiles = new List<HumanFile>();
                        break;
                }

                var total = humanFiles.Count;

                var pagedList = humanFiles
                    .Skip((query.Page - 1) * query.Size)
                    .Take(query.Size)
                    .ToList();

                var dtoList = _mapper.Map<List<OrgPersonDetailDto>>(pagedList);

                return new FenYe<OrgPersonDetailDto>
                {
                    Total = total,
                    Data = dtoList
                };
            }, CacheKeys.ShortExpiry);
        }

        /// <summary>
        /// 获取薪酬发放登记详情（带缓存）
        /// </summary>
        public SalaryRegisterDetailDto GetSalaryDetail(SalaryRegisterQueryDto query)
        {
            string cacheKey = CacheKeyHelper.SalaryRegisterDetail(
                query.Level, query.OrgId, query.FirstKindId, query.SecondKindId, query.ThirdKindId);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                var personList = _repository.GetPersonListByOrg(
                    query.Level, query.OrgId,
                    query.FirstKindId, query.SecondKindId, query.ThirdKindId);

                string salaryGrantId = _salaryGrantRepository.GenerateSalaryGrantId();

                var result = new SalaryRegisterDetailDto
                {
                    SalaryBillNo = salaryGrantId,
                    OrgName = _repository.GetOrgName(query.Level, query.OrgId,
                        query.FirstKindId, query.SecondKindId, query.ThirdKindId),
                    TotalPersonCount = personList.Count,
                    TotalBaseSalary = personList.Sum(x => x.Salary_sum) ?? 0,
                    TotalPaidSalary = personList.Sum(x => x.Paid_salary_sum) ?? 0,
                    Register = "当前用户",
                    RegisterTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    SalaryItems = new List<SalaryItemDto>(),
                    PersonList = new List<SalaryPersonDetailDto>()
                };

                var defaultItems = _repository.GetSalaryItems();
                var allItemIds = new HashSet<int>();
                var itemIdNameMap = new Dictionary<int, string>();

                foreach (var item in defaultItems)
                {
                    allItemIds.Add(item.Pbc_id);
                    itemIdNameMap[item.Pbc_id] = item.Attribute_name;
                }

                foreach (var person in personList)
                {
                    if (!string.IsNullOrEmpty(person.Salary_standard_id))
                    {
                        var details = _salaryStandardRepository.GetDetailsByStandardId(person.Salary_standard_id);
                        foreach (var detail in details)
                        {
                            if (detail.Item_id.HasValue)
                            {
                                allItemIds.Add(detail.Item_id.Value);
                                if (!string.IsNullOrEmpty(detail.Item_name))
                                {
                                    itemIdNameMap[detail.Item_id.Value] = detail.Item_name;
                                }
                            }
                        }
                    }
                }

                result.SalaryItems = allItemIds.Select(id => new SalaryItemDto
                {
                    ItemId = id,
                    ItemName = itemIdNameMap.ContainsKey(id) ? itemIdNameMap[id] : $"项目{id}"
                }).OrderBy(x => x.ItemId).ToList();

                foreach (var person in personList)
                {
                    var personDto = new SalaryPersonDetailDto
                    {
                        HumanId = person.Human_id,
                        HumanName = person.Human_name,
                        ItemValues = new Dictionary<string, decimal>()
                    };

                    foreach (var item in result.SalaryItems)
                    {
                        personDto.ItemValues["item_" + item.ItemId] = 0;
                    }

                    if (!string.IsNullOrEmpty(person.Salary_standard_id))
                    {
                        var details = _salaryStandardRepository.GetDetailsByStandardId(person.Salary_standard_id);
                        foreach (var detail in details)
                        {
                            if (detail.Item_id.HasValue)
                            {
                                personDto.ItemValues["item_" + detail.Item_id.Value] = detail.Salary ?? 0;
                            }
                        }
                    }

                    result.PersonList.Add(personDto);
                }

                return result;
            }, CacheKeys.ShortExpiry);
        }

        /// <summary>
        /// 获取人员详情（带缓存）
        /// </summary>
        public OrgPersonDetailDto GetOrgPersonDetail(string humanId)
        {
            string cacheKey = CacheKeyHelper.OrgPersonDetail(humanId);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                var humanFile = _humanFileRepository.GetByHumanId(humanId);
                return _mapper.Map<OrgPersonDetailDto>(humanFile);
            }, CacheKeys.MediumExpiry);
        }

        /// <summary>
        /// 获取一级机构下拉列表（带缓存）
        /// </summary>
        public List<FirstKindSelectDto> GetFirstKindSelect()
        {
            string cacheKey = CacheKeyHelper.FirstKindSelect();

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                var list = _repository.GetAllFirstKind();
                return list.Select(x => new FirstKindSelectDto
                {
                    First_kind_id = x.Ffk_id.ToString(),
                    First_kind_name = x.First_kind_name
                }).ToList();
            }, CacheKeys.MediumExpiry);
        }

        /// <summary>
        /// 根据一级机构获取二级机构下拉列表（带缓存）
        /// </summary>
        public List<SecondKindSelectDto> GetSecondKindSelect(string firstKindId)
        {
            string cacheKey = CacheKeyHelper.SecondKindSelect(firstKindId);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                if (!short.TryParse(firstKindId, out short fkId))
                    return new List<SecondKindSelectDto>();

                var firstKind = _repository.GetAllFirstKind()
                    .FirstOrDefault(x => x.Ffk_id == fkId);

                if (firstKind == null)
                    return new List<SecondKindSelectDto>();

                var list = _repository.GetSecondKindByFirstId(firstKind.First_kind_id);
                return list.Select(x => new SecondKindSelectDto
                {
                    Second_kind_id = x.Fsk_id.ToString(),
                    Second_kind_name = x.Second_kind_name
                }).ToList();
            }, CacheKeys.MediumExpiry);
        }

        /// <summary>
        /// 根据二级机构获取三级机构下拉列表（带缓存）
        /// </summary>
        public List<ThirdKindSelectDto> GetThirdKindSelect(string secondKindId)
        {
            string cacheKey = CacheKeyHelper.ThirdKindSelect(secondKindId);

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                if (!short.TryParse(secondKindId, out short skId))
                    return new List<ThirdKindSelectDto>();

                var secondKind = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                    .First(x => x.Fsk_id == skId);

                if (secondKind == null)
                    return new List<ThirdKindSelectDto>();

                var list = _repository.GetThirdKindBySecondId(secondKind.Second_kind_id);
                return list.Select(x => new ThirdKindSelectDto
                {
                    Third_kind_id = x.Ftk_id.ToString(),
                    Third_kind_name = x.Third_kind_name
                }).ToList();
            }, CacheKeys.MediumExpiry);
        }

        /// <summary>
        /// 提交薪酬发放登记（成功后清除所有相关缓存）
        /// </summary>
        public bool SubmitRegister(SalaryRegisterSubmitDto submitDto)
        {
            try
            {
                _salaryGrantRepository.BeginTran();

                string salaryGrantId = _salaryGrantRepository.GenerateSalaryGrantId();

                string firstKindName = "";
                string secondKindName = "";
                string thirdKindName = "";
                string salaryStandardId = "";

                if (!string.IsNullOrEmpty(submitDto.FirstKindId))
                {
                    var firstKind = _context.sqlSugarClient.Queryable<ConfigFileFirstKind>()
                        .First(x => x.First_kind_id == submitDto.FirstKindId);
                    firstKindName = firstKind?.First_kind_name ?? "";
                }

                if (!string.IsNullOrEmpty(submitDto.SecondKindId))
                {
                    var secondKind = _context.sqlSugarClient.Queryable<ConfigFileSecondKind>()
                        .First(x => x.First_kind_id == submitDto.FirstKindId
                                 && x.Second_kind_id == submitDto.SecondKindId);
                    secondKindName = secondKind?.Second_kind_name ?? "";
                }

                if (!string.IsNullOrEmpty(submitDto.ThirdKindId))
                {
                    var thirdKind = _context.sqlSugarClient.Queryable<ConfigFileThirdKind>()
                        .First(x => x.First_kind_id == submitDto.FirstKindId
                                 && x.Second_kind_id == submitDto.SecondKindId
                                 && x.Third_kind_id == submitDto.ThirdKindId);
                    thirdKindName = thirdKind?.Third_kind_name ?? "";
                }

                int humanAmount = submitDto.PersonList?.Count ?? 0;
                decimal salaryStandardSum = 0;
                decimal salaryPaidSum = 0;
                var details = new List<SalaryGrantDetails>();
                var updatedHumanIds = new List<string>();

                foreach (var person in submitDto.PersonList)
                {
                    decimal personStandardSum = 0;
                    if (person.ItemValues != null)
                    {
                        personStandardSum = person.ItemValues.Values.Sum();
                    }
                    salaryStandardSum += personStandardSum;

                    decimal personPaidSum = person.FinalAmount;
                    salaryPaidSum += personPaidSum;

                    details.Add(new SalaryGrantDetails
                    {
                        Salary_grant_id = salaryGrantId,
                        Human_id = person.HumanId,
                        Human_name = person.HumanName,
                        Bouns_sum = person.BonusAmount,
                        Sale_sum = person.SalesPerformance,
                        Deduct_sum = person.DeductAmount,
                        Salary_standard_sum = personStandardSum,
                        Salary_paid_sum = personPaidSum
                    });

                    var humanFile = _humanFileRepository.GetByHumanId(person.HumanId);
                    if (humanFile != null)
                    {
                        if (string.IsNullOrEmpty(salaryStandardId) && !string.IsNullOrEmpty(humanFile.Salary_standard_id))
                        {
                            salaryStandardId = humanFile.Salary_standard_id;
                        }

                        humanFile.Paid_salary_sum = (humanFile.Paid_salary_sum ?? 0) + personPaidSum;
                        _humanFileRepository.Update(humanFile);
                        updatedHumanIds.Add(person.HumanId);
                    }
                }

                var salaryGrant = new SalaryGrant
                {
                    Salary_grant_id = salaryGrantId,
                    Salary_standard_id = salaryStandardId,
                    First_kind_id = submitDto.FirstKindId ?? "",
                    First_kind_name = firstKindName,
                    Second_kind_id = submitDto.SecondKindId ?? "",
                    Second_kind_name = secondKindName,
                    Third_kind_id = submitDto.ThirdKindId ?? "",
                    Third_kind_name = thirdKindName,
                    Human_amount = (short)humanAmount,
                    Salary_standard_sum = salaryStandardSum,
                    Salary_paid_sum = salaryPaidSum,
                    Register = submitDto.Register,
                    Regist_time = DateTime.Now,
                    Check_status = 0
                };

                int mainResult = _salaryGrantRepository.AddSalaryGrant(salaryGrant);
                if (mainResult <= 0)
                {
                    _salaryGrantRepository.RollbackTran();
                    return false;
                }

                if (details.Count > 0)
                {
                    int detailResult = _salaryGrantRepository.AddSalaryGrantDetails(details);
                    if (detailResult <= 0)
                    {
                        _salaryGrantRepository.RollbackTran();
                        return false;
                    }
                }

                _salaryGrantRepository.CommitTran();

                ClearRelatedCache(submitDto, updatedHumanIds);

                return true;
            }
            catch (Exception ex)
            {
                _salaryGrantRepository.RollbackTran();
                Console.WriteLine($"提交薪酬发放登记失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 清除所有相关缓存
        /// </summary>
        private void ClearRelatedCache(SalaryRegisterSubmitDto submitDto, List<string> updatedHumanIds)
        {
            try
            {
                string yearMonth = DateTime.Now.ToString("yyyy-MM");

                // 1. 清除当月发放状态缓存
                _cacheService.Remove(CacheKeyHelper.MonthPaidStatus(
                    submitDto.FirstKindId, submitDto.SecondKindId, submitDto.ThirdKindId, yearMonth));

                _cacheService.Remove(CacheKeyHelper.HasPendingRecord(
                    submitDto.FirstKindId, submitDto.SecondKindId, submitDto.ThirdKindId, yearMonth));

                // 2. 批量清除相关缓存
                _cacheService.RemoveByPattern(CacheKeyHelper.AllSalaryStats());
                _cacheService.RemoveByPattern(CacheKeyHelper.AllOrgPerson());
                _cacheService.RemoveByPattern(CacheKeyHelper.AllSalaryRegisterDetail());

                // 3. 清除被更新人员的详情缓存
                foreach (var humanId in updatedHumanIds)
                {
                    _cacheService.Remove(CacheKeyHelper.OrgPersonDetail(humanId));
                }

                Console.WriteLine("缓存清除完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"缓存清除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取薪酬项目列表（带缓存）
        /// </summary>
        public List<SalaryItemDto> GetSalaryItems()
        {
            string cacheKey = CacheKeyHelper.SalaryItems();

            return _cacheService.GetOrCreate(cacheKey, () =>
            {
                var items = _repository.GetSalaryItems();
                return items.Select(x => new SalaryItemDto
                {
                    ItemId = x.Pbc_id,
                    ItemName = x.Attribute_name
                }).ToList();
            }, CacheKeys.MediumExpiry);
        }
    }
}