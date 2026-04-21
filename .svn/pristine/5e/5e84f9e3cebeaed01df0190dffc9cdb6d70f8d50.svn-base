using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IHumanFileDigRepository
    {
        int Add(HumanFileDig entity);
        List<HumanFileDig> GetList(string humanId);
        FenYe<HumanFileDig> GetPageList(int page, int size, string humanId);
    }
}
