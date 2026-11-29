<div align="center">

<img src="Media/logo.jpg" width="130" alt="ZephyApp logo" />

# ZephyApp

**The mobile app for finding your CanSat**

Real-time world map. Compass pointing to the minisatellite. Live data.

[![Unity](https://img.shields.io/badge/engine-Unity-black?style=flat-square&logo=unity&logoColor=white)](https://unity.com/)
[![ArcGIS Maps SDK](https://img.shields.io/badge/maps-ArcGIS%20Maps%20SDK-2C7AC3?style=flat-square&logo=arcgis&logoColor=white)](https://developers.arcgis.com/unity/)
[![WebSocket](https://img.shields.io/badge/communication-WebSocket-010101?style=flat-square)](https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API)
[![CanSat](https://img.shields.io/badge/competition-CanSat-orange?style=flat-square)](https://www.esa.int/Education/CanSat)
[![Android](https://img.shields.io/badge/platform-Android-3DDC84?style=flat-square&logo=android&logoColor=white)](https://www.android.com/)

</div>

---

## Contents

- [What it does](#what-it-does)
- [Demo](#demo)
- [How it works](#how-it-works)
- [Project status](#project-status)
- [Technologies](#technologies)
- [Installation](#installation)

---

## What it does

**ZephyApp is a mobile application developed for the CanSat competition. Its goal is simple: to find the minisatellite once it lands.**

A CanSat lands far away, often in terrain that can't be seen from the launch point. Knowing where it landed is half the problem; getting to it on foot is the other half. ZephyApp solves both.

The app has three screens:

- **Map** — a world map that shows your position and the satellite's at the same time, so you can see at a glance how far away you are and in which direction.
- **Compass** — a feature similar to Apple's **Find My**. A **white arrow** points toward the satellite using the phone's compass, and the remaining **distance** is shown below.
- **Telemetry** — real-time data from the satellite:

| Quantity | Sensor / measurement |
| :--- | :--- |
| 🌡️ Temperature | Ambient temperature |
| 💧 Humidity | Relative humidity |
| 🫧 Carbon dioxide | CO₂ |
| 🧪 Volatile organic compounds | VOC |
| 🧭 Pressure | Atmospheric pressure |
| ☀️ UV rays | UV index |

### Unimplemented feature: buzzer

The design included a feature to **activate a buzzer on the satellite** so it could be located by sound at short range. In the end it **was not implemented**: there was no physical space in the CanSat to include the buzzer. The rest of the system does not depend on it.

---

## Demo

### From landing to discovery

The app opens on a world map showing two points: **your position** and **the minisatellite's**. When you are close, you switch to the compass screen, which guides you with an arrow to the CanSat.

[![Watch the demo](Media/Presentation.mp4)](Media/Presentation.mp4)

<video src="Media/Presentation.mp4" poster="Media/Presentation.mp4" controls muted playsinline>
  Your browser does not support embedded video. <a href="docs/media/demo.mp4">Download the demo</a>.
</video>

*`docs/media/demo.mp4` — map, compass and real-time data.*

### The three screens

| Map | Compass | Data |
| :---: | :---: | :---: |
| ![Map screen](Media/main.jpg) | ![Compass screen](Media/compass.jpg) | ![Telemetry screen](Media/data.jpg) |

---

## How it works

ZephyApp does not talk directly to the satellite. The data goes through the ground station and an intermediate server:

```text
 ┌──────────┐   Radio    ┌───────────────────────┐   Server    ┌───────────────────┐   Server    ┌─────────────┐
 │  CanSat  │ ─────────► │ Ground graphical      │ ──────────► │ WebSocket server  │ ──────────► │  ZephyApp   │
 │          │ (antenna)  │ interface (other repo)│             │ (Glitch)          │             │  (mobile)   │
 └──────────┘            └───────────────────────┘             └───────────────────┘             └─────────────┘
GPS + sensors              receives and forwards                      relays                   map · compass · data
```

1. **The CanSat** measures with its sensors and transmits its position and telemetry by radio.
2. **The ground graphical interface**, connected by a radio antenna to the minisatellite, receives that data. It is a **separate project** that is not part of this repository.
3. **The WebSocket server**, hosted on [Glitch](https://glitch.com/), receives the data from the ground interface and relays it to the connected clients.
4. **ZephyApp** connects to the server, and with each message it:
   - updates the satellite marker on the **map**;
   - calculates the **bearing** and **distance** between your position (the phone's GPS) and the satellite's;
   - orients the compass **arrow** by combining that bearing with the phone's compass heading;
   - refreshes the values on the **telemetry** screen.

---

## Project status

> ⚠️ **There is no data to receive.** The app was designed for the CanSat competition, so there is no longer any data to receive and test.
> 
> ⚠️ **The WebSocket server is no longer active.** It was hosted on Glitch and the service is inactive, so the servers are down.

What this means in practice:

- The app **compiles and can be opened**, but it **will not receive real data** from the satellite, since there is no server to connect to and no data to receive.
- To test it, the data has to be simulated from within Unity.
- The project is kept as a **record of what was built for the competition**.

---

## Technologies

| Layer | Technology | Purpose |
| :--- | :--- | :--- |
| Application | Unity | Engine of the mobile app. |
| Map | Mapbox | World map with the user's and the satellite's position. |
| Phone sensors | GPS and compass (Unity Input) | User position and arrow orientation. |
| Communication | WebSocket | Real-time reception of position and data. |
| Server | Node.js on Glitch *(inactive)* | Relaying data from the ground station to the phone. |
| Platform | Android (APK) | Installation on the team's phones. |

---

## Installation

### Requirements

- **Unity** (`<2022.3.12f1>`).

### 1. Clone the repository

```bash
git clone https://github.com/malamar800/ZephyApp.git
cd <ZephyApp>
```

### 2. Open the project

1. Open **Unity Hub** → *Add project from disk* → select the `Unity_Project` folder.
2. Open the project with the indicated Unity version.

### 3. Build and install on Android

1. *File → Build Settings → Android → Switch Platform*.
2. Click **Build And Run**, which will give you an `.apk` file.
3. You can also install the APK directly from `releases`.

---

<div align="center">

© 2026 Marcos Labajos Martínez

</div>
