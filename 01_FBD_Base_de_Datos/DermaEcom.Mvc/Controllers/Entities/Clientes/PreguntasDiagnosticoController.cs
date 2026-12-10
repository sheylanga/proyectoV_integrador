using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class PreguntasDiagnosticoController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<PreguntasDiagnostico>(db, audit);
