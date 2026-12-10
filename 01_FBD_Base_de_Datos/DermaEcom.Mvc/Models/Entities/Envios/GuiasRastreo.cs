using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("guias_rastreo", Schema = "envios")]
public partial class GuiasRastreo
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_paquete_bulto")]
    public long IdPaqueteBulto { get; set; }

    [Column("numero_guia_tracking")]
    [StringLength(80)]
    public string NumeroGuiaTracking { get; set; } = null!;

    [Column("url_rastreo_directo")]
    [StringLength(300)]
    public string UrlRastreoDirecto { get; set; } = null!;

    [Column("etiqueta_pdf_base64_url")]
    [StringLength(300)]
    public string EtiquetaPdfBase64Url { get; set; } = null!;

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

    [ForeignKey("IdPaqueteBulto")]
    [InverseProperty("GuiasRastreoLista")]
    public virtual PaquetesBultos IdPaqueteBultoNavigation { get; set; } = null!;

    [InverseProperty("IdGuiaRastreoNavigation")]
    public virtual ICollection<EventosTrackingBitacora> EventosTrackingBitacoraLista { get; set; } = new List<EventosTrackingBitacora>();

}
