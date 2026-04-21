using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.PositionService
{
    public interface  IPositionService
    {
        object GetAllPosition();

        PositionListDto GetPositionById(int positionId);

      
        FenYe<PositionListDto> GetPositionPageList(PositionQueryDto query);

     
        int AddPosition(AddPositionDto dto);

     
        int UpdatePosition(UpdatePositionDto dto);

        int UpdatePositionStatus(UpdatePositionStatusDto dto);

        int DeletePosition(int positionId);
    }
}
