using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("reportes_farmacovigilancia", Schema = "postventa")]
public partial class ReportesFarmacovigilancia
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_cofepris_ram")]
    [StringLength(45)]
    public string FolioCofeprisRam { get; set; } = null!;

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_producto")]
    public long IdProducto { get; set; }

    [Column("ID_lote")]
    public long IdLote { get; set; }

    [Column("sintomas_reaccion_adversa")]
    public string SintomasReaccionAdversa { get; set; } = null!;

    [Column("requirio_atencion_hospitalaria")]
    public bool RequirioAtencionHospitalaria { get; set; }

    [Column("fecha_aparicion_sintomas", TypeName = "date")]
    public DateOnly FechaAparicionSintomas { get; set; }

    [Column("notificado_a_autoridad_sanitaria")]
    public bool NotificadoAAutoridadSanitaria { get; set; }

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

    [ForeignKey("IdCliente")]
    [InverseProperty("ReportesFarmacovigilanciaLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdProducto")]
    [InverseProperty("ReportesFarmacovigilanciaLista")]
    public virtual ProductosMaestros IdProductoNavigation { get; set; } = null!;

    [ForeignKey("IdLote")]
    [InverseProperty("ReportesFarmacovigilanciaLista")]
    public virtual LotesFabricacionSanitaria IdLoteNavigation { get; set; } = null!;

}
