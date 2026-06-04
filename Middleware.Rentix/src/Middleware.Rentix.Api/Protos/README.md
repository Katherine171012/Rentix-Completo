# Protos — Rentix gRPC (fase 2)

| Archivo | Namespace C# | Estado |
|---------|----------------|--------|
| `reservas.proto` | `Rentix.Grpc.Reservas` | Documentado; **sin** `Grpc.Tools` |

El middleware orquesta vía REST en la fase actual. Al activar gRPC:

1. Referenciar `Grpc.Net.Client`, `Google.Protobuf`, `Grpc.Tools`.
2. En `Middleware.Rentix.Api.csproj`: `<Protobuf Include="Protos\reservas.proto" GrpcServices="Client" />`.
3. Implementar `GrpcClients/ReservasGrpcClient` con el stub generado.
4. `RentixGrpc:Enabled=true` en appsettings.

Ver también `docs/grpc/reservas.proto.md`.
