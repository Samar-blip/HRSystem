using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.SalaryStandardService
{
    public class SalaryStandardService : ISalaryStandardService
    {
        private readonly ISalaryStandardRepository _repository;
        private readonly IMapper _mapper;

        public SalaryStandardService(ISalaryStandardRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        /// <summary>
        /// 添加薪酬标准
        /// </summary>
        public int Add(SalaryStandardAddDto addDto)
        {
            // 生成标准编号
            var standardId = _repository.GenerateStandardId();

            var entity = _mapper.Map<SalaryStandard>(addDto);
            entity.Standard_id = standardId;
            entity.Regist_time = DateTime.Now;
            entity.Check_status = 0; // 待复核
            entity.Change_status = 0;

            return _repository.Add(entity);
        }
        /// <summary>
        /// 更新薪酬标准（包含明细）
        /// </summary>
        public int Update(SalaryStandardUpdateDto updateDto)
        {
            var entity = _repository.GetById(updateDto.Ssd_id);
            if (entity == null) return 0;

            // 检查编号是否存在（排除自身）
            if (_repository.IsStandardIdExists(updateDto.Standard_id, updateDto.Ssd_id))
            {
                return 0;
            }

            // 检查名称是否存在（排除自身）
            if (_repository.IsStandardNameExists(updateDto.Standard_name, updateDto.Ssd_id))
            {
                return 0;
            }

            int result = 0;

            try
            {
                // 开始事务
                _repository.BeginTran();

                // 更新主表
                _mapper.Map(updateDto, entity);
                entity.Change_time = DateTime.Now;
                entity.Change_status = 1;
                entity.Check_status = 0;  // 重新进入待复核状态

                result = _repository.Update(entity);
                if (result <= 0)
                {
                    _repository.RollbackTran();
                    return 0;
                }

                // ✅ 如果有明细数据，先删除旧明细，再添加新明细
                if (updateDto.Details != null && updateDto.Details.Any())
                {
                    // 删除原有明细
                    _repository.DeleteDetailsByStandardId(entity.Standard_id);

                    // 准备新明细
                    var details = updateDto.Details.Select(detail => new SalaryStandardDetails
                    {
                        Standard_id = entity.Standard_id,
                        Standard_name = entity.Standard_name,
                        Item_id = detail.Item_id,
                        Item_name = detail.Item_name,
                        Salary = detail.Salary ?? 0
                    }).ToList();

                    // 添加新明细
                    var detailResult = _repository.AddDetails(details);
                    if (detailResult <= 0)
                    {
                        _repository.RollbackTran();
                        return 0;
                    }
                }

                _repository.CommitTran();
                return result;
            }
            catch (Exception ex)
            {
                _repository.RollbackTran();
                Console.WriteLine($"更新失败: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 删除薪酬标准
        /// </summary>
        public int Delete(short ssd_id)
        {
            var entity = _repository.GetById(ssd_id);
            if (entity == null) return 0;

            // 只能删除未复核的记录
            if (entity.Check_status == 1) return 0;

            return _repository.Delete(ssd_id);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public SalaryStandardDto GetById(short ssd_id)
        {
            var entity = _repository.GetById(ssd_id);
            return _mapper.Map<SalaryStandardDto>(entity);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public FenYe<SalaryStandardDto> Select(int page, int size, string keyword = "", short? checkStatus = null)
        {
            var list = _repository.GetList(keyword, checkStatus);
            var total = _repository.GetTotalCount(keyword, checkStatus);

            var pagedList = list.Skip((page - 1) * size).Take(size).ToList();
            var dtoList = _mapper.Map<List<SalaryStandardDto>>(pagedList);

            return new FenYe<SalaryStandardDto>
            {
                Total = total,
                Data = dtoList
            };
        }
        /// <summary>
        /// 分页查询（带时间范围）
        /// </summary>
        public FenYe<SalaryStandardDto> SelectWithTime(int page, int size, string keyword = "", short? checkStatus = null, string startTime = "", string endTime = "")
        {
            var list = _repository.GetListWithTime(keyword, checkStatus, startTime, endTime);
            var total = _repository.GetTotalCountWithTime(keyword, checkStatus, startTime, endTime);

            var pagedList = list.Skip((page - 1) * size).Take(size).ToList();
            var dtoList = _mapper.Map<List<SalaryStandardDto>>(pagedList);

            return new FenYe<SalaryStandardDto>
            {
                Total = total,
                Data = dtoList
            };
        }
        /// <summary>
        /// 获取下拉框列表
        /// </summary>
        public List<SalaryStandardSelectDto> GetSelectList()
        {
            var list = _repository.GetSelectList();
            return _mapper.Map<List<SalaryStandardSelectDto>>(list);
        }

        /// <summary>
        /// 复核
        /// </summary>
        public int Check(short ssd_id, short status, string checker, string checkComment = "")
        {
            return _repository.Check(ssd_id, status, checker, checkComment);
        }

        /// <summary>
        /// 生成标准编号
        /// </summary>
        public string GenerateStandardId()
        {
            return _repository.GenerateStandardId();
        }
        /// <summary>
        /// 薪酬标准登记（包含明细）- 使用事务
        /// </summary>
        public int Register(SalaryStandardRegisterDto registerDto)
        {
            var result = 0;

            try
            {
                // 开始事务
                _repository.BeginTran();

                // 生成标准编号
                var standardId = _repository.GenerateStandardId();

                // 计算总额并准备明细
                decimal totalSalary = 0;
                var details = new List<SalaryStandardDetails>();

                if (registerDto.Details != null && registerDto.Details.Any())
                {

                    foreach (var detail in registerDto.Details)
                    {
                        short id = 1;
                        var salaryAmount = detail.Salary ?? 0;
                        totalSalary += salaryAmount;

                        // 限制字符串长度，防止截断
                        var standardName = registerDto.Standard_name ?? "";
                        if (standardName.Length > 60)
                        {
                            standardName = standardName.Substring(0, 60);
                        }

                        var itemName = detail.Item_name ?? "";
                        var itemId = detail.Item_id??id++;
                        if (itemName.Length > 60)
                        {
                            itemName = itemName.Substring(0, 60);
                        }

                        details.Add(new SalaryStandardDetails
                        {
                            Standard_id = standardId,
                            Standard_name = standardName,
                            Item_id = itemId,
                            Item_name = itemName,
                            Salary = salaryAmount
                        });
                    }
                }

                // 限制主表字段长度
                var designer = registerDto.Designer ?? "";
                if (designer.Length > 60)
                {
                    designer = designer.Substring(0, 60);
                }

                var register = registerDto.Register ?? "";
                if (register.Length > 60)
                {
                    register = register.Substring(0, 60);
                }

                var standardNameMain = registerDto.Standard_name ?? "";
                if (standardNameMain.Length > 60)
                {
                    standardNameMain = standardNameMain.Substring(0, 60);
                }

                var remark = registerDto.Remark ?? "";
                if (remark.Length > 2000)
                {
                    remark = remark.Substring(0, 2000);
                }

                // 保存主表
                var mainEntity = new SalaryStandard
                {
                    Standard_id = standardId,
                    Standard_name = standardNameMain,
                    Designer = designer,
                    Register = register,
                    Salary_sum = totalSalary,
                    Remark = remark,
                    Regist_time = DateTime.Now,
                    Check_status = 0,
                    Change_status = 0
                };

                var mainResult = _repository.Add(mainEntity);
                if (mainResult <= 0)
                {
                    _repository.RollbackTran();
                    return 0;
                }

                // 保存明细
                if (details.Any())
                {
                    var detailResult = _repository.AddDetails(details);
                    if (detailResult <= 0)
                    {
                        _repository.RollbackTran();
                        return 0;
                    }
                    result = detailResult;
                }
                else
                {
                    result = mainResult;
                }

                // 提交事务
                _repository.CommitTran();

                return result;
            }
            catch (Exception ex)
            {
                // 发生异常，回滚事务
                _repository.RollbackTran();
                Console.WriteLine($"登记失败: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                throw;
            }
        }
        /// <summary>
        /// 获取薪酬标准详情（包含明细）
        /// </summary>
        public SalaryStandardDetailDto GetDetailWithDetails(short ssd_id)
        {
            // 获取主表信息
            var main = _repository.GetById(ssd_id);
            if (main == null) return null;

            // 获取明细列表
            var details = _repository.GetDetailsByStandardId(main.Standard_id);

            // 转换DTO
            var result = _mapper.Map<SalaryStandardDetailDto>(main);
            result.Details = _mapper.Map<List<SalaryStandardDetailsDto>>(details);

            return result;
        }

        /// <summary>
        /// 根据标准编号获取明细列表
        /// </summary>
        public List<SalaryStandardDetailsDto> GetDetailsByStandardId(string standardId)
        {
            var details = _repository.GetDetailsByStandardId(standardId);
            return _mapper.Map<List<SalaryStandardDetailsDto>>(details);
        }
    }
}
