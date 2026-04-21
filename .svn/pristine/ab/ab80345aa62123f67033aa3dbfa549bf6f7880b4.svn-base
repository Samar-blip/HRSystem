using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IConfigMajorRepository
    {
        List<ConfigMajor> SelectByMajorKindId(string majorKindId);
        List<ConfigMajor> SelectByMajorKind();
        int AddMajor(ConfigMajor configMajor);
        int DeleteMajor(ConfigMajor configMajorId);
        public string GetMaxMajorId(string majorKindId);
    }
}
