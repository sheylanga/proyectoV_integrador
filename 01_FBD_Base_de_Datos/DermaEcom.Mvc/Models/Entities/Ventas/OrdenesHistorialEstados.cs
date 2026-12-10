using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_historial_estados", Schema = "ventas")]
public partial class OrdenesHistorialEstados
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("ID_estado_orden")]
    public long IdEstadoOrden { get; set; }

    [Column("comentario_operativo")]
    [StringLength(300)]
    public string ComentarioOperativo { get; set; } = null!;

    [Column("fecha_registro", TypeName = "datetime2(3)")]
    public DateTime FechaRegistro { get; set; }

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

    [ForeignKey("IdOrden")]
    [InverseProperty("OrdenesHistorialEstadosLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

    [ForeignKey("IdEstadoOrden")]
    [InverseProperty("OrdenesHistorialEstadosLista")]
    public virtual EstadosOrden IdEstadoOrdenNavigation { get; set; } = null!;

}
