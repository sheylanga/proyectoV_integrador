using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("transferencias_almacenes", Schema = "wms")]
public partial class TransferenciasAlmacenes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_transferencia")]
    [StringLength(35)]
    public string FolioTransferencia { get; set; } = null!;

    [Column("ID_almacen_origen")]
    public long IdAlmacenOrigen { get; set; }

    [Column("ID_almacen_destino")]
    public long IdAlmacenDestino { get; set; }

    [Column("estado_transferencia")]
    [StringLength(20)]
    public string EstadoTransferencia { get; set; } = null!;

    [Column("fecha_despacho", TypeName = "datetime2(3)")]
    public DateTime? FechaDespacho { get; set; }

    [Column("fecha_arribo", TypeName = "datetime2(3)")]
    public DateTime? FechaArribo { get; set; }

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

    [ForeignKey("IdAlmacenOrigen")]
    [InverseProperty("TransferenciasAlmacenesAlmacenOrigen")]
    public virtual AlmacenesCedis IdAlmacenOrigenNavigation { get; set; } = null!;

    [ForeignKey("IdAlmacenDestino")]
    [InverseProperty("TransferenciasAlmacenesAlmacenDestino")]
    public virtual AlmacenesCedis IdAlmacenDestinoNavigation { get; set; } = null!;

    [InverseProperty("IdTransferenciaNavigation")]
    public virtual ICollection<TransferenciasDetalles> TransferenciasDetallesLista { get; set; } = new List<TransferenciasDetalles>();

}
