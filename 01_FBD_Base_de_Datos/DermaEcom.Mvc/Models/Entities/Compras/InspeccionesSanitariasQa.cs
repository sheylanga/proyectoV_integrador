using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("inspecciones_sanitarias_qa", Schema = "compras")]
public partial class InspeccionesSanitariasQa
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_recepcion_detalle")]
    public long IdRecepcionDetalle { get; set; }

    [Column("sellos_sanitarios_intactos")]
    public bool SellosSanitariosIntactos { get; set; }

    [Column("empaque_sin_derrames")]
    public bool EmpaqueSinDerrames { get; set; }

    [Column("codigo_lote_laboratorio")]
    [StringLength(50)]
    public string CodigoLoteLaboratorio { get; set; } = null!;

    [Column("fecha_caducidad_impresa", TypeName = "date")]
    public DateOnly FechaCaducidadImpresa { get; set; }

    [Column("dictamen_qa")]
    [StringLength(20)]
    public string DictamenQa { get; set; } = null!;

    [Column("justificacion_sanitaria")]
    [StringLength(300)]
    public string JustificacionSanitaria { get; set; } = null!;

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

    [ForeignKey("IdRecepcionDetalle")]
    [InverseProperty("InspeccionesSanitariasQaLista")]
    public virtual RecepcionesDetalles IdRecepcionDetalleNavigation { get; set; } = null!;

}
