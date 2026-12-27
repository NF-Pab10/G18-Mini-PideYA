# G18-Mini-PideYA

Mini app para pedir comida de la cafetería.

## Cómo ejecutar

```bash
cd Web
dotnet run
```

Abrir http://localhost:5000 (o el puerto indicado).

## Trazabilidad de requisitos

| ID | Requisito | Descripción |
|----|-----------|-------------|
| HU-01 | Armar pedido | Elegir productos y cantidades, guardar. Total = suma de cantidad × precio |
| HU-05 | Mis pedidos | Lista con fecha, estado y total, o mensaje si no hay pedidos |
| PRG | Redirigir después de guardar | Después de crear, redirige a la lista de pedidos |

