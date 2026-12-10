using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("lotes_fabricacion_sanitaria", Schema = "wms")]
public partial class LotesFabricacionSanitaria
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("numero_lote_fabricante")]
    [StringLength(60)]
    public string NumeroLoteFabricante { get; set; } = null!;

    [Column("fecha_fabricacion", TypeName = "date")]
    public DateOnly FechaFabricacion { get; set; }

    [Column("fecha_caducidad", TypeName = "date")]
    public DateOnly FechaCaducidad { get; set; }

    [Column("certificado_calidad_lote_url")]
    [StringLength(300)]
    public string CertificadoCalidadLoteUrl { get; set; } = null!;

    [Column("cuarentena_sanitaria")]
    public bool CuarentenaSanitaria { get; set; }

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

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("LotesFabricacionSanitariaLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<InventarioLotesUbicacion> InventarioLotesUbicacionLista { get; set; } = new List<InventarioLotesUbicacion>();

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<AlertasCaducidadProxima> AlertasCaducidadProximaLista { get; set; } = new List<AlertasCaducidadProxima>();

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<MermasDestruccionSanitaria> MermasDestruccionSanitariaLista { get; set; } = new List<MermasDestruccionSanitaria>();

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<TransferenciasDetalles> TransferenciasDetallesLista { get; set; } = new List<TransferenciasDetalles>();

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<PaquetesContenidoLotes> PaquetesContenidoLotesLista { get; set; } = new List<PaquetesContenidoLotes>();

    [InverseProperty("IdLoteNavigation")]
    public virtual ICollection<ReportesFarmacovigilancia> ReportesFarmacovigilanciaLista { get; set; } = new List<ReportesFarmacovigilancia>();

}
