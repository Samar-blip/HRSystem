using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigPublicCharService
{
    public interface IConfigPublicCharService
    {
        List<ConfigPublicCharSelectDto> SelectByKind(string attributeKind);
        int DeleteByKind(ConfigPublicCharDeleteTitleDto attributeKindId);
        int AddPublicChar(ConfigPublicCharAddDto dto); // 添加
        List<ConfigPublicCharDto> GetAll();
    }
}
