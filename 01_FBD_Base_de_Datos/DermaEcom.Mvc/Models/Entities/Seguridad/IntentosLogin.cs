using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("intentos_login", Schema = "seguridad")]
public partial class IntentosLogin
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("email_ingresado")]
    [StringLength(150)]
    public string EmailIngresado { get; set; } = null!;

    [Column("ID_usuario")]
    public long? IdUsuario { get; set; }

    [Column("direccion_ip")]
    [StringLength(45)]
    public string DireccionIp { get; set; } = null!;

    [Column("pais_origen_ip")]
    [StringLength(60)]
    public string? PaisOrigenIp { get; set; }

    [Column("user_agent")]
    [StringLength(350)]
    public string UserAgent { get; set; } = null!;

    [Column("resultado")]
    [StringLength(20)]
    public string Resultado { get; set; } = null!;

    [Column("mensaje_detalle")]
    [StringLength(200)]
    public string? MensajeDetalle { get; set; }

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
    [InverseProperty("IntentosLoginLista")]
    public virtual Usuarios? IdUsuarioNavigation { get; set; }

}
