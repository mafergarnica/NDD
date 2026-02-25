using System;
using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Documento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nome do Arquivo")]
        public string NomeArquivo { get; set; }

        [Required]
        public string Caminho { get; set; }

        [Required]
        [Display(Name = "Data de Criação")]
        public DateTime DataCriacao { get; set; }

        [Required]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; }

        [Required]
        public string Responsavel { get; set; }
    }

    public class DocumentoTemporario : Documento
    {
        [Required]
        [Display(Name = "Tempo de Armazenamento (meses)")]
        public int TempoArmazenamento { get; set; }
    }

    public class DocumentoDefinitivo : Documento
    {
        [Required]
        [Display(Name = "Tipo de Arquivo")]
        public string TipoArquivo { get; set; }
    }
}
