using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("sesiones_activas", Schema = "seguridad")]
public partial class SesionesActivas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("token_sesion_hash")]
    [StringLength(128)]
    public string TokenSesionHash { get; set; } = null!;

    [Column("direccion_ip")]
    [StringLength(45)]
    public string DireccionIp { get; set; } = null!;

    [Column("user_agent")]
    [StringLength(350)]
    public string UserAgent { get; set; } = null!;

    [Column("fecha_inicio", TypeName = "datetime2(3)")]
    public DateTime FechaInicio { get; set; }

    [Column("fecha_expiracion", TypeName = "datetime2(3)")]
    public DateTime FechaExpiracion { get; set; }

    [Column("revocada")]
    public bool Revocada { get; set; }

    [Column("fecha_revocacion", TypeName = "datetime2(3)")]
    public DateTime? FechaRevocacion { get; set; }

    [Column("motivo_revocacion")]
    [StringLength(100)]
    public string? MotivoRevocacion { get; set; }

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
    [InverseProperty("SesionesActivasLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

}
