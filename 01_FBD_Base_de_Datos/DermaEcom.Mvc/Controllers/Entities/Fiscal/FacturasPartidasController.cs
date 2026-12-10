using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class FacturasPartidasController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<FacturasPartidas>(db, audit);
