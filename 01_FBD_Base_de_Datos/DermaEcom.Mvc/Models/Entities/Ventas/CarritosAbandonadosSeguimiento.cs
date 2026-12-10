using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("carritos_abandonados_seguimiento", Schema = "ventas")]
public partial class CarritosAbandonadosSeguimiento
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_carrito")]
    public long IdCarrito { get; set; }

    [Column("correo_recordatorio_enviado")]
    public bool CorreoRecordatorioEnviado { get; set; }

    [Column("fecha_envio_recordatorio", TypeName = "datetime2(3)")]
    public DateTime? FechaEnvioRecordatorio { get; set; }

    [Column("recuperado")]
    public bool Recuperado { get; set; }

    [Column("monto_estimado_recuperable", TypeName = "decimal(12, 2)")]
    public decimal MontoEstimadoRecuperable { get; set; }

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

    [ForeignKey("IdCarrito")]
    [InverseProperty("CarritosAbandonadosSeguimientoLista")]
    public virtual Carritos IdCarritoNavigation { get; set; } = null!;

}
