# Threat Model: Contoso Payments API

**Methodology:** STRIDE per element · **Version:** 2 (for release 1.1.0) · **Owner:** Product security, Contoso Global
**Reviewed:** 3 November 2026 · **Next review:** May 2027

## System

The Payments API (ASP.NET Core on .NET 10) accepts payment instructions from the Contoso Cloud Portal and from customers' own systems, validates them, and forwards them to the bank partner's gateway. It stores instructions and their status in PostgreSQL, and sends telemetry through Proseware's Telemetry SDK.

```mermaid
flowchart LR
    U["Customer system<br/>or portal"] -- "HTTPS, OAuth 2.0 token" --> API["Payments API"]
    API -- "TLS" --> DB[("Payments database")]
    API -- "mTLS" --> BANK["Bank partner gateway"]
    API -- "HTTPS" --> TEL["Telemetry collector<br/>Proseware SDK"]
```

Trust boundaries: the internet to the API; the API to the bank partner; the API to the telemetry collector (a supplier's component).

## Threats and mitigations

| ID | Element | STRIDE | Threat | Mitigation | Status |
| --- | --- | --- | --- | --- | --- |
| T1 | API | Spoofing | A stolen client token is replayed | Tokens bound to the client's certificate (mTLS), 5-minute lifetime | Mitigated |
| T2 | API | Tampering | An instruction's amount is changed in transit | TLS 1.2+, instructions signed by the client, signature checked | Mitigated |
| T3 | API | Repudiation | A customer denies sending an instruction | Signed instruction kept with its receipt for 7 years | Mitigated |
| T4 | API | Information disclosure | Error responses leak internals (pentest PT-01) | Problem responses without stack traces since 1.1.0 | Mitigated in 1.1.0 |
| T5 | Database | Information disclosure | Backups readable by operators | Encrypted backups, keys in Vault, two-person restore | Mitigated |
| T6 | API | Denial of service | Bulk submissions exhaust workers | Per-client rate limits and queue limits | Mitigated |
| T7 | Telemetry | Information disclosure | The SDK sends payment data to the collector | Telemetry allow-list: ids and timings only; reviewed in Proseware's SOC 2 report | Mitigated, supplier assurance |
| T8 | Dependencies | Tampering | A vulnerable or malicious package in the build | Lock files, SBOM per release, release gate on Critical and High advisories | Partly: Newtonsoft.Json 12.0.3 open (risk RSK-PAY-JSON) |
| T9 | Bank gateway | Elevation of privilege | The API's credential used beyond payments | Separate credential per environment, least privilege at the gateway | Mitigated |

## Residual risks

- T8: the JSON library update is planned for 1.2.0; until then malformed JSON depth limits are enforced at the gateway.

## Linked records in PSM

Risks RSK-PAY-JSON; controls CTL-MFA, CTL-VULN; product CONTOSO-PAYMENTS-API.
