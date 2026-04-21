// ConfigPrimaryKeyService.cs
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using SqlCore; // 添加这个引用
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigPrimaryKeyService
{
    public class ConfigPrimaryKeyService : IConfigPrimaryKeyService
    {
        private readonly IConfigPrimaryKeyRepository _repository;
        private readonly IMapper _mapper;
        private readonly SqlSugarUsersContext _context; // 改为使用 SqlSugarUsersContext

        public ConfigPrimaryKeyService(
            IConfigPrimaryKeyRepository repository,
            IMapper mapper,
            SqlSugarUsersContext context) // 修改参数
        {
            _repository = repository;
            _mapper = mapper;
            _context = context;
        }

        // 基本CRUD 保持不变
        public List<ConfigPrimaryKeyDto> GetAll()
        {
            var list = _repository.GetAll();
            return _mapper.Map<List<ConfigPrimaryKeyDto>>(list);
        }

        public ConfigPrimaryKeyDto GetById(short prk_id)
        {
            var entity = _repository.GetById(prk_id);
            return _mapper.Map<ConfigPrimaryKeyDto>(entity);
        }

        public int AddPrimaryKey(ConfigPrimaryKeyAddDto dto)
        {
            if (_repository.IsKeyExists(dto.Primary_key_table, dto.Primary_key))
            {
                return 0;
            }

            var entity = _mapper.Map<ConfigPrimaryKey>(dto);
            return _repository.Add(entity);
        }

        public int UpdatePrimaryKey(ConfigPrimaryKeyUpdateDto dto)
        {
            var entity = _repository.GetById(dto.Prk_id);
            if (entity == null)
            {
                return 0;
            }

            if (_repository.IsKeyExists(dto.Primary_key_table, dto.Primary_key, dto.Prk_id))
            {
                return 0;
            }

            _mapper.Map(dto, entity);
            return _repository.Update(entity);
        }

        public int DeletePrimaryKey(short prk_id)
        {
            var entity = _repository.GetById(prk_id);
            if (entity == null)
            {
                return 0;
            }
            return _repository.Delete(prk_id);
        }

        public List<string> GetAllTables()
        {
            return _context.sqlSugarClient.DbMaintenance.GetTableInfoList()
                .Where(t => !t.Name.StartsWith("sys") && !t.Name.StartsWith("dt") && !t.Name.StartsWith("__"))
                .Select(t => t.Name)
                .OrderBy(t => t)
                .ToList();
        }

        // 获取表字段 - 使用 _context
        public List<TableFieldDto> GetTableFields(string tableName)
        {
            var result = new List<TableFieldDto>();

            var columns = _context.sqlSugarClient.DbMaintenance.GetColumnInfosByTableName(tableName);
            var configuredKeys = _repository.GetConfiguredKeys(tableName);

            foreach (var column in columns)
            {
                result.Add(new TableFieldDto
                {
                    Name = column.DbColumnName,
                    Comment = column.ColumnDescription ?? column.DbColumnName,
                    IsKeyword = configuredKeys.Contains(column.DbColumnName)
                });
            }

            return result;
        }

        // 批量保存 - 使用 _context
        public int BatchSave(string tableName, List<ConfigPrimaryKeyAddDto> list)
        {
            try
            {
                _context.sqlSugarClient.Ado.BeginTran();

                _repository.DeleteByTable(tableName);

                if (list != null && list.Any())
                {
                    var entities = _mapper.Map<List<ConfigPrimaryKey>>(list);
                    _repository.BatchAdd(entities);
                }

                _context.sqlSugarClient.Ado.CommitTran();
                return list?.Count ?? 0;
            }
            catch (Exception)
            {
                _context.sqlSugarClient.Ado.RollbackTran();
                throw;
            }
        }
    }
}