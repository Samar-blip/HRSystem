using Domain.Entity;

namespace Application.EngagemajorreleaseService
{
    public interface IEngagemajorreleaseService
    {
        int Add(EngagemajorreleaseAddDto majorRelease);

        List<EngagemajorreleaseSelectDto> Select();
        int Delete(EngagemajorreleaseDeleteDto deleteDto);
        int Update(EngagemajorreleaseUpdateDto updateDto);
        List<EngagemajorreleaseSelectIdDto> Select(int id);
        FenYe<EngagemajorreleaseSelectDto> SelectByPage(int pageIndex, int pageSize);
    }
}
