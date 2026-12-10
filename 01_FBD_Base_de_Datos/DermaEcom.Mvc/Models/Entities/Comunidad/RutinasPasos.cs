using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("rutinas_pasos", Schema = "comunidad")]
public partial class RutinasPasos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_rutina")]
    public long IdRutina { get; set; }

    [Column("numero_paso")]
    public int NumeroPaso { get; set; }

    [Column("nombre_fase")]
    [StringLength(60)]
    public string NombreFase { get; set; } = null!;

    [Column("instrucciones_aplicacion")]
    [StringLength(255)]
    public string? InstruccionesAplicacion { get; set; }

    [Column("tiempo_espera_segundos")]
    public int TiempoEsperaSegundos { get; set; }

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

    [ForeignKey("IdRutina")]
    [InverseProperty("RutinasPasosLista")]
    public virtual RutinasBelleza IdRutinaNavigation { get; set; } = null!;

    [InverseProperty("IdRutinaPasoNavigation")]
    public virtual ICollection<RutinasProductos> RutinasProductosLista { get; set; } = new List<RutinasProductos>();

}
