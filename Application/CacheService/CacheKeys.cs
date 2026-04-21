namespace Application.CacheService
{
    public static class CacheKeys
    {
        // 薪酬项目
        public const string SalaryItems = "HR_SalaryItems";

        // 机构列表
        public const string FirstKindSelect = "HR_FirstKindSelect";
        public const string SecondKindSelect = "HR_SecondKindSelect_{0}";
        public const string ThirdKindSelect = "HR_ThirdKindSelect_{0}";

        // 当月发放状态
        public const string MonthPaidStatus = "HR_MonthPaid_{0}_{1}_{2}_{3}";
        public const string HasPendingRecord = "HR_Pending_{0}_{1}_{2}_{3}";

        // 薪酬统计
        public const string SalaryStatistics = "HR_SalaryStats_{0}_{1}_{2}";

        // 机构人员列表
        public const string OrgPersonList = "HR_OrgPerson_{0}_{1}_{2}_{3}";

        // ✅ 修正：薪酬发放详情 - 5个参数
        public const string SalaryRegisterDetail = "HR_SalaryRegisterDetail_{0}_{1}_{2}_{3}_{4}";
        // {0}=level, {1}=orgId, {2}=firstKindId, {3}=secondKindId, {4}=thirdKindId

        // 人员详情
        public const string OrgPersonDetail = "HR_OrgPersonDetail_{0}";

        // 过期时间
        public static readonly TimeSpan ShortExpiry = TimeSpan.FromMinutes(1);
        public static readonly TimeSpan MediumExpiry = TimeSpan.FromMinutes(30);
        public static readonly TimeSpan LongExpiry = TimeSpan.FromHours(2);
    }
}