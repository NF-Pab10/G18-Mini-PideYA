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

## Partes del proyecto

- **Parte 1**: Repositorio, base y HU-05 (archivos base, datos, listado)
- **Parte 2**: HU-01 (crear pedido con formulario y validaciones)
- **Parte 3**: Diagramas y entrega PDF

## Estructura

- 4 proyectos .NET 10: Dominio, Datos, Negocio, Web
- SQLite para persistencia
- EF Core para acceso a datos