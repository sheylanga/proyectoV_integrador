using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("registros_sanitarios_cofepris", Schema = "catalogo")]
public partial class RegistrosSanitariosCofepris
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_producto")]
    public long IdProducto { get; set; }

    [Column("numero_registro_sanitario")]
    [StringLength(60)]
    public string NumeroRegistroSanitario { get; set; } = null!;

    [Column("folio_ingreso_tramite")]
    [StringLength(60)]
    public string FolioIngresoTramite { get; set; } = null!;

    [Column("fecha_emision", TypeName = "date")]
    public DateOnly FechaEmision { get; set; }

    [Column("fecha_vencimiento", TypeName = "date")]
    public DateOnly FechaVencimiento { get; set; }

    [Column("estatus_regulatorio")]
    [StringLength(30)]
    public string EstatusRegulatorio { get; set; } = null!;

    [Column("documento_oficial_url")]
    [StringLength(300)]
    public string DocumentoOficialUrl { get; set; } = null!;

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

    [ForeignKey("IdProducto")]
    [InverseProperty("RegistrosSanitariosCofeprisLista")]
    public virtual ProductosMaestros IdProductoNavigation { get; set; } = null!;

}
