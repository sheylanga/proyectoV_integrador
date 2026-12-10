using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("datos_fiscales_cliente", Schema = "fiscal")]
public partial class DatosFiscalesCliente
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("rfc_emisor")]
    [StringLength(13)]
    [Unicode(false)]
    public string RfcEmisor { get; set; } = null!;

    [Column("razon_social")]
    [StringLength(150)]
    public string RazonSocial { get; set; } = null!;

    [Column("codigo_postal_fiscal")]
    [StringLength(10)]
    [Unicode(false)]
    public string CodigoPostalFiscal { get; set; } = null!;

    [Column("ID_regimen_sat")]
    public long IdRegimenSat { get; set; }

    [Column("ID_uso_cfdi_predeterminado")]
    public long IdUsoCfdiPredeterminado { get; set; }

    [Column("correo_envio_cfdi")]
    [StringLength(150)]
    public string CorreoEnvioCfdi { get; set; } = null!;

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
    [InverseProperty("DatosFiscalesClienteLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdRegimenSat")]
    [InverseProperty("DatosFiscalesClienteLista")]
    public virtual RegimenesSat IdRegimenSatNavigation { get; set; } = null!;

    [ForeignKey("IdUsoCfdiPredeterminado")]
    [InverseProperty("DatosFiscalesClienteLista")]
    public virtual UsosCfdi IdUsoCfdiPredeterminadoNavigation { get; set; } = null!;

    [InverseProperty("IdDatoFiscalNavigation")]
    public virtual ICollection<FacturasCfdi> FacturasCfdiLista { get; set; } = new List<FacturasCfdi>();

}
