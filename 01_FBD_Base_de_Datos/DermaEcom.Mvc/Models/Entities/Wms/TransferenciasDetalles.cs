using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("transferencias_detalles", Schema = "wms")]
public partial class TransferenciasDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transferencia")]
    public long IdTransferencia { get; set; }

    [Column("ID_lote")]
    public long IdLote { get; set; }

    [Column("cantidad_enviada")]
    public int CantidadEnviada { get; set; }

    [Column("cantidad_recibida")]
    public int CantidadRecibida { get; set; }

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

    [ForeignKey("IdTransferencia")]
    [InverseProperty("TransferenciasDetallesLista")]
    public virtual TransferenciasAlmacenes IdTransferenciaNavigation { get; set; } = null!;

    [ForeignKey("IdLote")]
    [InverseProperty("TransferenciasDetallesLista")]
    public virtual LotesFabricacionSanitaria IdLoteNavigation { get; set; } = null!;

}
