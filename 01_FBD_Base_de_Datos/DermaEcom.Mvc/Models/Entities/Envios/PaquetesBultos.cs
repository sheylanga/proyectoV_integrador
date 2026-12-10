using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("paquetes_bultos", Schema = "envios")]
public partial class PaquetesBultos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_despacho")]
    public long IdDespacho { get; set; }

    [Column("codigo_bulto")]
    [StringLength(40)]
    public string CodigoBulto { get; set; } = null!;

    [Column("peso_bruto_kg", TypeName = "decimal(6, 2)")]
    public decimal PesoBrutoKg { get; set; }

    [Column("alto_cm", TypeName = "decimal(5, 1)")]
    public decimal AltoCm { get; set; }

    [Column("ancho_cm", TypeName = "decimal(5, 1)")]
    public decimal AnchoCm { get; set; }

    [Column("largo_cm", TypeName = "decimal(5, 1)")]
    public decimal LargoCm { get; set; }

    [Column("peso_volumetrico_kg", TypeName = "decimal(10, 2)")]
    public decimal? PesoVolumetricoKg { get; set; }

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
    [InverseProperty("PaquetesBultosLista")]
    public virtual DespachosOrden IdDespachoNavigation { get; set; } = null!;

    [InverseProperty("IdPaqueteBultoNavigation")]
    public virtual ICollection<PaquetesContenidoLotes> PaquetesContenidoLotesLista { get; set; } = new List<PaquetesContenidoLotes>();

    [InverseProperty("IdPaqueteBultoNavigation")]
    public virtual ICollection<GuiasRastreo> GuiasRastreoLista { get; set; } = new List<GuiasRastreo>();

}
