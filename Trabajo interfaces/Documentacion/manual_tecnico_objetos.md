# Manual Técnico: Diseño de Objetos y Relaciones

## 1. Diagrama de Objetos

El siguiente diagrama muestra la estructura de clases del sistema y sus relaciones en tiempo de ejecución. Representa cómo las ventanas (`MainWindow`, `Window1`, `VentanaComanda`) interactúan con el modelo de datos (`Mesa`, `Comanda`, `Plato`).

```mermaid
classDiagram
    class MainWindow {
        +ObservableCollection~Mesa~ ListaMesa
        +List~Plato~ MenuPlatos
        -Window1 ventanaSecundariaDetalles
        +SeleccionarMesa(Mesa mesa)
        +CargarDatosIniciales()
    }

    class Window1 {
        -ObservableCollection~Mesa~ _listaMesasPrincipal
        +event EventHandler~MesaSelectionChangedEventArgs~ MesaSeleccionadaCambio
        +SetDataSource(ObservableCollection~Mesa~)
        +SeleccionarMesaDesdeFuera(Mesa)
        +ActualizarListaMesas()
    }

    class VentanaComanda {
        +ObservableCollection~PlatoCantidad~ ComandaTemporal
        +PedirInput()
    }

    class Mesa {
        +int Id
        +EstadoMesa Estado
        +ObservableCollection~Comanda~ HistorialComandas
        +Comanda ComandaActual
        +event PropertyChangedEventHandler PropertyChanged
    }

    class Comanda {
        +ObservableCollection~PlatoCantidad~ ListaPlatos
        +event PropertyChangedEventHandler PropertyChanged
    }

    class PlatoCantidad {
        +Plato Plato
        +int Cantidad
        +event PropertyChangedEventHandler PropertyChanged
    }

    class Plato {
        +string Nombre
        +Categoria Categoria
        +event PropertyChangedEventHandler PropertyChanged
    }

    %% Relaciones
    MainWindow --> "1" Window1 : Crea y Gestiona
    MainWindow ..> VentanaComanda : Crea (Modal)
    
    MainWindow --> "*" Mesa : Contiene (ListaMesa)
    Window1 --> "*" Mesa : Referencia (_listaMesasPrincipal)
    
    Mesa --> "*" Comanda : Historial
    Comanda --> "*" PlatoCantidad : Detalles
    PlatoCantidad --> "1" Plato : Referencia
    
    %% Eventos
    Window1 ..> MainWindow : Evento MesaSeleccionadaCambio
```

## 2. Descripción de Clases Principales

### 2.1. Clases de Ventana (Vistas y Controladores)

#### **MainWindow**
Es el núcleo de la aplicación. Actúa como el orquestador principal de los datos y la lógica de negocio.
*   **Responsabilidad**: Mantiene la "fuente de la verdad" (`ListaMesa`), dibuja el mapa visual de la sala y gestiona la lógica de estados de las mesas.
*   **Métodos Significativos**:
    *   `CargarDatosIniciales()`: Inicializa los objetos `Mesa` y `Plato` al arrancar.
    *   `SeleccionarMesa(Mesa mesa)`: Centraliza la lógica de selección. Actualiza el borde rojo en el Canvas, rellena el panel lateral y notifica a la ventana secundaria.
    *   `ActualizarUI()`: Método centralizado que refresca gráficos y vistas cuando ocurren eventos en el modelo.

#### **Window1 (Ventana Secundaria)**
Muestra una vista tabular detallada de las mesas.
*   **Responsabilidad**: Presentar la lista de mesas y los detalles de la comanda actual en formato de rejilla (`ListView`).
*   **Métodos Significativos**:
    *   `SetDataSource(ObservableCollection<Mesa>)`: Recibe la referencia a la lista de mesas de la ventana principal. **No copia los datos**, sino que apunta a la misma colección en memoria.
    *   `SeleccionarMesaDesdeFuera(Mesa)`: Permite que `MainWindow` le indique qué mesa debe resaltar en la lista.
    *   `ActualizarListaMesas()`: Fuerza un refresco visual de la lista cuando cambian propiedades que no disparan automáticamente el binding de la colección.

#### **VentanaComanda**
Ventana modal para la edición de pedidos.
*   **Responsabilidad**: Permitir al usuario añadir o quitar platos de una comanda. Trabaja sobre una copia temporal (`ComandaTemporal`) para permitir cancelar cambios.
*   **Métodos Significativos**:
    *   `PedirInput(...)`: Genera dinámicamente una pequeña ventana de diálogo para solicitar cantidades al usuario (por ejemplo, al eliminar un plato).

### 2.2. Clases del Modelo (Datos)

#### **Mesa**
Representa la entidad principal del dominio.
*   **Relaciones**: Contiene una colección de `Comanda` (`HistorialComandas`).
*   **Notificación**: Implementa `INotifyPropertyChanged`. Cuando propiedades como `Estado` o `ComensalesActuales` cambian, la interfaz (tanto en `MainWindow` como en `Window1`) se actualiza automáticamente.

#### **Comanda**
Representa un pedido individual.
*   **Relaciones**: Contiene una lista de `PlatoCantidad`.
*   **Nota**: Recientemente se ha simplificado para actuar principalmente como contenedor de platos.

#### **PlatoCantidad**
Clase de asociación (Wrapper).
*   **Propósito**: Vincula un objeto `Plato` (que es inmutable y compartido) con una cantidad específica para una comanda concreta. Permite tener "2x Ensalada" sin duplicar el objeto "Ensalada".

## 3. Relaciones y Comunicación (Eventos y Delegados)

La aplicación utiliza un sistema de comunicación robusto para mantener sincronizadas las diferentes vistas sin acoplamiento fuerte.

### 3.1. Delegación de Eventos (Secondary -> Main)
Cuando el usuario selecciona una mesa en `Window1`, esta no modifica directamente a `MainWindow`. En su lugar, utiliza un **evento personalizado**:

1.  **Definición**: En `Window1` se define el evento `public event EventHandler<MesaSelectionChangedEventArgs> MesaSeleccionadaCambio;`.
2.  **Disparo**: Cuando el usuario hace clic en la lista, `Window1` invoca este evento pasando la mesa seleccionada.
3.  **Suscripción**: `MainWindow` se suscribe a este evento al crear la ventana secundaria (`ventanaSecundariaDetalles.MesaSeleccionadaCambio += OnMesaSeleccionadaEnSecundaria;`).
4.  **Reacción**: `MainWindow` recibe el aviso y ejecuta su propia lógica de selección (`SeleccionarMesa`), actualizando el mapa visual.

### 3.2. Llamadas Directas (Main -> Secondary)
Dado que `MainWindow` es la propietaria de `Window1`, tiene una referencia directa a ella.
*   Cuando se selecciona una mesa en el mapa (`MainWindow`), esta llama directamente al método público `ventanaSecundariaDetalles.SeleccionarMesaDesdeFuera(mesa)`.
*   **Prevención de Ciclos**: Para evitar un bucle infinito (Main actualiza Sec -> Sec dispara evento -> Main actualiza Sec...), `Window1` utiliza una bandera interna (`_ignorandoSeleccion`) que silencia el evento cuando la selección viene desde "fuera".

### 3.3. Observación de Datos (Binding)
La comunicación entre el Modelo (`Mesa`) y las Vistas (`MainWindow`, `Window1`) es automática gracias a `INotifyPropertyChanged` y `ObservableCollection`.
*   Al compartir la misma instancia de `ListaMesa`, si `MainWindow` cambia `mesa.Estado = Ocupada`, `Window1` refleja el cambio instantáneamente en su `ListView` sin necesidad de código adicional de sincronización.
