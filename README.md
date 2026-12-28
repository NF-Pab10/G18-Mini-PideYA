# G18-Mini-PideYA

Mini app para pedir comida de la cafetería.

## Cómo ejecutar

```bash
cd Web
dotnet run
```

Abrir la URL que muestra la consola (perfil `http`: http://localhost:5014).

La base `minipideya.db` se crea sola en la primera ejecución (`EnsureCreated`).
Los productos de ejemplo (Café y Sándwich) vienen sembrados desde `Datos/AppDbContext.cs`.

## Diagramas

Están en la carpeta `Diagramas/` (fuentes PlantUML `.puml` + `.png`):

1. `ClasesMVC.png` – diagrama de clases (con cardinalidades, generado del código)
2. `Componentes.png` – diagrama de componentes (4 proyectos + navegador + SQLite)
3. `Despliegue.png` – diagrama de despliegue (navegador, Kestrel, ensamblados, base)

Los tres juntos en un solo archivo: `Diagramas/Diagramas.pdf`.

Para regenerarlos:

```bash
cd Diagramas
java -jar ..\plantuml.jar -tpng *.puml
```

## Trazabilidad de requisitos

| ID | Requisito | Descripción |
|----|-----------|-------------|
| HU-01 | Armar pedido | Elegir productos y cantidades, guardar. Total = suma de cantidad × precio |
| HU-05 | Mis pedidos | Lista con fecha, estado y total, o mensaje si no hay pedidos |
| PRG | Redirigir después de guardar | Después de crear, redirige a la lista de pedidos |

