using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlCore;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CreateTableController : ControllerBase
    {
        private readonly SqlSugarUsersContext sqlSugarContext;

        public CreateTableController(SqlSugarUsersContext sqlSugarContext)
        {
            this.sqlSugarContext = sqlSugarContext;
        }


        [HttpPost]
        public IActionResult CreateUsersTable()
        {
            sqlSugarContext.CreateTable();
            return Content("ok");
        }
    }
}
