using Application.ConfigFileThirdKindService;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileSecondKindService
{
    public class ConfigFileSecondKindService : IConfigFileSecondKindService
    {
        private readonly IConfigFileSecondKindRepository _secondKind;
        private readonly IMapper _mapper;

        public ConfigFileSecondKindService(IConfigFileSecondKindRepository secondKind, IMapper mapper)
        {
            _secondKind = secondKind;
            _mapper = mapper;
        }

        /// <summary>
        /// 根据I级机构ID查询II级机构（下拉框用）
        /// </summary>
        public List<ConfigFileSecondKindSelectDto> SelectSecondKind(string firstKindId)
        {
            List<ConfigFileSecondKind> secondKinds = _secondKind.SelectII(firstKindId);
            return _mapper.Map<List<ConfigFileSecondKindSelectDto>>(secondKinds);
        }

        /// <summary>
        /// 查询所有II级机构
        /// </summary>
        public List<ConfigFileSecondKindDto> GetAll()
        {
            List<ConfigFileSecondKind> list = _secondKind.GetAll();
            return _mapper.Map<List<ConfigFileSecondKindDto>>(list);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public ConfigFileSecondKindDto GetById(short fsk_id)
        {
            var entity = _secondKind.GetById(fsk_id);
            return _mapper.Map<ConfigFileSecondKindDto>(entity);
        }

        /// <summary>
        /// 生成新编号（基于选中的I级机构）
        /// </summary>
        public string GenerateSecondKindId(string firstKindId)
        {
            if (string.IsNullOrEmpty(firstKindId))
            {
                return "01";
            }

            var maxId = _secondKind.GetMaxSecondKindIdByFirstKind(firstKindId);
            if (string.IsNullOrEmpty(maxId))
            {
                return "01";
            }

            var num = int.Parse(maxId) + 1;
            return num.ToString().PadLeft(2, '0');
        }

        /// <summary>
        /// 添加
        /// </summary>
        public int AddSecondKind(ConfigFileSecondKindAddDto dto)
        {
            // 检查同一I级机构下编号是否存在
            if (_secondKind.IsIdExistsInFirstKind(dto.First_kind_id, dto.Second_kind_id))
            {
                return 0;
            }

            // 检查同一I级机构下名称是否存在
            if (_secondKind.IsNameExistsInFirstKind(dto.First_kind_id, dto.Second_kind_name))
            {
                return 0;
            }

            var entity = _mapper.Map<ConfigFileSecondKind>(dto);
            return _secondKind.Add(entity);
        }

        /// <summary>
        /// 修改
        /// </summary>
        public int UpdateSecondKind(ConfigFileSecondKindUpdateDto dto)
        {
            // 检查是否存在
            var entity = _secondKind.GetById(dto.Fsk_id);
            if (entity == null)
            {
                return 0;
            }

            // 检查同一I级机构下编号是否已被其他机构使用
            if (_secondKind.IsIdExistsInFirstKind(dto.First_kind_id, dto.Second_kind_id, dto.Fsk_id))
            {
                return 0;
            }

            // 检查同一I级机构下名称是否已被其他机构使用
            if (_secondKind.IsNameExistsInFirstKind(dto.First_kind_id, dto.Second_kind_name, dto.Fsk_id))
            {
                return 0;
            }

            _mapper.Map(dto, entity);
            return _secondKind.Update(entity);
        }

        /// <summary>
        /// 删除
        /// </summary>
        public int DeleteSecondKind(short fsk_id)
        {
            // 检查是否存在
            var entity = _secondKind.GetById(fsk_id);
            if (entity == null)
            {
                return 0;
            }

            // 检查是否有下级机构
            if (_secondKind.HasChildren(entity.Second_kind_id))
            {
                return 0;
            }

            return _secondKind.Delete(fsk_id);
        }
    }
}