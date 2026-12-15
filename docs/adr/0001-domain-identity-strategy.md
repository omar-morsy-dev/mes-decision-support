# ADR-0001: Domain Identity Strategy

- Status: Accepted
- Originally proposed: 2026-11-11
- Decision finalized: 2026-12-14
- Area: Manufacturing Domain
- Related issue: #10

## Context

The research reference MES models a generic job-shop factory with production
orders, operations, work centers, and machines. It must support deterministic
synthetic datasets, read-only queries, and constraint-based scheduling proposals.

Entity identity must remain stable across application operations and must not
be tied to a database-generated key, a display code, or an optional external
system. External identifiers can be reused in different source systems or
organizational scopes.

## Decision

### Internal identity
- Synthetic dataset generators and automated tests supply
  deterministic or predefined identities to ensure reproducible
  experiments. Random identity generation is not performed
  inside domain business rules.
- `ProductionOrder`, `ProductionOperation`, `WorkCenter`, and `Machine` each
  have a stable internal identity represented initially by a .NET `Guid`.
- New entity identities are assigned by the application when creating an entity,
  before persistence. The initial implementation may use `Guid.NewGuid()` at
  the creation boundary; the domain receives the assigned identity explicitly.
- Domain constructors and factories reject `Guid.Empty` where an identity is
  required. Once assigned, an entity's identity does not change.
- An operation has its own identity but remains a child of the
  `ProductionOrder` aggregate. Only the order controls changes to its operations.
- Work centers and machines are independent aggregate roots because multiple
  orders can refer to them.

### External references

- External identifiers are represented separately from internal identity by an
  `ExternalReference` value object containing `Source`, `Scope`, and `Value`.
- All components of an external reference must be nonblank.
- Value-object equality uses the complete tuple
  `(Source, Scope, Value)` after source-specific normalization.
- Mapping uniqueness is enforced within an entity type using
  `(EntityType, Source, Scope, Value)`.
- Production orders require an external reference, as defined
  by the manufacturing domain contract. Other entities require
  one only when specified by their own contracts.- `Source` identifies an originating dataset or system; `Scope` identifies the
  declared organizational or dataset namespace. Neither field implies a live
  SAP connection.
- Creation/import resolves an existing `(Source, Scope, Value)` mapping before
  creating a new entity. A collision or ambiguous mapping is reported, never
  silently overwritten or treated as a new order.
- The mapping is preserved independently of changing display codes or later
  external synchronization. Persistence-level unique constraints will enforce
  this policy when storage is introduced.

### Domain boundary

- `MES.Domain` knows no EF Core, SQL Server, SAP, UI, or networking APIs.
- Aggregate methods enforce their own invariants. Application use cases handle
  cross-aggregate coordination and external reference resolution.
- Scheduling uses immutable snapshots and returns proposals. It cannot mutate
  manufacturing execution state directly.

## Alternatives considered

1. **External order number as entity identity:** rejected because uniqueness
   depends on source and scope, and research datasets need independent identity.
2. **Database-generated integer keys:** rejected for the domain identity contract
   because entities must exist before persistence and in isolated tests.
3. **Application-assigned GUIDs:** accepted for simplicity, portability, and
   stable identity across the research reference system.
4. **UUIDv7 from the outset:** deferred; potential insertion locality benefits
   are not a demonstrated requirement for the current experimental scale.

## Consequences

- Entity creation must supply a valid, stable internal identifier.
- Data imports must resolve external references through an explicit mapping
  strategy and handle collisions without silent duplication.
- Persistence adapters must preserve domain identities and enforce external
  reference uniqueness within declared scope.
- Tests must cover `Guid.Empty`, reference equality and scope separation,
  duplicate external mapping, and stable identities when entity state changes.
- Future system integration may extend reference metadata without replacing
  already assigned domain identities.

## Deferred details

- Actual database indexes, concurrency policy, and migration strategy will be
  decided when persistence is implemented.
- Source-specific normalization (including case sensitivity, leading zeros,
  and whitespace) must be specified for each source before import is added.
- UUIDv7 may be evaluated using measurements if persistence performance is a
  demonstrated concern.

## Research traceability

The research questions are defined in the
[Project Charter](../research/project-charter.md).

- **RQ1:** Stable identities and explicit external references
  support reproducible evaluation of read-only Text-to-SQL
  and approved tool-based querying.
- **RQ2:** Stable operation and resource identities support
  repeatable comparisons between CP-SAT rescheduling and
  deterministic dispatching heuristics.
- **RQ3:** Separation between operational entities and
  decision-support proposals supports controlled, auditable
  multi-agent recommendations without unauthorized writes.

These architectural decisions support the research evaluation
but do not constitute evidence that the research questions
have been answered.

## Review and acceptance

Accepted as the initial identity policy for the synthetic generic job-shop
research reference model. Any future change must be proposed in a new ADR or
recorded amendment with its compatibility and experimental consequences.
