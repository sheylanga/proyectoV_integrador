using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class InspeccionSanitariaRetornoController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<InspeccionSanitariaRetorno>(db, audit);
