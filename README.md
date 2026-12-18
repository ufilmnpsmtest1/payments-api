# Contoso Payments API

PSM demonstration code. Contoso is fictitious; this repository exists so Product Security Manager (PSM) can read its tags, lock file, security folder, and alerts in a demo. It holds no secrets and is not used in production.

An ASP.NET Core minimal API on .NET 10 that accepts payment instructions from the Contoso Cloud Portal and from customers' systems.

## Build

```
dotnet restore
dotnet run
```

Dependencies are pinned in `packages.lock.json`.

## Vendored component

The telemetry SDK from Proseware, Inc. (`Proseware.Telemetry`) is a private package, vendored in `lib/Proseware.Telemetry` by Contoso's build and not published on nuget.org, so it is not in `packages.lock.json`. Version 1.0.0 uses 3.1.0; version 1.1.0 uses 3.2.0.

## Security

See [SECURITY.md](SECURITY.md) and the [security folder](security/README.md).
