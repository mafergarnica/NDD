using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Entidade
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Razão Social")]
        public string RazaoSocial { get; set; }

        [Required]
        public string CNPJ { get; set; }
    }

    public class Empresa : Entidade
    {
        [Required]
        public string ISS { get; set; }

        [Required]
        [Display(Name = "Ramo de Atuação")]
        public string RamoAtuacao { get; set; }
    }

    public class TerceiroSetor : Entidade
    {
        [Required]
        [Display(Name = "Nome da Entidade Social")]
        public string NomeEntidadeSocial { get; set; }
    }
}
