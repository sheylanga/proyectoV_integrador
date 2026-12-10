using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("recepciones_mercancia", Schema = "compras")]
public partial class RecepcionesMercancia
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_recepcion")]
    [StringLength(35)]
    public string FolioRecepcion { get; set; } = null!;

    [Column("ID_orden_compra")]
    public long IdOrdenCompra { get; set; }

    [Column("numero_remision_proveedor")]
    [StringLength(60)]
    public string NumeroRemisionProveedor { get; set; } = null!;

    [Column("fecha_ingreso_muelle", TypeName = "datetime2(3)")]
    public DateTime FechaIngresoMuelle { get; set; }

    [Column("observaciones_chofer_transporte")]
    [StringLength(250)]
    public string? ObservacionesChoferTransporte { get; set; }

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

    [ForeignKey("IdOrdenCompra")]
    [InverseProperty("RecepcionesMercanciaLista")]
    public virtual OrdenesCompra IdOrdenCompraNavigation { get; set; } = null!;

    [InverseProperty("IdRecepcionNavigation")]
    public virtual ICollection<RecepcionesDetalles> RecepcionesDetallesLista { get; set; } = new List<RecepcionesDetalles>();

}
