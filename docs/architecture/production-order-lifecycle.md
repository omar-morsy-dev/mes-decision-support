# ProductionOrder lifecycle — initial research policy

- Related issue: #11
- Decision status: Initial domain behavior, reviewable through the feature PR
- Scope: synthetic generic job-shop experiments

## State transitions

| Current state | Command | Next state |
| --- | --- | --- |
| Draft | Release | Released |
| Draft | Cancel | Cancelled |
| Released | Start | InProgress |
| Released | Cancel | Cancelled |
| InProgress | Complete | Completed |

All other transitions are rejected with `DomainStateException` without changing
state. `Completed` and `Cancelled` are terminal in this increment.

The lifecycle is intentionally minimal. It is not a claim about real factory
execution rules. Release does not yet require operations, because the
`ProductionOperation` child entity is scheduled for Issue #17. That is a
known limitation to revisit when operation readiness can be validated.

## Identity and reference policy

The application supplies non-empty GUIDs to the domain. No random generation,
clock access, persistence or network calls happen in aggregate behavior.

`ExternalReference` consists of `Source`, `Scope` and `Value`; values are kept
verbatim until source-specific normalization is approved. Its tuple value
semantics do not enforce uniqueness across orders. Such duplicate detection
belongs at an application/persistence boundary and is not implemented here.

## Test and research implications

- Tests use predefined GUIDs and stable synthetic references.
- RQ1 can query predictable order metadata and lifecycle status later.
- RQ2 will use order operations and constraints added in later features.
- RQ3 cannot use this entity as a direct write target for AI recommendations;
  authorization and human approval belong to future application use cases.

## Deferred

- Operation readiness and execution quantities.
- Versioning, concurrency, persistence, external uniqueness indexes.
- Plant-specific lifecycle behavior, resumption, and partial production.
- Real machine control, SAP imports, and automatic execution.
