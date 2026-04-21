using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.MajorChangeService
{
    public class MajorChangeService : IMajorChangeServices
    {
        private IMajorChangeRepository majorChangeRepository;
        private readonly IMapper mapper;
        public MajorChangeService(IMajorChangeRepository majorChangeRepository, IMapper mapper)
        {
            this.majorChangeRepository = majorChangeRepository;
            this.mapper = mapper;
        }

        public int Add(MajorChangeAddDto addDto)
        {
            var entity = mapper.Map<MajorChange>(addDto);
            return majorChangeRepository.Add(entity);
        }

        public FenYe<MajorChangeSelectDto> SelectAll(int PageSize, int PageNum)
        {
            var result = majorChangeRepository.SelectAll(PageSize, PageNum, 0);

            return new FenYe<MajorChangeSelectDto>
            {
                Total = result.Total,
                Data = mapper.Map<List<MajorChangeSelectDto>>(result.Data)
            };
        }

        public int Update(MajorChangeUpdateDto updateDto)
        {
            var entity = mapper.Map<MajorChange>(updateDto);

            // 如果前端没传时间，自动设置当前时间
            if (!entity.Check_time.HasValue)
            {
                entity.Check_time = DateTime.Now;
            }

            // 调用 Repository 的 Update 方法（实际是更新审核字段）
            return majorChangeRepository.Update(entity);

        }

        public FenYe<MajorChangeSelectDto> Query(
          string newFirstKindId, string newFirstKindName,
          string newSecondKindId, string newSecondKindName,
          string newThirdKindId, string newThirdKindName,
          string newMajorKindId, string newMajorKindName,
          string newMajorId, string newMajorName,
          DateTime? startDate, DateTime? endDate,
          int pageNum, int pageSize)
        {
            // 调用 Repository 的 Query 方法（参数名对应修改）
            var result = majorChangeRepository.Query(
                newFirstKindId, newFirstKindName,
                newSecondKindId, newSecondKindName,
                newThirdKindId, newThirdKindName,
                newMajorKindId, newMajorKindName,
                newMajorId, newMajorName,
                startDate, endDate,
                pageNum, pageSize);

            return new FenYe<MajorChangeSelectDto>
            {
                Total = result.Total,
                Data = mapper.Map<List<MajorChangeSelectDto>>(result.Data)
            };
        }

        public MajorChangeSelectDto GetById(int id)
        {
            var entity = majorChangeRepository.GetById(id);
            return mapper.Map<MajorChangeSelectDto>(entity);
        }
    }
}
