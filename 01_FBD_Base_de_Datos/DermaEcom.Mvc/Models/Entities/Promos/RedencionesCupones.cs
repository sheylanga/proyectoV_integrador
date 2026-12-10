using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("redenciones_cupones", Schema = "promos")]
public partial class RedencionesCupones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cupon")]
    public long IdCupon { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("monto_ahorrado", TypeName = "decimal(12, 2)")]
    public decimal MontoAhorrado { get; set; }

    [Column("fecha_aplicacion", TypeName = "datetime2(3)")]
    public DateTime FechaAplicacion { get; set; }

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

    [ForeignKey("IdCupon")]
    [InverseProperty("RedencionesCuponesLista")]
    public virtual Cupones IdCuponNavigation { get; set; } = null!;

    [ForeignKey("IdCliente")]
    [InverseProperty("RedencionesCuponesLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdOrden")]
    [InverseProperty("RedencionesCuponesLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

}
