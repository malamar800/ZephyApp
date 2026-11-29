<div align="center">

<img src="Media/logo.jpg" width="130" alt="Logo de ZephyApp" />

# ZephyApp

**La app móvil para encontrar tu CanSat**

Mapa del mundo en tiempo real. Brújula hacia el minisatélite. Datos en directo.

[![Unity](https://img.shields.io/badge/motor-Unity-black?style=flat-square&logo=unity&logoColor=white)](https://unity.com/)
[![ArcGIS Maps SDK](https://img.shields.io/badge/mapas-ArcGIS%20Maps%20SDK-2C7AC3?style=flat-square&logo=arcgis&logoColor=white)](https://developers.arcgis.com/unity/)
[![WebSocket](https://img.shields.io/badge/comunicaci%C3%B3n-WebSocket-010101?style=flat-square)](https://developer.mozilla.org/es/docs/Web/API/WebSockets_API)
[![CanSat](https://img.shields.io/badge/competici%C3%B3n-CanSat-orange?style=flat-square)](https://www.esa.int/Education/CanSat)
[![Android](https://img.shields.io/badge/plataforma-Android-3DDC84?style=flat-square&logo=android&logoColor=white)](https://www.android.com/)

</div>

---

## Contenido

- [Qué hace](#qué-hace)
- [Demo](#demo)
- [Cómo funciona](#cómo-funciona)
- [Estado del proyecto](#estado-del-proyecto)
- [Tecnologías](#tecnologías)
- [Instalación](#instalación)

---

## Qué hace

**ZephyApp es una aplicación móvil desarrollada para la competición CanSat. Su objetivo es sencillo: encontrar el minisatélite cuando aterriza.**

Un CanSat cae lejos, a menudo en un terreno que no se ve desde el punto de lanzamiento. Saber dónde ha caído es la mitad del problema; llegar hasta él caminando es la otra mitad. ZephyApp resuelve las dos.

La app tiene tres pantallas:

- **Mapa** — un mapa del mundo que muestra tu posición y la del satélite a la vez, para que veas de un vistazo a qué distancia estás y en qué dirección.
- **Brújula** — una función parecida a la de **Encontrar (FindMe) de Apple**. Una **flecha blanca** apunta hacia el satélite usando la brújula del móvil, y debajo se muestra la **distancia** que queda por recorrer.
- **Telemetría** — datos del satélite en tiempo real:

| Magnitud | Sensor / medida |
| :--- | :--- |
| 🌡️ Temperatura | Temperatura ambiente |
| 💧 Humedad | Humedad relativa |
| 🫧 Dióxido de carbono | CO₂ |
| 🧪 Compuestos orgánicos volátiles | COV |
| 🧭 Presión | Presión atmosférica |
| ☀️ Rayos UV | Índice UV |

### Funcionalidad no implementada: zumbador

El diseño incluía una función para **activar un zumbador en el satélite** y poder localizarlo por sonido a corta distancia. Finalmente **no se llegó a implementar**: no había espacio físico en el CanSat para incluir el zumbador. El resto del sistema no depende de ella.

---

## Demo

### Del aterrizaje al hallazgo

La app se abre sobre un mapa del mundo en el que aparecen dos puntos: **tu posición** y la **del minisatélite**. Cuando estás cerca, cambias a la pantalla de brújula, que te guía con una flecha hasta el CanSat.

[![Ver la demo](Media/Presentation.mp4)](Media/Presentation.mp4)

<video src="Media/Presentation.mp4" poster="Media/Presentation.mp4" controls muted playsinline>
  Tu navegador no admite vídeo embebido. <a href="docs/media/demo.mp4">Descarga la demo</a>.
</video>

*`docs/media/demo.mp4` — mapa, brújula y datos en tiempo real.*

### Las tres pantallas

| Mapa | Brújula | Datos |
| :---: | :---: | :---: |
| ![Pantalla de mapa](Media/main.jpg) | ![Pantalla de brújula](Media/compass.jpg) | ![Pantalla de telemetría](Media/data.jpg) |

---

## Cómo funciona

ZephyApp no habla directamente con el satélite. Los datos pasan por la estación en tierra y por un servidor intermedio:

```text
 ┌──────────┐   Radio    ┌──────────────────────┐  Servidor   ┌───────────────────┐  Servidor   ┌─────────────┐
 │  CanSat  │ ─────────► │ Interfaz gráfica en  │ ──────────► │ Servidor          │ ──────────► │  ZephyApp   │
 │          │  (antena)  │ tierra (otro repo)   │             │ WebSocket (Glitch)│             │  (móvil)    │
 └──────────┘            └──────────────────────┘             └───────────────────┘             └─────────────┘
GPS + sensores              recibe y reenvía                       retransmite               mapa · brújula · datos
```

1. **El CanSat** mide con sus sensores y transmite su posición y su telemetría por radio.
2. **La interfaz gráfica en tierra**, conectada por antena de radio al minisatélite, recibe esos datos. Es un **proyecto distinto** que no forma parte de este repositorio.
3. **El servidor WebSocket**, alojado en [Glitch](https://glitch.com/), recibe los datos de la interfaz en tierra y los retransmite a los clientes conectados.
4. **ZephyApp** se conecta al servidor, y con cada mensaje:
   - actualiza el marcador del satélite en el **mapa**;
   - calcula el **rumbo** y la **distancia** entre tu posición (GPS del móvil) y la del satélite;
   - orienta la **flecha** de la brújula combinando ese rumbo con el de la brújula del móvil;
   - refresca los valores de la pantalla de **telemetría**.

---

## Estado del proyecto

> ⚠️ **No hay datos para recibir.** La app está pensada para la competición CanSat, así que ya no hay datos para recibir y testear.
> 
> ⚠️ **El servidor WebSocket ya no está activo.** Estaba alojado en Glitch y el servicio está inactivo, por lo que los servidores están caídos.

Qué significa esto en la práctica:

- La app **compila y se puede abrir**, pero **no recibirá datos reales** del satélite al no haber servidor al que conectarse ni datos a recibir.
- Para probarla hay que simular los datos desde el propio Unity.
- El proyecto se conserva como **registro de lo que se construyó para la competición**.

---

## Tecnologías

| Capa | Tecnología | Para qué |
| :--- | :--- | :--- |
| Aplicación | Unity | Motor de la app móvil. |
| Mapa | Mapbox | Mapa del mundo con la posición del usuario y del satélite. |
| Sensores del móvil | GPS y brújula (Input de Unity) | Posición del usuario y orientación de la flecha. |
| Comunicación | WebSocket | Recepción en tiempo real de la posición y los datos. |
| Servidor | Node.js en Glitch *(inactivo)* | Retransmisión de datos de la estación en tierra al móvil. |
| Plataforma | Android (APK) | Instalación en los móviles del equipo. |

---

## Instalación

### Requisitos

- **Unity** (`<2022.3.12f1>`).

### 1. Clonar el repositorio

```bash
git clone https://github.com/malamar800/ZephyApp.git
cd <ZephyApp>
```

### 2. Abrir el proyecto

1. Abre **Unity Hub** → *Add project from disk* → selecciona la carpeta `Unity_Project`.
2. Abre el proyecto con la versión de Unity indicada.

### 3. Compilar e instalar en Android

1. *File → Build Settings → Android → Switch Platform*.
2. Pulsa **Build And Run**, te devolverá un archivo `.apk`.
3. También puedes instalar directamente el APK de `releases`.

---

<div align="center">

Hecho para encontrar el CanSat cuando la radio ya no basta.

</div>
