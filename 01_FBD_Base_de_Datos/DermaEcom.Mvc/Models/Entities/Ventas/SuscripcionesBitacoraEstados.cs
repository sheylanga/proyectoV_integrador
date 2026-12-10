using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("suscripciones_bitacora_estados", Schema = "ventas")]
public partial class SuscripcionesBitacoraEstados
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_suscripcion_cliente")]
    public long IdSuscripcionCliente { get; set; }

    [Column("estado_anterior")]
    [StringLength(20)]
    public string EstadoAnterior { get; set; } = null!;

    [Column("estado_nuevo")]
    [StringLength(20)]
    public string EstadoNuevo { get; set; } = null!;

    [Column("motivo_cambio")]
    [StringLength(255)]
    public string MotivoCambio { get; set; } = null!;

    [Column("fecha_cambio", TypeName = "datetime2(3)")]
    public DateTime FechaCambio { get; set; }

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
    [InverseProperty("SuscripcionesBitacoraEstadosLista")]
    public virtual SuscripcionesCliente IdSuscripcionClienteNavigation { get; set; } = null!;

}
