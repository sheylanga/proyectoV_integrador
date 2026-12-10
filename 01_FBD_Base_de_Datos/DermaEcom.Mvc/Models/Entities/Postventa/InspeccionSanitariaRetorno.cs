using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("inspeccion_sanitaria_retorno", Schema = "postventa")]
public partial class InspeccionSanitariaRetorno
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_rma_detalle")]
    public long IdRmaDetalle { get; set; }

    [Column("sello_seguridad_fue_abierto")]
    public bool SelloSeguridadFueAbierto { get; set; }

    [Column("contenido_usado_porcentaje", TypeName = "decimal(4, 1)")]
    public decimal ContenidoUsadoPorcentaje { get; set; }

    [Column("destino_sanitario_autorizado")]
    [StringLength(30)]
    public string DestinoSanitarioAutorizado { get; set; } = null!;

    [Column("dictamen_auditor")]
    [StringLength(250)]
    public string DictamenAuditor { get; set; } = null!;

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

    [ForeignKey("IdRmaDetalle")]
    [InverseProperty("InspeccionSanitariaRetornoLista")]
    public virtual RmaDetalles IdRmaDetalleNavigation { get; set; } = null!;

}
