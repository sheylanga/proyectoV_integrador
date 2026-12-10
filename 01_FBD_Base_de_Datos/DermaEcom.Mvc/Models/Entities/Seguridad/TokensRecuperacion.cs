using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tokens_recuperacion", Schema = "seguridad")]
public partial class TokensRecuperacion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("token_hash")]
    [StringLength(128)]
    public string TokenHash { get; set; } = null!;

    [Column("tipo_token")]
    [StringLength(30)]
    public string TipoToken { get; set; } = null!;

    [Column("fecha_expiracion", TypeName = "datetime2(3)")]
    public DateTime FechaExpiracion { get; set; }

    [Column("utilizado")]
    public bool Utilizado { get; set; }

    [Column("fecha_utilizacion", TypeName = "datetime2(3)")]
    public DateTime? FechaUtilizacion { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("fecha_creacion", TypeName = "datetime2(3)")]
    public DateTime FechaCreacion { get; set; }

    [Column("creado_por")]
    public long CreadoPor { get; set; }

    [Column("fecha_modificacion", TypeName = "datetime2(3)")]
    public DateTime? FechaModificacion { get; set; }

    [Column("modificado_por")]
    public long? ModificadoPor { get; set; }

    [Column("fecha_baja", TypeName = "datetime2(3)")]
    public DateTime? FechaBaja { get; set; }

    [Column("eliminado_por")]
    public long? EliminadoPor { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("TokensRecuperacionLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

}
