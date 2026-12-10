using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("bitacora_seguridad_global", Schema = "auditoria")]
public partial class BitacoraSeguridadGlobal
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_tipo_evento")]
    public long IdTipoEvento { get; set; }

    [Column("ID_usuario")]
    public long? IdUsuario { get; set; }

    [Column("direccion_ip")]
    [StringLength(45)]
    public string DireccionIp { get; set; } = null!;

    [Column("user_agent")]
    [StringLength(350)]
    public string UserAgent { get; set; } = null!;

    [Column("modulo_origen")]
    [StringLength(60)]
    public string ModuloOrigen { get; set; } = null!;

    [Column("descripcion_evento")]
    [StringLength(500)]
    public string DescripcionEvento { get; set; } = null!;

    [Column("firma_integridad_hash")]
    [StringLength(128)]
    public string FirmaIntegridadHash { get; set; } = null!;

    [Column("fecha_evento", TypeName = "datetime2(3)")]
    public DateTime FechaEvento { get; set; }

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

    [ForeignKey("IdTipoEvento")]
    [InverseProperty("BitacoraSeguridadGlobalLista")]
    public virtual TiposEventoSistema IdTipoEventoNavigation { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    [InverseProperty("BitacoraSeguridadGlobalLista")]
    public virtual Usuarios? IdUsuarioNavigation { get; set; }

}
