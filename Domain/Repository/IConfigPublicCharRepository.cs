using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IConfigPublicCharRepository
    {
        List<ConfigPublicChar> SelectByKind(string attributeKind);
        int TitleByKind(ConfigPublicChar attributeKindId); // 删除
        int Add(ConfigPublicChar entity); // 添加
        bool IsNameExists(string attributeKind, string attributeName);
        public List<ConfigPublicChar> GetAll();
    }
}
