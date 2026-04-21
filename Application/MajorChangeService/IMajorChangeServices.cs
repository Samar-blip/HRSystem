using Domain.Entity;

namespace Application.MajorChangeService
{
    public interface IMajorChangeServices
    {
        int Add(MajorChangeAddDto addDto);
        FenYe<MajorChangeSelectDto> SelectAll(int PageSize, int PageNum);
        FenYe<MajorChangeSelectDto> Query(
            string newFirstKindId, string newFirstKindName,
            string newSecondKindId, string newSecondKindName,
            string newThirdKindId, string newThirdKindName,
            string newMajorKindId, string newMajorKindName,
            string newMajorId, string newMajorName,
            DateTime? startDate, DateTime? endDate,
            int pageNum, int pageSize);
        int Update(MajorChangeUpdateDto updateDto);
        MajorChangeSelectDto GetById(int id);

    }
}
