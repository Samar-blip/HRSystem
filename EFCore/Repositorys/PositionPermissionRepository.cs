using Domain.Entity;
using Domain.Repository;
using SqlCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFCore.Repositorys
{
    public class PositionPermissionRepository : IPositionPermissionRepository
    {
        private readonly SqlSugarUsersContext _context;

        public PositionPermissionRepository(SqlSugarUsersContext context)
        {
            _context = context;
        }

        public List<FunctionPermission> GetPermissionsByPositionId(int positionId)
        {
            return _context.sqlSugarClient.Queryable<FunctionPermission>()
                .LeftJoin<PositionPermission>((fp, pp) => fp.Fp_id == pp.Fp_id)
                .Where((fp, pp) => pp.P_id == positionId)
                .Select((fp, pp) => fp)
                .ToList();
        }

        public List<FunctionPermission> GetMenuTreeByPositionId(int positionId)
        {
            // 1. 获取该职位所有权限，并去重
            var allPermissions = GetPermissionsByPositionId(positionId)
                .GroupBy(p => p.Fp_id)
                .Select(g => g.First())
                .ToList();

            if (allPermissions == null || !allPermissions.Any())
            {
                return new List<FunctionPermission>();
            }

            // 2. 构建字典，避免重复添加
            var dict = new Dictionary<int, FunctionPermission>();
            var roots = new List<FunctionPermission>();

            // 先将所有菜单放入字典
            foreach (var permission in allPermissions)
            {
                if (!dict.ContainsKey(permission.Fp_id))
                {
                    permission.Children = new List<FunctionPermission>();
                    dict.Add(permission.Fp_id, permission);
                }
            }

            // 3. 构建父子关系
            foreach (var permission in allPermissions)
            {
                if (permission.Fp_parentid == 0)
                {
                    // 一级菜单，避免重复添加
                    if (!roots.Any(r => r.Fp_id == permission.Fp_id))
                    {
                        roots.Add(permission);
                    }
                }
                else
                {
                    // 子菜单
                    if (dict.ContainsKey(permission.Fp_parentid))
                    {
                        var parent = dict[permission.Fp_parentid];
                        if (parent.Children == null)
                        {
                            parent.Children = new List<FunctionPermission>();
                        }
                        // 避免重复添加
                        if (!parent.Children.Any(c => c.Fp_id == permission.Fp_id))
                        {
                            parent.Children.Add(permission);
                        }
                    }
                }
            }

            // 4. 递归排序
            SortMenuChildren(roots);

            // 5. 返回排序后的一级菜单
            return roots.OrderBy(r => r.Fp_id).ToList();
        }

        private void SortMenuChildren(List<FunctionPermission> menus)
        {
            if (menus == null) return;

            foreach (var menu in menus)
            {
                if (menu.Children != null && menu.Children.Any())
                {
                    menu.Children = menu.Children.OrderBy(c => c.Fp_id).ToList();
                    SortMenuChildren(menu.Children);
                }
            }
        }

          public List<FunctionPermission> GetAllPermissions()
        {
            return _context.sqlSugarClient.Queryable<FunctionPermission>()
                .OrderBy(p => p.Fp_id)
                .ToList();
        }

        public List<int> GetPermissionIdsByPositionId(int positionId)
        {
            return _context.sqlSugarClient.Queryable<PositionPermission>()
                .Where(pp => pp.P_id == positionId)
                .Select(pp => pp.Fp_id)
                .ToList();
        }

 

        public int SavePositionPermissions(int positionId, List<int> permissionIds)
        {
            var db = _context.sqlSugarClient;
            
            // 开启事务
            db.Ado.BeginTran();
            
            try
            {
                // 1. 删除原有权限
                db.Deleteable<PositionPermission>()
                    .Where(pp => pp.P_id == positionId)
                    .ExecuteCommand();
                
                // 2. 添加新权限
                if (permissionIds != null && permissionIds.Count > 0)
                {
                    var permissions = permissionIds.Select(fpId => new PositionPermission
                    {
                        P_id = positionId,
                        Fp_id = fpId
                    }).ToList();
                    
                    db.Insertable(permissions).ExecuteCommand();
                }
                
                db.Ado.CommitTran();
                return 1;
            }
            catch
            {
                db.Ado.RollbackTran();
                return 0;
            }
        }

        public int DeletePermissionsByPositionId(int positionId)
        {
            var db = _context.sqlSugarClient;
            var result = db.Deleteable<PositionPermission>()
                .Where(pp => pp.P_id == positionId)
                .ExecuteCommand();
            return result > 0 ? 1 : 0;
        }

        public int AddPositionPermission(PositionPermission permission)
        {
            var db = _context.sqlSugarClient;
            var result = db.Insertable(permission).ExecuteCommand();
            return result > 0 ? 1 : 0;
        }

        public int AddPositionPermissions(List<PositionPermission> permissions)
        {
            var db = _context.sqlSugarClient;
            var result = db.Insertable(permissions).ExecuteCommand();
            return result > 0 ? 1 : 0;
        }
    }
}