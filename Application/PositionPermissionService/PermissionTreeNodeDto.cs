using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.PositionPermissionService
{
    public class PermissionTreeNodeDto
    {
        public int Fp_id { get; set; }
        public string Fp_name { get; set; }
        public string Fp_path { get; set; }
        public int Fp_parentid { get; set; }
        public List<PermissionTreeNodeDto> Children { get; set; } = new List<PermissionTreeNodeDto>();
    }
}
