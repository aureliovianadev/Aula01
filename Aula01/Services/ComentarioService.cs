using Aula01.Data;
using Aula01.Models.DTOs;
using Aula01.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aula01.Services
{
    public class ComentarioService
    {
        private readonly AppDbContext _context;

        public ComentarioService(AppDbContext context)
        {
            _context = context;
        }

        // Adicionar comentário
        public async Task<Comentario> AdicionarComentario(Guid tarefaId, ComentarioCreateDto dto)
        {
            var comentario = new Comentario
            {
                Id = Guid.NewGuid(),
                Texto = dto.Texto,
                DataCriacao = DateTime.Now,
                TarefaId = tarefaId,
                UsuarioId = dto.UsuarioId
            };

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return comentario;
        }

        // Listar comentários da tarefa
        public async Task<List<ComentarioResponseDto>> ListarComentarios(Guid tarefaId)
        {
            return await _context.Comentarios
                .Where(c => c.TarefaId == tarefaId)
                .Include(c => c.Usuario)
                .Select(c => new ComentarioResponseDto
                {
                    Texto = c.Texto,
                    DataCriacao = c.DataCriacao,
                    NomeUsuario = c.Usuario.Nome
                })
                .ToListAsync();
        }
    }
}