# reservas.proto — Contrato gRPC MS.Reservas (Rentix)

Versión conceptual alineada con el bus **Middleware.Rentix**. Namespace C#: `Rentix.Grpc.Reservas`.

Archivo canónico en el middleware: `Middleware.Rentix/src/Middleware.Rentix.Api/Protos/reservas.proto`

## Servicio

Una operación atómica: creación de reserva con facturación. El middleware pre-resuelve clientes, conductores, precios y disponibilidad (REST) antes de invocar gRPC.

```protobuf
service ReservasService {
  rpc ConfirmarReservaConFacturacion (ConfirmarReservaRequest)
      returns (ConfirmarReservaResponse);
}
```

## Request (ConfirmarReservaRequest)

| Campo | Tipo | Notas |
|-------|------|--------|
| codigo_reserva | string | Generado por middleware: `RC-{año}-{secuencia}` |
| id_cliente | int32 | Resuelto en MS.Clientes |
| id_vehiculo | int32 | |
| id_localizacion_recogida / devolucion | int32 | |
| fecha_recogida / fecha_devolucion | string | `YYYY-MM-DD` |
| hora_recogida / hora_devolucion | string | `HH:mm:ss` |
| origen_canal_reserva | string | `BOOKING` |
| subtotal_* / valor_iva / total_reserva | double | Pre-calculados en middleware |
| conductores | repeated ConductorGrpc | IDs ya resueltos |
| extras | repeated ExtraGrpc | Precios desde MS.Catálogo |
| codigo_interno_vehiculo, nombre_marca, nombre_modelo | string | Enriquecimiento para respuesta |

## Response (ConfirmarReservaResponse)

| Campo | Descripción |
|-------|-------------|
| exito | true si la transacción completó |
| codigo_reserva, estado_reserva | Datos confirmados |
| numero_factura, estado_factura | Facturación |
| subtotal, iva, total | Totales confirmados |

## Activación

1. Servidor gRPC en **MS.Reservas** con el mismo `.proto`.
2. `RentixGrpc:Enabled=true` y `ReservasAddress` en appsettings del middleware.
3. Paquetes NuGet gRPC + generación de stubs en `Middleware.Rentix.Api`.
