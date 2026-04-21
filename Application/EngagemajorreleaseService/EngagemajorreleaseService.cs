using AutoMapper;
using Domain.Entity;
using Domain.Repository;

namespace Application.EngagemajorreleaseService
{
    public class EngagemajorreleaseService : IEngagemajorreleaseService
    {
        private readonly Iengage_major_releaseRepository _repository;
        private readonly IMapper mapper;

        public EngagemajorreleaseService(Iengage_major_releaseRepository repository, IMapper mapper)
        {
            this._repository = repository;
            this.mapper = mapper;
        }

        /// <summary>
        /// 添加职位发布
        /// </summary>
        public int Add(EngagemajorreleaseAddDto majorRelease)
        {
            return _repository.Add(mapper.Map<EngageMajorRelease>(majorRelease));
        }
        /// <summary>
        /// 删除职位
        /// </summary>
        /// <param name="deleteDto"></param>
        /// <returns></returns>
        public int Delete(EngagemajorreleaseDeleteDto deleteDto)
        {
            return _repository.Delete(mapper.Map<EngageMajorRelease>(deleteDto));
        }

        /// <summary>
        /// 查询职位发布（原bind方法）
        /// </summary>
        public List<EngagemajorreleaseSelectDto> Select()
        {
            List<EngageMajorRelease> list = _repository.Select();
            return mapper.Map<List<EngagemajorreleaseSelectDto>>(list);
        }
        /// <summary>
        /// 职位修改拿id查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<EngagemajorreleaseSelectIdDto> Select(int id)
        {
            List<EngageMajorRelease> list = _repository.Select(id);
            return mapper.Map<List<EngagemajorreleaseSelectIdDto>>(list);
        }

        public FenYe<EngagemajorreleaseSelectDto> SelectByPage(int pageIndex, int pageSize)
        {
            // 1. 调用Repository的分页方法获取实体数据
            var fenYeEntity = _repository.SelectByPage(pageIndex, pageSize);

            // 2. 使用AutoMapper将实体转换为DTO
            var fenYeDto = new FenYe<EngagemajorreleaseSelectDto>
            {
                Total = fenYeEntity.Total,
                Data = mapper.Map<List<EngagemajorreleaseSelectDto>>(fenYeEntity.Data)
            };

            return fenYeDto;
        }
        /// <summary>
        /// 修改职位
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        public int Update(EngagemajorreleaseUpdateDto updateDto)
        {
            return _repository.Update(mapper.Map<EngageMajorRelease>(updateDto));
        }
    }
}