namespace Aula01.Models.DTOs
{
    public class ComentarioCreateDto
    {
        public string Texto { get; set; }

        public Guid UsuarioId { get; set; }
    }
}