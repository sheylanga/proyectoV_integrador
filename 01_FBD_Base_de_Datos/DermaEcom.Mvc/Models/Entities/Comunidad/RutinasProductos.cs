using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("rutinas_productos", Schema = "comunidad")]
public partial class RutinasProductos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_rutina_paso")]
    public long IdRutinaPaso { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("es_producto_principal")]
    public bool EsProductoPrincipal { get; set; }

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

    [ForeignKey("IdRutinaPaso")]
    [InverseProperty("RutinasProductosLista")]
    public virtual RutinasPasos IdRutinaPasoNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("RutinasProductosLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
