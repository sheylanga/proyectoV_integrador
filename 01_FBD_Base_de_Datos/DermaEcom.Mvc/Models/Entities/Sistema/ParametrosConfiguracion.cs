using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("parametros_configuracion", Schema = "sistema")]
public partial class ParametrosConfiguracion
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("clave_parametro")]
    [StringLength(60)]
    public string ClaveParametro { get; set; } = null!;

    [Column("valor_parametro")]
    [StringLength(500)]
    public string ValorParametro { get; set; } = null!;

    [Column("tipo_dato")]
    [StringLength(20)]
    public string TipoDato { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(250)]
    public string Descripcion { get; set; } = null!;

    [Column("es_modificable_en_caliente")]
    public bool EsModificableEnCaliente { get; set; }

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

    [ForeignKey("CreadoPor")]
    [InverseProperty("ParametrosConfiguracionLista")]
    public virtual Usuarios CreadoPorNavigation { get; set; } = null!;

}
