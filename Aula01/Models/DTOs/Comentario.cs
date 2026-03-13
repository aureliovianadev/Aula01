namespace Aula01.Models.DTOs
{
    using Aula01.Models.Entities;
    using System;

        public class Comentario
        {
            public Guid Id { get; set; }

            public string Texto { get; set; }

            public DateTime DataCriacao { get; set; }

            public Guid TarefaId { get; set; }

            public Guid UsuarioId { get; set; }

            public Tarefa Tarefa { get; set; }

            public Usuario Usuario { get; set; }
        }
    }
}
