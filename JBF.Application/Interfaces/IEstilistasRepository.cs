using Domain.Entities;
using JBF.Application.Base;
using JBF.Application.DTOs;
using JBF.Domain.Base;
using Microsoft.EntityFrameworkCore;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JBF.Application.Interfaces
{
    public interface IEstilistasRepository : IRepositoryBase<MEstilista>
    {
        Task<OperationResult> SoftDeleteAsync(int id);
    }
}
