# ADR 0002: Use Avalonia with .NET 10

- Status: Accepted
- Date: 2026-12-15

## Context

The requested target is a Windows desktop app with C# and MVVM, with future portability useful for development and testing. .NET 10 SDK is installed.

## Decision

Use the official Avalonia MVVM template, Avalonia 12.2.1, and `net10.0`. Template restore succeeded in the target environment.

## Consequences

XAML UI and .NET MVVM are available without a change to the requested stack. Keep package versions explicit and verify framework compatibility on upgrades. Runtime behavior on other operating systems is not a product commitment.
