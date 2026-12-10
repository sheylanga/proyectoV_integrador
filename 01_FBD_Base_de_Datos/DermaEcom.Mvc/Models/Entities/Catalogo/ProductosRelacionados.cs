using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("productos_relacionados", Schema = "catalogo")]
public partial class ProductosRelacionados
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_producto_origen")]
    public long IdProductoOrigen { get; set; }

    [Column("ID_producto_destino")]
    public long IdProductoDestino { get; set; }

    [Column("tipo_relacion")]
    [StringLength(30)]
    public string TipoRelacion { get; set; } = null!;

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

    [ForeignKey("IdProductoOrigen")]
    [InverseProperty("ProductosRelacionadosProductoOrigen")]
    public virtual ProductosMaestros IdProductoOrigenNavigation { get; set; } = null!;

    [ForeignKey("IdProductoDestino")]
    [InverseProperty("ProductosRelacionadosProductoDestino")]
    public virtual ProductosMaestros IdProductoDestinoNavigation { get; set; } = null!;

}
