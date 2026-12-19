using System.ComponentModel.DataAnnotations;

namespace M1S307.Models;

public class Cliente
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Correo { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
