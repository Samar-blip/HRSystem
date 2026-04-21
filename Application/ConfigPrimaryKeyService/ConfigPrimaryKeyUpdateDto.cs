using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ConfigPrimaryKeyService
{
    public class ConfigPrimaryKeyUpdateDto
    {
        public short Prk_id { get; set; }
        public string Primary_key_table { get; set; }
        public string Primary_key { get; set; }
        public string Key_name { get; set; }
        public bool? Primary_key_status { get; set; }
    
}
}
