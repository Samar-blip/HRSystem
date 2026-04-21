namespace Application.CacheService
{
    public static class CacheKeyHelper
    {
        private const string Prefix = "HR";

        public static string SalaryItems() => $"{Prefix}_SalaryItems";
        public static string FirstKindSelect() => $"{Prefix}_FirstKindSelect";
        public static string SecondKindSelect(string firstKindId) => $"{Prefix}_SecondKindSelect_{firstKindId ?? "all"}";
        public static string ThirdKindSelect(string secondKindId) => $"{Prefix}_ThirdKindSelect_{secondKindId ?? "all"}";
        public static string MonthPaidStatus(string firstKindId, string secondKindId, string thirdKindId, string yearMonth) =>
            $"{Prefix}_MonthPaid_{firstKindId ?? ""}_{secondKindId ?? ""}_{thirdKindId ?? ""}_{yearMonth}";
        public static string HasPendingRecord(string firstKindId, string secondKindId, string thirdKindId, string yearMonth) =>
            $"{Prefix}_Pending_{firstKindId ?? ""}_{secondKindId ?? ""}_{thirdKindId ?? ""}_{yearMonth}";
        public static string SalaryStatistics(string level, int page, int size) => $"{Prefix}_SalaryStats_{level ?? "all"}_{page}_{size}";
        public static string OrgPersonList(string level, string orgId, int page, int size) => $"{Prefix}_OrgPerson_{level ?? "all"}_{orgId ?? "all"}_{page}_{size}";
        public static string SalaryRegisterDetail(string level, string orgId, string firstKindId, string secondKindId, string thirdKindId) =>
            $"{Prefix}_SalaryRegisterDetail_{level ?? "all"}_{orgId ?? "all"}_{firstKindId ?? "all"}_{secondKindId ?? "all"}_{thirdKindId ?? "all"}";
        public static string OrgPersonDetail(string humanId) => $"{Prefix}_OrgPersonDetail_{humanId}";

        public static string AllSalaryStats() => $"{Prefix}_SalaryStats_*";
        public static string AllOrgPerson() => $"{Prefix}_OrgPerson_*";
        public static string AllSalaryRegisterDetail() => $"{Prefix}_SalaryRegisterDetail_*";
    }
}