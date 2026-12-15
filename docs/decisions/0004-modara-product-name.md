# ADR 0004: Use MODARA as the product-facing name

- Status: Accepted
- Date: 2026-12-15
- Source: user-provided team setup brief

## Context

The existing starter repository, namespace, solution and assembly are named Modnex. The current project brief identifies the product as MODARA.

## Decision

Use MODARA in user-facing UI and product documentation. Preserve existing internal project/namespace/solution identifiers during this documentation and team-setup task to avoid an unrelated project-wide migration.

## Consequences

The visible app name and documents align with the current product brief, while internal names remain legacy `Modnex.*`. Track normalization as a coordinated follow-up and update all project/XAML/solution references in one build-verified change if approved.
