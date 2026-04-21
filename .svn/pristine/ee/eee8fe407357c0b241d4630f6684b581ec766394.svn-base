using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface IPositionRepository
    {
        List<Position> GetAllPosition();
        Position GetPositionById(int positionId);
        List<Position> GetPositionPageList(int page, int pageSize, string positionName, int? status, out int total);
        bool CheckPositionNameExists(string positionName, int? excludeId = null);
        int AddPosition(Position position);
        int UpdatePosition(Position position);
        int UpdatePositionStatus(int positionId, int status);
        int DeletePosition(int positionId);
        bool CheckPositionHasUsers(int positionId);

    }
}
