# ADR 0001: Start as a modular desktop monolith

- Status: Accepted
- Date: 2026-12-15

## Context

The first product is a local Windows desktop launcher. Network services would add deployment and operational complexity before there are independently scaled workloads or remote collaboration requirements.

## Decision

Keep a single Avalonia application process and organize future logic into clear in-process modules. Introduce project boundaries only when they protect a real dependency or security seam.

## Consequences

Simple local deployment and debugging. Modules must still avoid UI coupling. If agent execution needs stronger isolation, use a separate process boundary based on a documented threat model; this decision does not mandate that execution stay in-process.
