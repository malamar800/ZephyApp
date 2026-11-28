<div align="center">

<img src="docs/media/zephyapp-logo.png" width="130" alt="Logo de ZephyApp" />

# ZephyApp

**La app móvil para encontrar tu CanSat una vez ha aterrizado.**

Mapa del mundo en tiempo real. Brújula hacia el minisatélite. Telemetría en directo.

[![Unity](https://img.shields.io/badge/motor-Unity-black?style=flat-square&logo=unity&logoColor=white)](https://unity.com/)
[![ArcGIS Maps SDK](https://img.shields.io/badge/mapas-ArcGIS%20Maps%20SDK-2C7AC3?style=flat-square&logo=arcgis&logoColor=white)](https://developers.arcgis.com/unity/)
[![WebSocket](https://img.shields.io/badge/comunicaci%C3%B3n-WebSocket-010101?style=flat-square)](https://developer.mozilla.org/es/docs/Web/API/WebSockets_API)
[![CanSat](https://img.shields.io/badge/competici%C3%B3n-CanSat-orange?style=flat-square)](https://www.esa.int/Education/CanSat)
[![Android](https://img.shields.io/badge/plataforma-Android-3DDC84?style=flat-square&logo=android&logoColor=white)](https://www.android.com/)

</div>

![ZephyApp mostrando el mapa con la posición del usuario y del CanSat](docs/media/screenshot-map.png)

---

## Contenido

- [Demo](#demo)
- [Qué hace](#qué-hace)
- [Cómo funciona](#cómo-funciona)
- [Por qué lo hicimos así](#por-qué-lo-hicimos-así)
- [Estado del proyecto](#estado-del-proyecto)
- [Tecnologías](#tecnologías)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Primeros pasos](#primeros-pasos)
- [Usar ZephyApp](#usar-zephyapp)
- [Trabajo futuro](#trabajo-futuro)
- [Problemas conocidos](#problemas-conocidos)

---

## Demo

### Del aterrizaje al hallazgo

La app se abre sobre un mapa del mundo en el que aparecen dos puntos: **tu posición** y la **del minisatélite**. Cuando estás cerca, cambias a la pantalla de brújula, que te guía con una flecha hasta el CanSat.

[![Ver la demo](docs/media/screenshot-compass.png)](docs/media/demo.mp4)

<video src="docs/media/demo.mp4" poster="docs/media/screenshot-compass.png" controls muted playsinline>
  Tu navegador no admite vídeo embebido. <a href="docs/media/demo.mp4">Descarga la demo</a>.
</video>

*`docs/media/demo.mp4` — mapa, brújula y datos en tiempo real.*

### Las tres pantallas

| Mapa | Brújula | Telemetría |
| :---: | :---: | :---: |
| ![Pantalla de mapa](docs/media/screenshot-map.png) | ![Pantalla de brújula](docs/media/screenshot-compass.png) | ![Pantalla de telemetría](docs/media/screenshot-telemetry.png) |

---

## Qué hace

**ZephyApp es una aplicación móvil desarrollada para la competición CanSat. Su objetivo es sencillo: encontrar el minisatélite cuando aterriza.**

Un CanSat cae lejos, a menudo en un terreno que no se ve desde el punto de lanzamiento. Saber dónde ha caído es la mitad del problema; llegar hasta él caminando es la otra mitad. ZephyApp resuelve las dos.

La app tiene tres pantallas:

- **Mapa** — un mapa del mundo que muestra tu posición y la del satélite a la vez, para que veas de un vistazo a qué distancia estás y en qué dirección.
- **Brújula** — una función parecida a la de **Encontrar (FindMy) de Apple**. Una **flecha blanca** apunta hacia el satélite usando la brújula del móvil, y debajo se muestra la **distancia** que queda por recorrer.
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

## Cómo funciona

ZephyApp no habla directamente con el satélite. Los datos pasan por la estación en tierra y por un servidor intermedio:

```text
 ┌──────────┐   radio    ┌──────────────────────┐  WebSocket  ┌──────────────────┐  WebSocket  ┌─────────────┐
 │  CanSat  │ ─────────► │ Interfaz gráfica en  │ ──────────► │ Servidor         │ ──────────► │  ZephyApp   │
 │          │  (antena)  │ tierra (otro repo)   │             │ WebSocket (Glitch)│             │  (móvil)    │
 └──────────┘            └──────────────────────┘             └──────────────────┘             └─────────────┘
   GPS + sensores            recibe y reenvía                     retransmite                  mapa · brújula · datos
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

## Por qué lo hicimos así

- **Una app, no un receptor de radio en la mano.** Casi todo el mundo lleva un móvil con GPS y brújula. Aprovecharlo evita construir hardware extra para la recuperación.
- **Una interfaz que no hace falta aprender.** Una flecha y un número de metros se entienden al instante, también con prisa, con sol o con cansancio. Por eso la brújula se inspiró en FindMy.
- **Tierra y móvil desacoplados.** La interfaz gráfica en tierra se encarga de la radio; el móvil solo necesita internet para hablar con el servidor. Así varias personas del equipo pueden buscar el satélite a la vez, cada una con su móvil.

---

## Estado del proyecto

> ⚠️ **El servidor WebSocket ya no está activo.** Estaba alojado en Glitch y el servicio está inactivo, por lo que los servidores están caídos.

Qué significa esto en la práctica:

- La app **compila y se puede abrir**, pero **no recibirá datos reales** del satélite al no haber servidor al que conectarse.
- Para probarla hay que **levantar un servidor WebSocket propio** que emita mensajes con el formato que espera la app (ver [Primeros pasos](#primeros-pasos)) o simular los datos.
- El proyecto se conserva como **registro de lo que se construyó para la competición**.

---

## Tecnologías

| Capa | Tecnología | Para qué |
| :--- | :--- | :--- |
| Aplicación | Unity | Motor de la app móvil y de sus tres pantallas. |
| Mapa | ArcGIS Maps SDK for Unity | Mapa del mundo con la posición del usuario y del satélite. |
| Sensores del móvil | GPS y brújula (Input de Unity) | Posición del usuario y orientación de la flecha. |
| Comunicación | WebSocket | Recepción en tiempo real de la posición y la telemetría. |
| Servidor | Node.js en Glitch *(inactivo)* | Retransmisión de datos de la estación en tierra al móvil. |
| Estación en tierra | Proyecto aparte | Recibe los datos por radio y los envía al servidor. |
| Plataforma | Android (APK) | Instalación en los móviles del equipo. |

---

## Estructura del proyecto

```text
ZephyApp/
├── Assets/              # Escenas, scripts, interfaz y recursos de la app
├── Packages/            # Dependencias de Unity (incluye ArcGIS Maps SDK)
├── ProjectSettings/     # Configuración del proyecto Unity
├── Build/               # APK compilado de la app
├── docs/media/          # Capturas y vídeos de la demo
└── README.md
```

> Ajusta los nombres de carpetas a los de tu repositorio si difieren.

Los archivos generados por Unity (`Library/`, `Temp/`, `Obj/`, `Logs/`) **no se suben al repositorio**: se regeneran al abrir el proyecto. El paquete de ArcGIS Maps SDK pesa mucho, y la carpeta `Library` es la que provoca los avisos de archivos de más de 100 MB en GitHub.

---

## Primeros pasos

### Requisitos

- **Unity** (la versión con la que se creó el proyecto; Unity Hub te avisará si falta: `<versión>`).
- **ArcGIS Maps SDK for Unity** y una **clave de API de ArcGIS** (gratuita con una cuenta de desarrollador).
- Un móvil **Android** con GPS y brújula, con la depuración USB activada.
- Un servidor WebSocket que emita los datos (el original ya no existe).

### 1. Clonar el repositorio

```bash
git clone https://github.com/<tu-usuario>/<tu-repositorio>.git
cd <tu-repositorio>
```

### 2. Abrir el proyecto

1. Abre **Unity Hub** → *Add project from disk* → selecciona la carpeta del repositorio.
2. Abre el proyecto con la versión de Unity indicada. La primera vez tardará: Unity regenera `Library/` e importa los paquetes, incluido ArcGIS Maps SDK.
3. Introduce tu **clave de API de ArcGIS** en el componente de mapa de la escena.

### 3. Configurar el servidor

La app necesita la **dirección del servidor WebSocket**. Indícala en el script de conexión (`<ruta/al/script>`):

```csharp
// Ejemplo: sustituye la URL por la de tu servidor
private const string ServerUrl = "wss://<tu-servidor>/";
```

El servidor debe enviar los datos del satélite en el formato que lee la app, por ejemplo:

```json
{
  "lat": 36.5271,
  "lon": -6.2886,
  "temperatura": 21.4,
  "humedad": 48.2,
  "co2": 415,
  "cov": 32,
  "presion": 1012.6,
  "uv": 3.1
}
```

> Este JSON es **un ejemplo**: sustitúyelo por el formato real de tus mensajes.

### 4. Compilar e instalar en Android

1. *File → Build Settings → Android → Switch Platform*.
2. Conecta el móvil por USB y pulsa **Build And Run**.
3. O instala directamente el APK de la carpeta `Build/`.

---

## Usar ZephyApp

1. Abre la app y **concede permisos de ubicación**.
2. En la pantalla de **mapa** verás tu posición y, en cuanto lleguen datos, la del satélite.
3. Camina hacia el satélite. Cuando estés cerca, cambia a la pantalla de **brújula** y sigue la flecha blanca; la distancia baja a medida que te acercas.
4. En la pantalla de **telemetría** consulta temperatura, humedad, CO₂, COV, presión y UV en tiempo real.

---

## Trabajo futuro

- **Zumbador en el satélite.** Rediseñar el CanSat para dejar espacio al zumbador y activar el sonido desde la app, para la última decena de metros.
- **Funcionamiento sin internet.** Recibir los datos directamente de la estación en tierra por radio o red local, sin depender de un servidor en la nube.
- **Servidor autoalojado.** Sustituir Glitch por un servicio estable o por un servidor local en la estación en tierra.
- **Mapas sin conexión.** Guardar los mapas de la zona de lanzamiento en el móvil.
- **Histórico de telemetría.** Guardar y representar los datos en gráficas, además del valor en tiempo real.
- **Aviso de pérdida de señal.** Mostrar claramente cuándo fue la última posición recibida.

---

## Problemas conocidos

**La app abre, pero no aparecen datos ni el marcador del satélite.**
El servidor original de Glitch está inactivo. Levanta un servidor WebSocket propio y apunta la app a su URL.

**El mapa sale en blanco.**
Comprueba que has introducido una clave de API de ArcGIS válida y que el móvil tiene internet.

**La flecha apunta en una dirección incorrecta.**
Calibra la brújula del móvil moviéndolo en forma de ocho y aléjate de objetos metálicos e imanes.

**GitHub rechaza archivos de más de 100 MB.**
Añade un `.gitignore` de Unity que excluya `Library/`, `Temp/`, `Obj/` y `Logs/`. Si ya se subió algo grande en un commit, hay que quitarlo del historial o usar [Git LFS](https://git-lfs.com/).

---

<div align="center">

Hecho para encontrar el CanSat cuando la radio ya no basta.

</div>
