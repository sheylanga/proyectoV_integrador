using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("incidencias_logisticas", Schema = "envios")]
public partial class IncidenciasLogisticas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_despacho")]
    public long IdDespacho { get; set; }

    [Column("tipo_incidencia")]
    [StringLength(30)]
    public string TipoIncidencia { get; set; } = null!;

    [Column("descripcion_hechos")]
    [StringLength(500)]
    public string DescripcionHechos { get; set; } = null!;

    [Column("indemnizacion_reclamada", TypeName = "decimal(12, 2)")]
    public decimal IndemnizacionReclamada { get; set; }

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

    [ForeignKey("IdDespacho")]
    [InverseProperty("IncidenciasLogisticasLista")]
    public virtual DespachosOrden IdDespachoNavigation { get; set; } = null!;

}
