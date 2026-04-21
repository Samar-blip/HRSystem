using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigFileThirdKindService
{
    public class ConfigFileThirdKindUpdateDto
    {
        public short Ftk_id { get; set; }
        public string First_kind_id { get; set; }
        public string First_kind_name { get; set; }
        public string Second_kind_id { get; set; }
        public string Second_kind_name { get; set; }
        public string Third_kind_id { get; set; }
        public string Third_kind_name { get; set; }
        public string Third_kind_sale_id { get; set; }
        public string Third_kind_is_retail { get; set; }
    }
}
