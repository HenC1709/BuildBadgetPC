# BuildBudget

BuildBudget es una app Android para cotizar componentes de PC, comparar tiendas y llevar presupuestos en pesos colombianos (COP). Está hecha con C#, .NET MAUI y SQLite. Los datos se guardan en el dispositivo y la app funciona sin conexión.

## Qué puedes hacer

- Registrar productos con categoría, modelo y especificaciones, y tiendas con datos de contacto opcionales.
- Cotizar un producto en varias tiendas. Cada cotización tiene su propio registro y fecha automática. La comparación muestra el último precio de cada tienda y el historial conserva todos los precios anteriores.
- Registrar PC prearmadas con sus especificaciones y precio total. Puedes comparar ese precio con un presupuesto armado a partir de cotizaciones específicas.
- Marcar componentes como pendientes o comprados, registrar el precio real de compra y consultar el límite, lo gastado y el saldo restante.

En Android, el botón y el gesto **Atrás** regresan a la pantalla anterior. Desde una pestaña principal llevan a **Inicio**, donde la app queda abierta.

## Probar en Android

Los APK locales se encuentran en `artifacts/`. Son para Android 7.0 o posterior en dispositivos de 64 bits.

| Archivo | Instalación |
| --- | --- |
| `BuildBudget-1.0.apk` | Primera versión de BuildBudget. |
| `BuildBudget-1.1-Prueba.apk` | Versión con la interfaz renovada. Se instala junto a la 1.0 con el nombre **BuildBudget 1.1** y una base SQLite propia. |

Las cotizaciones de la primera instalación siguen en la 1.0. Una actualización directa de esa instalación requiere su clave de firma original. Los APK generados y las claves se excluyen del repositorio.

## Compilar desde el código fuente

Necesitas el SDK de .NET 10, la carga de trabajo MAUI para Android, el SDK de Android con API 36 y un JDK compatible. Desde la carpeta del proyecto:

```powershell
dotnet workload restore BuildBudget.csproj
dotnet build BuildBudget.csproj
dotnet publish BuildBudget.csproj -c Release
```

La publicación deja el APK en `bin/Release/net10.0-android/publish/`. El proyecto usa `com.buildbudget.app` como identificador. El APK de prueba se compiló con `com.buildbudget.preview` para poder instalar ambas versiones en el mismo dispositivo.

## Estructura

| Carpeta | Contenido |
| --- | --- |
| [Data](Data/) | Modelos, esquema y consultas de SQLite. |
| [Pages](Pages/) | Inicio, catálogo, cotizaciones, presupuestos y PC prearmadas. |
| [Ui](Ui/) | Paleta, controles compartidos y estilos de pantalla. |
| [Platforms/Android](Platforms/Android/) | Configuración de Android y manejo del botón Atrás. |
| [Resources](Resources/) | Icono, imágenes de navegación y recursos de inicio. |
