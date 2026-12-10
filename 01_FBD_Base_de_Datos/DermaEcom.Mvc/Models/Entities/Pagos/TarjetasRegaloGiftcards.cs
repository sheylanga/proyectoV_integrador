using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tarjetas_regalo_giftcards", Schema = "pagos")]
public partial class TarjetasRegaloGiftcards
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_giftcard_hash")]
    [StringLength(128)]
    public string CodigoGiftcardHash { get; set; } = null!;

    [Column("monto_inicial", TypeName = "decimal(12, 2)")]
    public decimal MontoInicial { get; set; }

    [Column("saldo_actual", TypeName = "decimal(12, 2)")]
    public decimal SaldoActual { get; set; }

    [Column("fecha_vencimiento", TypeName = "date")]
    public DateOnly FechaVencimiento { get; set; }

    [Column("ID_cliente_comprador")]
    public long IdClienteComprador { get; set; }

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

    [ForeignKey("IdClienteComprador")]
    [InverseProperty("TarjetasRegaloGiftcardsLista")]
    public virtual Clientes IdClienteCompradorNavigation { get; set; } = null!;

    [InverseProperty("IdGiftcardNavigation")]
    public virtual ICollection<RedencionesGiftcards> RedencionesGiftcardsLista { get; set; } = new List<RedencionesGiftcards>();

}
