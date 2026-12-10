using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("mermas_destruccion_sanitaria", Schema = "wms")]
public partial class MermasDestruccionSanitaria
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_acta_destruccion")]
    [StringLength(35)]
    public string FolioActaDestruccion { get; set; } = null!;

    [Column("ID_lote")]
    public long IdLote { get; set; }

    [Column("cantidad_unidades_destruidas")]
    public int CantidadUnidadesDestruidas { get; set; }

    [Column("motivo_sanitario")]
    [StringLength(200)]
    public string MotivoSanitario { get; set; } = null!;

    [Column("empresa_manifiesto_ecologico")]
    [StringLength(120)]
    public string EmpresaManifiestoEcologico { get; set; } = null!;

    [Column("acta_circunstanciada_url")]
    [StringLength(300)]
    public string ActaCircunstanciadaUrl { get; set; } = null!;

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

    [ForeignKey("IdLote")]
    [InverseProperty("MermasDestruccionSanitariaLista")]
    public virtual LotesFabricacionSanitaria IdLoteNavigation { get; set; } = null!;

}
