# Manual del Programador - Gestión de Restaurante

## 1. Introducción

### Objetivo de la Aplicación
La aplicación es un sistema de gestión de restaurante desarrollado en WPF (Windows Presentation Foundation) utilizando C# y .NET Framework. Su objetivo principal es permitir la administración visual de mesas, gestión de comandas (pedidos), control de estados (libre, reservada, ocupada) y visualización de estadísticas de consumo tanto globales como individuales por mesa.

### Arquitectura General
El proyecto sigue una arquitectura basada en eventos y enlace de datos (Data Binding) propia de WPF, aunque no implementa un patrón MVVM estricto, sino que utiliza un enfoque "Code-Behind" para la lógica de la interfaz.

*   **Modelo**: Clases que representan los datos del dominio (`Mesa`, `Comanda`, `Plato`, `PlatoCantidad`). Implementan `INotifyPropertyChanged` para notificar cambios a la interfaz.
*   **Vistas**: Ventanas XAML (`MainWindow`, `Window1`, `VentanaComanda`) que definen la interfaz de usuario.
*   **Comunicación**: Se realiza mediante eventos directos, referencias a objetos compartidos (`ObservableCollection`) y métodos públicos para la sincronización entre ventanas.

## 2. Diagrama Conceptual de la Aplicación

El proyecto se estructura en un único espacio de nombres `Trabajo_interfaces` y consta de los siguientes archivos principales:

*   **App.xaml**: Punto de entrada de la aplicación.
*   **Modelos de Datos**:
    *   `Mesa.cs`: Representa una mesa del restaurante.
    *   `Comanda.cs`: Representa un pedido asociado a una mesa.
    *   `Plato.cs`: Define los productos disponibles en el menú.
    *   `PlatoCantidad.cs`: Clase intermedia para relacionar platos y cantidades en una comanda.
*   **Ventanas**:
    *   `MainWindow.xaml`: Ventana principal con el mapa de mesas y estadísticas.
    *   `Window1.xaml`: Ventana secundaria con listados detallados.
    *   `VentanaComanda.xaml`: Ventana modal para la gestión (alta/baja/modificación) de platos en una comanda.

## 3. Clases del Modelo

### Mesa.cs
Representa una entidad física en el restaurante.
*   **Propiedades**:
    *   `Id` (int): Identificador único de la mesa.
    *   `MaxComensales` (int): Capacidad máxima.
    *   `ComensalesActuales` (int): Número de personas sentadas actualmente.
    *   `Estado` (EstadoMesa): Estado actual de la mesa.
    *   `HistorialComandas` (ObservableCollection<Comanda>): Lista de todas las comandas realizadas en esa mesa durante la sesión.
    *   `ComandaActual` (Comanda): Propiedad de solo lectura que devuelve la última comanda del historial.
*   **Relaciones**: Contiene una colección de `Comanda`.

### Comanda.cs
Representa un pedido o cuenta.
*   **Propiedades**:
    *   `ListaPlatos` (ObservableCollection<PlatoCantidad>): Lista de platos pedidos.
    *   `Total` (decimal): Propiedad calculada que suma el precio de los platos (precio fijo simulado de 10€ por plato).
*   **Relaciones**: Contiene una colección de `PlatoCantidad`.

### Plato.cs
Representa un ítem del menú.
*   **Propiedades**:
    *   `Nombre` (string): Nombre del plato.
    *   `Categoria` (Categoria): Enum (Primero, Segundo, Postre).
*   **Notas**: Implementa `INotifyPropertyChanged`.

### PlatoCantidad.cs
Clase auxiliar para la lista de la comanda.
*   **Propiedades**:
    *   `Plato` (Plato): Referencia al plato.
    *   `Cantidad` (int): Unidades pedidas.
*   **Relaciones**: Vincula `Plato` con una cantidad numérica.

### Enumeraciones
*   `EstadoMesa`: `Libre`, `Reservada`, `OcupadaSinComanda`, `OcupadaConComanda`.
*   `Categoria`: `Primero`, `Segundo`, `Postre`.

## 4. Lógica de Estados de la Mesa

La gestión de estados se realiza principalmente en `MainWindow.xaml.cs` a través del método `ActualizarBotonesDeEstado` y los manejadores de eventos de los botones.

### Estados y Transiciones
1.  **Libre**: Estado inicial o tras liberar una mesa.
    *   *Transición a Reservada*: Botón "Reservar".
    *   *Transición a OcupadaSinComanda*: Botón "Ocupar" (pide número de comensales).
2.  **Reservada**:
    *   *Transición a OcupadaSinComanda*: Botón "Ocupar".
    *   *Transición a Libre*: Botón "Liberar".
3.  **OcupadaSinComanda**: Mesa ocupada pero sin pedidos.
    *   *Transición a OcupadaConComanda*: Al añadir platos mediante "Gestionar Comanda".
    *   *Transición a Libre*: Botón "Liberar".
4.  **OcupadaConComanda**: Mesa con pedidos activos.
    *   *Transición a Libre*: Botón "Liberar" (cierra la cuenta).

### Implementación
Se utiliza la propiedad `Estado` de la clase `Mesa`. Al cambiar esta propiedad, la interfaz se actualiza automáticamente gracias a `INotifyPropertyChanged` y a los eventos de suscripción manuales en `MainWindow`.

## 5. Ventana Principal (MainWindow)

### Dibujado de la Sala
Se utiliza un `Canvas` (`SalaCanvas`). Las mesas se dibujan dinámicamente en el método `DibujarMesasEnCanvas` iterando sobre `ListaMesa`.
*   Cada mesa es un objeto `Rectangle`.
*   El color del rectángulo depende del `Estado` (Gris=Libre, Amarillo=Reservada, Cyan=OcupadaSinComanda, Verde=OcupadaConComanda).
*   Se añade un `TextBlock` con el ID y la ocupación.

### Gestión de Selección
*   **Evento**: `MouseLeftButtonDown` en los rectángulos.
*   **Método**: `SeleccionarMesa(Mesa mesa)`.
*   **Efecto Visual**: La mesa seleccionada recibe un borde rojo (`Stroke = Brushes.Red`), las demás negro.
*   **Panel Lateral**: Se actualizan los `TextBlock` (`InfoId`, `InfoEstado`, etc.) con los datos de la mesa seleccionada.

### Generación de Estadísticas
Se utilizan dos pestañas (`TabItem`) con lógica en `MainTabControl_SelectionChanged`:
1.  **Estadística Global**: Llama a `GenerarGraficoGlobal`. Muestra el total de platos servidos por cada mesa.
2.  **Estadística Mesa**: Llama a `GenerarGraficoMesa`. Muestra el desglose de platos por categoría para la mesa seleccionada.

### Gráficos
Se dibujan manualmente sobre Canvas (`CanvasGlobal` y `CanvasMesa`) usando rectángulos (`Rectangle`) para las barras. No se usan librerías externas ni LINQ para los cálculos (se usan bucles `foreach` explícitos).

## 6. Ventana Secundaria (Window1)

### DataGrids y Listas
*   `MesasListView`: Muestra la lista de todas las mesas. Recibe la fuente de datos directamente de la ventana principal (`SetDataSource`).
*   `ComandaListView`: Muestra los platos de la comanda de la mesa seleccionada actualmente.

### Sincronización de Selección
*   **Recepción**: Método público `SeleccionarMesaDesdeFuera(Mesa mesa)`. Selecciona el ítem en el `ListView` y hace scroll para mostrarlo.
*   **Envío**: Evento `MesaSeleccionadaCambio`. Al hacer clic en el `ListView`, se dispara este evento que `MainWindow` captura para actualizar su propia selección.

## 7. Ventana Modal de Comandas (VentanaComanda)

### Gestión de Comanda
Es una ventana modal (`ShowDialog`) que trabaja sobre una copia temporal de la lista de platos (`ComandaTemporal`).

### Controles
*   **Categoría**: `ComboBox` filtrado por el enum `Categoria`.
*   **Platos**: `ComboBox` que se actualiza según la categoría seleccionada.
*   **Cantidad**: Botones `+` y `-` para ajustar la cantidad antes de añadir.
*   **Lista**: `ListView` que muestra los platos añadidos a la comanda temporal.
*   **Eliminar Plato**: Botón que permite borrar o reducir la cantidad de un plato seleccionado. Utiliza un método auxiliar `PedirInput` para solicitar la cantidad a eliminar.

### Guardado
Al pulsar "Guardar Comanda", se establece `DialogResult = true`. La ventana principal recupera `ComandaTemporal` y reemplaza la lista de platos de la comanda real.

## 8. Comunicación entre Ventanas

### Mecanismo
Se utiliza un patrón de referencia directa y eventos.
1.  `MainWindow` crea una instancia de `Window1`.
2.  `MainWindow` pasa su `ListaMesa` a `Window1` mediante `SetDataSource`. Ambas ventanas comparten la **misma instancia** de la colección de datos.
3.  `MainWindow` se suscribe al evento `MesaSeleccionadaCambio` de `Window1`.

### Sincronización de Selección
*   **Main -> Sec**: `MainWindow` llama a `ventanaSecundariaDetalles.SeleccionarMesaDesdeFuera(mesa)`.
*   **Sec -> Main**: `Window1` dispara `MesaSeleccionadaCambio`, `MainWindow` lo captura y llama a su propio `SeleccionarMesa`.
*   **Prevención de Bucles**: `Window1` utiliza un flag `_ignorandoSeleccion` para distinguir si el cambio de selección fue por usuario (debe avisar) o por código (no debe avisar).

## 9. Gestión de Sesión y Datos Iniciales

### Carga de Datos
Método `CargarDatosIniciales` en `MainWindow`.
*   Se crea hardcoded una lista de `MenuPlatos`.
*   Se inicializa `ListaMesa` con 5 mesas.
*   Se pre-cargan datos de ejemplo (mesas ocupadas, comandas históricas) para demostración.

### Almacenamiento
Toda la información reside en memoria durante la ejecución en las variables `ListaMesa` y `MenuPlatos`. No hay base de datos persistente. El historial se guarda en la propiedad `HistorialComandas` de cada objeto `Mesa`.

## 10. Gráficos Estadísticos

### Implementación
Personalizada sobre Canvas.
*   **Estructuras**: Se usan `Dictionary` para agrupar los datos antes de dibujar.
*   **Cálculos**: Se realizan sumas y búsquedas de máximos mediante bucles `foreach` (sin LINQ) para determinar la escala de las barras.
*   **Dibujo**:
    *   **Global**: Gráfico de barras simple. Eje X = Mesas, Eje Y = Cantidad de platos.
    *   **Por Mesa**: Gráfico de barras apiladas. Cada barra es una categoría (Primero, Segundo, Postre) y los segmentos son los platos.

## 11. Decisiones de Diseño

*   **Sin Lambdas ni LINQ**: Se ha refactorizado todo el código para utilizar bucles `foreach` explícitos y métodos nombrados, eliminando expresiones lambda (`=>`) y métodos de extensión como `.Where()` o `.Sum()`.
*   **Propiedades Explícitas**: Todos los modelos usan getters y setters con bloques de código completos y llamadas a `OnPropertyChanged("NombrePropiedad")` con cadenas literales.
*   **InputBox Personalizado**: Se implementa un método `PedirInput` que genera dinámicamente una pequeña ventana modal para solicitar datos al usuario (número de comensales, cantidad a eliminar), evitando dependencias de librerías externas de UI.
*   **Persistencia de Ventana Secundaria**: `Window1` no se cierra realmente al pulsar la "X", sino que se oculta (`Hide()`) para mantener su estado y suscripciones.

## 12. Posibles Mejoras

*   **Persistencia de Datos**: Implementar guardado en archivo (JSON/XML) o base de datos para no perder la información al cerrar.
*   **Configuración Dinámica**: Permitir editar el menú (platos y precios) y la configuración de la sala (número de mesas) desde la interfaz.
*   **Validación de Tipos**: Mejorar la robustez en la entrada de datos numéricos en los cuadros de diálogo personalizados.
