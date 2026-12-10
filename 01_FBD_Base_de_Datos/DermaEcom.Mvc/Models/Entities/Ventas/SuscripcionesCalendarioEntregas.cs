using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("suscripciones_calendario_entregas", Schema = "ventas")]
public partial class SuscripcionesCalendarioEntregas
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_suscripcion_cliente")]
    public long IdSuscripcionCliente { get; set; }

    [Column("fecha_programada_despacho", TypeName = "date")]
    public DateOnly FechaProgramadaDespacho { get; set; }

    [Column("numero_ciclo_periodo")]
    public int NumeroCicloPeriodo { get; set; }

    [Column("estado_despacho")]
    [StringLength(30)]
    public string EstadoDespacho { get; set; } = null!;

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

    [ForeignKey("IdSuscripcionCliente")]
    [InverseProperty("SuscripcionesCalendarioEntregasLista")]
    public virtual SuscripcionesCliente IdSuscripcionClienteNavigation { get; set; } = null!;

}
