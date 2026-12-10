using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("intentos_entrega_fallidos", Schema = "envios")]
public partial class IntentosEntregaFallidos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_despacho")]
    public long IdDespacho { get; set; }

    [Column("numero_visita")]
    public int NumeroVisita { get; set; }

    [Column("motivo_no_entrega")]
    [StringLength(150)]
    public string MotivoNoEntrega { get; set; } = null!;

    [Column("fecha_intento", TypeName = "datetime2(3)")]
    public DateTime FechaIntento { get; set; }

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
    [InverseProperty("IntentosEntregaFallidosLista")]
    public virtual DespachosOrden IdDespachoNavigation { get; set; } = null!;

}
