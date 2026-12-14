# ADR-0010: Deploy to an EU OVH VPS with tested recovery

- Status: Accepted
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

The owner chose an OVH VPS and the privacy plan places hosting in the EU. A
single host must be recoverable and limit access to sensitive services.

## Decision

We deploy to an EU OVH VPS. We propose a containerized reverse proxy, API,
admin web, one active scheduled worker, and PostgreSQL on private service
networks. Use encrypted database backups kept outside the VPS, secrets
outside source control, measurable release and rollback gates, and a restore
drill before public release.

## Consequences

### Positive

A small deployment matches the operator's current hosting approach and keeps
recovery explicit.

### Negative

The VPS, operator, and region can be single points of failure. Recovery takes
time and backups require monitoring.

## Alternatives considered

Managed application and database services reduce system administration but
change the chosen topology and cost. Multi-node high availability adds
overhead before the service targets and load are known.
