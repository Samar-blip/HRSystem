using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigMajorService
{
    public interface IConfigMajorService
    {
        List<ConfigMajorSelectDto> SelectByMajorKindId(string majorKindId);
        List<ConfigMajorDto> SelectByMajorKind();
        int AddMajor(ConfigMajorAddDto configMajor);
        int DeleteMajor(ConfigMajorDeleteDto configMajorId);
        string GenerateMajorId(string majorKindId);
    }
}
