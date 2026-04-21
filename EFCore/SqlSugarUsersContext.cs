using Domain.Entity;
using SqlSugar;

namespace SqlCore
{
    public class SqlSugarUsersContext
    {
        public readonly ISqlSugarClient sqlSugarClient;

        public SqlSugarUsersContext(ISqlSugarClient sqlSugarClient)
        {
            this.sqlSugarClient = sqlSugarClient;
        }

        public void CreateTable()
        {
            sqlSugarClient.DbMaintenance.CreateDatabase();

            sqlSugarClient.CodeFirst.SetStringDefaultLength(100)
               .InitTables(new Type[]
                {
                    // 基础配置表
                    typeof(Users),
                    typeof(Position),
                    typeof(FunctionPermission),
                    typeof(PositionPermission),
                    typeof(ConfigFileFirstKind),
                    typeof(ConfigFileSecondKind),
                    typeof(ConfigFileThirdKind),
                    typeof(ConfigQuestionFirstKind),
                    typeof(ConfigQuestionSecondKind),
                    typeof(ConfigPublicChar),
                    typeof(ConfigPrimaryKey),
                    typeof(ConfigMajorKind),
                    typeof(ConfigMajor),
                    
                    // 人力资源档案表
                    typeof(HumanFile),
                    typeof(HumanFileDig),
                    
                    // 薪酬相关表
                    typeof(SalaryStandard),
                    typeof(SalaryStandardDetails),
                    typeof(SalaryGrant),
                    typeof(SalaryGrantDetails),
                    
                    // 激励和培训表
                    typeof(Bonus),
                    typeof(Training),
                    
                    // 调动表
                    typeof(MajorChange),
                    
                    // 招聘相关表
                    typeof(EngageMajorRelease),
                    typeof(EngageExam),
                    typeof(EngageExamDetails),
                    typeof(EngageSubjects),
                    typeof(EngageAnswer),
                    typeof(EngageAnswerDetails),
                    typeof(EngageResume),
                    typeof(EngageInterview)
                });
        }
    }
}
