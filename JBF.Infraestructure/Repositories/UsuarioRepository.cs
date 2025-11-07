using Domain.Entities;
using JBF.Application.Interfaces;
using JBF.Domain.Base;
using JBF.Persistence.Base;
using JBF.Persistence.BD;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace JBF.Persistence.Repositories
{
    public class UsuarioRepository : RepositoryBase<MUsers>, IUsuariosRepository
    {
        //Objetos y contextos de la bd
        private readonly Context _context;
        private readonly ILogger<UsuarioRepository> _logger;

        public UsuarioRepository(Context context, ILogger<UsuarioRepository> logger) : base(context)
        {
            this._context = context;
            this._logger = logger;
        }

        public async override Task<OperationResult> GetbyIdasync(int id)
        {
            try
            {
                _logger.LogInformation($"Intentando recuperando usuario...");

                var traerUsuario = await base.GetbyIdasync(id);

                if (!traerUsuario.IsSuccess)
                {
                    _logger.LogError($"Error al enontrar perfil de usuario con {id}");
                }

                return OperationResult.Success($"usuario con id {id} recuperado con exito", traerUsuario.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al recuperar usuario: {ex.Message}");
                return OperationResult.Failure($"Ocurrio un error al recuperar usuario con id {id}: {ex.Message}");
            }
        }

        public async override Task<OperationResult> GetAllasync()
        {
            try
            {
                _logger.LogInformation($"Intentando recuperar todos los usuarios...");

                var traerUsuarios = await _context.Usuarios
                    .Where(s => !s.IsDeleted)
                    .AsNoTracking()
                    .ToListAsync();


                //AGREGAR EL SOFT DELETE
                //_logger.LogInformation($"Se recuperaron {} registros de estilistas");
                return OperationResult.Success("Usuarios recuperados con exito", traerUsuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al recuperar todos los usuarios: {ex.Message}");
                return OperationResult.Failure($"Ocurrio un error al recuperar todos los usuarios: {ex.Message}");
            }
        }

        public async override Task<OperationResult> Createasync(MUsers usuario)
        {
            try
            {
                _logger.LogInformation($"Intentando crear usuario...");

                var resultado = await base.Createasync(usuario);

                if (!resultado.IsSuccess)
                {
                    _logger.LogError("Error al crear perfil de usuario");
                }

                _logger.LogInformation("Perfil de usuario creado");
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al guardar los datos: {ex.Message}");
                return OperationResult.Failure($"Ocurrio un error al actualizar los datos: {ex.Message}");
            }
        }

        public async override Task<OperationResult> Updateasync(MUsers usuario)
        {
            try
            {
                _logger.LogInformation($"Intentando actualizar informacion de usuario...");

                var resultado = await base.Updateasync(usuario);
                if (!resultado.IsSuccess)
                {
                    return resultado;
                }

                _logger.LogInformation("Perfil de usuario actualizado");
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al actualizar los datos: {ex.Message}");
                return OperationResult.Failure($"Ocurrio un error al actualizar los datos: {ex.Message}");
            }
        }

        async Task<OperationResult> IUsuariosRepository.SoftDeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation($"Procesando soft delete usuario con ID  {id}");

                var usuario = await _context.Set<MUsers>()
                    .FirstOrDefaultAsync(e => e.ID_User == id);

                if (usuario == null)
                {
                    return OperationResult.Failure($"No se encontro el usuario con ID {id}");
                }

                usuario.IsDeleted = true;
                _context.Entry(usuario).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Usuario con ID {id} marcado como eliminado (soft delete)");
                return OperationResult.Success("Usuario eliminado (soft delete)", usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al realizar soft delete del usuario: {ex.Message}");
                return OperationResult.Failure($"Error al realizar soft delete: {ex.Message}");
            }
        }

        public async Task<OperationResult> GetOneByConditionAsync(Expression<Func<MUsers, bool>> condition)
        {
            try
            {
                // Usamos _context (de la clase base o de esta clase)
                // para buscar solo en la tabla de Usuarios.
                var data = await _context.Usuarios
                                         .FirstOrDefaultAsync(condition);

                if (data == null)
                {
                    return OperationResult.Failure("Registro no encontrado o condición no cumplida.");
                }

                return OperationResult.Success("Registro obtenido con éxito.", data);
            }
            catch (Exception ex)
            {
                return OperationResult.Failure($"Error al obtener por condición: {ex.Message}");
            }
        }

    }
}
