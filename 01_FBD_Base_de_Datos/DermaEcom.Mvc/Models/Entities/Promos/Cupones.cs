using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("cupones", Schema = "promos")]
public partial class Cupones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_campania")]
    public long IdCampania { get; set; }

    [Column("codigo_cupon")]
    [StringLength(30)]
    public string CodigoCupon { get; set; } = null!;

    [Column("ID_tipo_descuento")]
    public long IdTipoDescuento { get; set; }

    [Column("valor_descuento", TypeName = "decimal(12, 2)")]
    public decimal ValorDescuento { get; set; }

    [Column("monto_minimo_compra", TypeName = "decimal(12, 2)")]
    public decimal MontoMinimoCompra { get; set; }

    [Column("limite_usos_totales")]
    public int LimiteUsosTotales { get; set; }

    [Column("usos_actuales")]
    public int UsosActuales { get; set; }

    [Column("limite_usos_por_cliente")]
    public int LimiteUsosPorCliente { get; set; }

    [Column("fecha_expiracion", TypeName = "datetime2(3)")]
    public DateTime FechaExpiracion { get; set; }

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

    [ForeignKey("IdCampania")]
    [InverseProperty("CuponesLista")]
    public virtual Campanias IdCampaniaNavigation { get; set; } = null!;

    [ForeignKey("IdTipoDescuento")]
    [InverseProperty("CuponesLista")]
    public virtual TiposDescuento IdTipoDescuentoNavigation { get; set; } = null!;

    [InverseProperty("IdCuponNavigation")]
    public virtual ICollection<ReglasElegibilidadCupon> ReglasElegibilidadCuponLista { get; set; } = new List<ReglasElegibilidadCupon>();

    [InverseProperty("IdCuponNavigation")]
    public virtual ICollection<CuponesCategoriasExcluidas> CuponesCategoriasExcluidasLista { get; set; } = new List<CuponesCategoriasExcluidas>();

    [InverseProperty("IdCuponNavigation")]
    public virtual ICollection<RedencionesCupones> RedencionesCuponesLista { get; set; } = new List<RedencionesCupones>();

}
