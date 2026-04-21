using Domain.Entity;

namespace Domain.Repository
{
    public interface IMajorChangeRepository
    {
        int Add(MajorChange majorChange);
        FenYe<MajorChange> SelectAll(int PageSize, int PageNum, short check_status);
        FenYe<MajorChange> Query(
            string newFirstKindId, string newFirstKindName,
            string newSecondKindId, string newSecondKindName,
            string newThirdKindId, string newThirdKindName,
            string newMajorKindId, string newMajorKindName,
            string newMajorId, string newMajorName,
            DateTime? startDate, DateTime? endDate,
            int pageNum, int pageSize);

        int Update(MajorChange updateDto);
        MajorChange GetById(int id);
    }
}
