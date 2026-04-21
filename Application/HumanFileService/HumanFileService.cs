using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.HumanFileService
{
    public class HumanFileService : IHumanFileService
    {
        private readonly IHumanFileRepository _fileRepository;
        private readonly IHumanFileDigRepository _digRepository;
        private readonly IMapper _mapper;

        public HumanFileService(
            IHumanFileRepository fileRepository,
            IHumanFileDigRepository digRepository,
            IMapper mapper)
        {
            _fileRepository = fileRepository;
            _digRepository = digRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// 添加档案
        /// </summary>
        public int Add(HumanFileAddDto addDto)
        {
            // 生成档案编号
            var humanId = _fileRepository.GenerateHumanId();

            // 插入主表
            var entity = _mapper.Map<HumanFile>(addDto);
            entity.Human_id = humanId;
            entity.Regist_time = DateTime.Now;
            entity.Check_status = 0; // 待复核
            entity.Human_file_status = true;
            entity.File_chang_amount = 0;

            int result = _fileRepository.Add(entity);

            if (result > 0)
            {
                // 记录日志
                var digEntity = _mapper.Map<HumanFileDig>(entity);
                _digRepository.Add(digEntity);
            }

            return result;
        }

        /// <summary>
        /// 更新档案
        /// </summary>
        public int Update(HumanFileUpdateDto updateDto)
        {
            var entity = _fileRepository.GetById(updateDto.Huf_id);
            if (entity == null) return 0;

            // 修改逻辑：允许修改已复核的档案
            // 如果已复核，修改后需要将复核状态重置为待复核，并记录变更信息

            // 记录是否是已复核的档案
            bool wasChecked = entity.Check_status == 1;

            // 更新主表
            _mapper.Map(updateDto, entity);
            entity.Change_time = DateTime.Now;
            entity.Lastly_change_time = DateTime.Now;

            short currentValue = entity.File_chang_amount ?? 0;
            entity.File_chang_amount = (short)(currentValue + 1);

            // 如果档案已复核，修改后需要重新复核
            if (wasChecked)
            {
                entity.Check_status = 0;      // 重置为待复核
                entity.Checker = null;        // 清空复核人
                entity.Check_time = null;     // 清空复核时间
            }

            int result = _fileRepository.Update(entity);

            if (result > 0)
            {
                // 记录日志
                var digEntity = _mapper.Map<HumanFileDig>(entity);
                _digRepository.Add(digEntity);
            }

            return result;
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public FenYe<HumanFileSelectDto> Select(int page, int size, string keyword = "", short? checkStatus = null)
        {
            var list = _fileRepository.GetList(keyword, checkStatus);
            var total = _fileRepository.GetTotalCount(keyword, checkStatus);

            var pagedList = list.Skip((page - 1) * size).Take(size).ToList();
            var dtoList = _mapper.Map<List<HumanFileSelectDto>>(pagedList);

            return new FenYe<HumanFileSelectDto>
            {
                Total = total,
                Data = dtoList
            };
        }
        public FenYe<HumanFileSelectDto> SelectDeleted(int page, int size, string keyword = "")
        {
            var list = _fileRepository.GetDeletedList(keyword);
            var total = list.Count;

            var pagedList = list.Skip((page - 1) * size).Take(size).ToList();
            var dtoList = _mapper.Map<List<HumanFileSelectDto>>(pagedList);

            return new FenYe<HumanFileSelectDto>
            {
                Total = total,
                Data = dtoList
            };
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public HumanFileSelectDto GetById(short id)
        {
            var entity = _fileRepository.GetById(id);
            return _mapper.Map<HumanFileSelectDto>(entity);
        }
        public HumanFileDetailDto GetDetailById(short id)
        {
            var entity = _fileRepository.GetById(id);
            if (entity == null) return null;

            return _mapper.Map<HumanFileDetailDto>(entity);
        }
        /// <summary>
        /// 复核档案
        /// </summary>
        public int Check(short id, short status, string checker, string checkComment = "")
        {
            int result = _fileRepository.Check(id, status, checker, checkComment);
            if (result > 0)
            {
                var entity = _fileRepository.GetById(id);
                if (entity == null) return 0;
                // 记录日志
                var digEntity = _mapper.Map<HumanFileDig>(entity);
                _digRepository.Add(digEntity);
            }

            return result;
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public int Delete(short id, string deleter)
        {
            var entity = _fileRepository.GetById(id);
            if (entity == null) return 0;

            int result = _fileRepository.LogicDelete(id, deleter);

            if (result > 0)
            {
                // 记录日志
                var digEntity = _mapper.Map<HumanFileDig>(entity);
                _digRepository.Add(digEntity);
            }

            return result;
        }

        /// <summary>
        /// 恢复档案
        /// </summary>
        public int Recover(short id, string recoverer)
        {
            var entity = _fileRepository.GetById(id);
            if (entity == null) return 0;

            int result = _fileRepository.Recover(id, recoverer);

            if (result > 0)
            {
                // 记录日志
                var digEntity = _mapper.Map<HumanFileDig>(entity);
                _digRepository.Add(digEntity);
            }

            return result;
        }

        /// <summary>
        /// 永久删除
        /// </summary>
        public int DeletePermanently(short id)
        {
            return _fileRepository.Delete(id);  // 物理删除
        }

        /// <summary>
        /// 获取操作历史
        /// </summary>
        public FenYe<HumanFileDigSelectDto> GetHistory(int page, int size, string humanId)
        {
            var fenYe = _digRepository.GetPageList(page, size, humanId);

            var dtoList = _mapper.Map<List<HumanFileDigSelectDto>>(fenYe.Data);

            return new FenYe<HumanFileDigSelectDto>
            {
                Total = fenYe.Total,
                Data = dtoList
            };
        }

        public FenYe<HumanFileSelectDto> SelectInfo(
                   string first_kind_name,
                   string second_kind_name,
                   string third_kind_name,
                   DateTime? startDate,
                   DateTime? endDate,
                   int pageSize,
                   int pageNum)
        {
            // 调用 Repository
            var entityResult = _fileRepository.SelectInfo(
                first_kind_name,
                second_kind_name,
                third_kind_name,
                startDate,
                endDate,
                pageSize,
                pageNum);

            // 映射
            var dtoList = _mapper.Map<List<HumanFileSelectDto>>(entityResult.Data);

            return new FenYe<HumanFileSelectDto>
            {
                Total = entityResult.Total,
                Data = dtoList
            };
        }
    }

}

