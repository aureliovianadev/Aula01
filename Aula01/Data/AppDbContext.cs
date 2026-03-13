using Aula01.Models.DTOs;
using Aula01.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aula01.Data
{
    public class AppDbContext : DbContext
    {
        // Informar a model para o nosso contexto 
        // E como ela irá ser criada ao executar 
        // as migrations
        public AppDbContext(DbContextOptions options)
        : base(options) { }

   
        public DbSet<Tarefa> Tarefas { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Comentario> Comentarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Usuario) // Uma Tarefa tem um Usuário
                .WithMany(u => u.Tarefas) // Um Usuário tem MUITAS Tarefas
                .HasForeignKey(t => t.UsuarioId) // A Chave estrangeira
                .OnDelete(DeleteBehavior.Cascade); //Se deletar o usuário, as tarefas somem

            base.OnModelCreating(modelBuilder);
        }

    }
}