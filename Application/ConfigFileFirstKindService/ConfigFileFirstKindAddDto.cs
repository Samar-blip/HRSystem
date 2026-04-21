using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileFirstKindService
{
    /// <summary>
    /// 添加I级机构
    /// </summary>
    public class ConfigFileFirstKindAddDto
    {
        public string First_kind_id { get; set; }
        public string First_kind_name { get; set; }
        public string First_kind_salary_id { get; set; }
        public string First_kind_sale_id { get; set; }
    }
}
