# Gestión de la Sala de un Restaurante

Este repositorio contiene el proyecto desarrollado para la práctica obligatoria de la asignatura **Interfaces Gráficas de Usuario** del Grado en Ingeniería Informática (curso 2025-26).

**Autor:** Guillermo Pérez San Primo

## 📖 Descripción del Proyecto

El objetivo principal de esta práctica consiste en construir una aplicación completa en entorno gráfico utilizando **WPF** (Windows Presentation Foundation), centrada en la gestión visual de la sala de un restaurante. 

La aplicación permite:
- Representar gráficamente las mesas de la sala.
- Gestionar los estados lógicos del servicio para cada mesa.
- Controlar las comandas asociadas.
- Visualizar estadísticas detalladas basadas en los datos recogidos durante la sesión de trabajo.

Todo el diseño gráfico, incluyendo la representación interactiva de las mesas y estadísticas, se ha implementado utilizando exclusivamente herramientas nativas de WPF (como la creación manual de gráficos en un `Canvas`).

## 🚀 Características Principales

*   **Representación Visual Interactiva:** Un `Canvas` central muestra las mesas (rectángulos interactivos) coloreadas según su estado.
*   **Gestión de Estados:** Control estricto del ciclo de vida de una mesa:
    *   Libre → Reservada
    *   Libre/Reservada → Ocupada sin comanda
    *   Ocupada sin comanda → Ocupada con comanda
    *   Ocupada con comanda → Libre
*   **Gestión de Comandas:** Interfaz para registrar número de comensales y platos (solo disponible cuando la mesa está en el estado adecuado).
*   **Panel de Información:** Detalle en tiempo real de la mesa seleccionada (Identificador, Estado, Ocupación y Comanda).
*   **Estadísticas Generadas en Tiempo Real:** 
    *   Pestañas dedicadas para visualizar estadísticas globales de la sala.
    *   Estadísticas específicas de cada mesa seleccionada.
*   **Ventana Secundaria Sincronizada:** Vista alternativa en formato tabular (DataGrid/Listados) que se comunica bidireccionalmente con la ventana principal.

## 💻 Tecnologías Utilizadas

*   **Lenguaje:** C#
*   **Framework de Interfaz:** WPF (.NET)
*   **Arquitectura:** Comunicación bidireccional entre ventanas, manejo de eventos y enlace de datos (Data Binding).

---
*Este documento ha sido generado a partir de la memoria técnica de la práctica (Informe IGU.pdf).*