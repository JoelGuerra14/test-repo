using JBF.Application.Base;
using JBF.Application.DTOs;
using JBF.Domain.Base;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace JBF.Application.Interfaces
{
    public interface IUsuariosRepository : IRepositoryBase<MUsers>
    {
        public Task<OperationResult> SoftDeleteAsync(int id);

        Task<OperationResult> GetOneByConditionAsync(Expression<Func<MUsers, bool>> condition);
    }
}
