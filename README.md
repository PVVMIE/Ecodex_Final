# ♻️ Ecodex — App de Reciclaje Educativo con Realidad Aumentada

**Universidad Autónoma del Perú**

Aplicación móvil de realidad aumentada desarrollada en Unity, que enseña a reciclar correctamente escaneando objetos reales de la vida cotidiana.

---

## 📋 Descripción del Problema

Muchas personas no reciclan correctamente porque no saben con certeza en qué categoría va cada objeto (¿el envase de Tetra Pak va con el cartón o con el plástico? ¿la tapa de metal se separa de la botella?). La falta de información clara y accesible genera confusión y desmotivación para reciclar de forma consciente.

**Ecodex** resuelve este problema convirtiendo el reciclaje en una experiencia interactiva y gamificada, donde el usuario puede:

- 📷 Escanear objetos reales con la cámara del celular usando Realidad Aumentada (Vuforia)
- ♻️ Identificar automáticamente la categoría de reciclaje correcta (Metal, Plástico, Vidrio, Cartón, Tetra Pak, Papel)
- 🎧 Escuchar recomendaciones narradas por audio sobre cómo preparar cada objeto antes de desecharlo
- 🏆 Ganar XP y subir de nivel por cada objeto escaneado, con un sistema de progreso tipo "Pokédex"
- 📖 Consultar una guía de reciclaje interactiva, organizada por categorías en formato acordeón
- ♿ Usar una interfaz pensada para ser inclusiva y accesible

---

## 🛠️ Tecnologías Utilizadas

| Tecnología | Versión | Uso |
|---|---|---|
| **Unity** | 2022.3.62f3 LTS | Motor de videojuego / desarrollo AR |
| **Vuforia Engine** | 11.4.4 | Reconocimiento de imágenes y tracking AR |
| **C#** | — | Lenguaje de programación |
| **TextMesh Pro** | — | Renderizado de texto UI |
| **UnityEngine.UI (uGUI)** | — | Interfaz de usuario |
| **GitHub** | — | Control de versiones |

---

## 💻 Requisitos de Instalación

### Requisitos mínimos del sistema

- **OS:** Windows 10 / 11 (64-bit)
- **RAM:** 8 GB mínimo
- **GPU:** Tarjeta gráfica con soporte DirectX 11
- **Almacenamiento:** 2 GB libres
- **Cámara:** Dispositivo con cámara (celular Android/iOS o webcam para pruebas en editor)

### Para desarrolladores (editar el proyecto)

- Unity Hub instalado
- Unity **2022.3.62f3 LTS** (versión exacta)
- Visual Studio 2022 o Visual Studio Code
- Git instalado
- Cuenta de desarrollador de Vuforia (para licencia del Engine, si se requiere regenerar la key)

---

## 🚀 Cómo Ejecutar

### Opción A — Clonar y abrir en Unity Editor

```
1. Clona el repositorio:
   git clone https://github.com/PVVMIE/Ecodex_Final.git

2. Abre Unity Hub → Add → selecciona la carpeta clonada

3. Asegúrate de tener instalada la versión 2022.3.62f3 LTS

4. Abre la escena SampleScene_Nueva (Assets/Scenes/)

5. Dale Play desde ahí (no desde otras escenas sueltas,
   ya que la lógica persistente se inicializa en esta escena)
```

### Opción B — Build para celular (Android)

```
1. File → Build Settings → Android

2. Asegúrate que SampleScene_Nueva esté en el índice 0

3. Build and Run (con el celular conectado por USB
   y depuración habilitada)
```

---

## 📱 Cómo Usar la App

| Acción | Descripción |
|---|---|
| **Escanear objeto** | Apunta la cámara a un objeto reciclable reconocido (lata, botella, envase, etc.) |
| **Ver recomendaciones** | La app muestra la categoría, el tacho correspondiente y pasos a seguir (vaciar, enjuagar, aplastar) |
| **Escuchar narración** | Cada resultado incluye audio explicativo automático |
| **Colección** | Revisa tu progreso: objetos desbloqueados y cuántas veces escaneaste cada uno |
| **Guía de Reciclaje** | Consulta información general por categoría, sin necesidad de escanear |

---

## 📂 Estructura del Proyecto

```
Assets/
├── Audio/                        # Clips de narración y efectos de UI
├── Prefabs/                      # Tarjetas de colección, elementos reutilizables
├── Resources/                    # Base de datos de objetos reciclables
├── Scenes/
│   ├── SampleScene_Nueva.unity   # Menú principal + escáner AR
│   ├── Escena_Coleccion.unity    # Colección tipo "Pokédex"
│   └── Escena_Guia.unity         # Guía de reciclaje (acordeón)
├── Scripts/
│   ├── EcodexManager.cs          # Lógica principal del escáner y resultados
│   ├── AudioManager.cs           # Manejo de audio persistente (clicks + narración)
│   ├── AcordeonCategoria.cs      # Lógica del acordeón en la Guía
│   ├── TarjetaColeccion.cs       # Lógica de cada tarjeta en la Colección
│   ├── ProgresoManager.cs        # Sistema de XP y conteo de escaneos (PlayerPrefs)
│   └── ManejadorDeEscenas.cs     # Cambio de escenas
├── StreamingAssets/
│   └── Vuforia/                  # Base de datos de Image Targets
└── Sprites/                      # Íconos y assets visuales
```

---

## ✅ Estado del Proyecto

**Versión actual: Proyecto finalizado — Entrega académica completa**

| Fase | Descripción | Estado |
|---|---|---|
| Fase 1 | Escáner AR con Vuforia (6 categorías de reciclaje) | ✅ Completo |
| Fase 2 | Sistema de XP, niveles y progreso persistente | ✅ Completo |
| Fase 3 | Colección tipo Pokédex (tarjetas desbloqueables) | ✅ Completo |
| Fase 4 | Guía de reciclaje interactiva (acordeón por categoría) | ✅ Completo |
| Fase 5 | Sistema de audio persistente entre escenas | ✅ Completo |

### Funcionalidades destacadas

- **Escáner AR en tiempo real:** reconocimiento de 6 categorías de objetos reciclables (Metal, Plástico, Vidrio, Cartón, Tetra Pak, Papel), cada uno con recomendaciones específicas de preparación (vaciado, enjuague, aplastado).
- **Sistema de progreso persistente:** el XP y el conteo de escaneos se guardan localmente (PlayerPrefs), permitiendo llevar un historial de aprendizaje del usuario.
- **Guía interactiva por categoría:** acordeón expandible con descripción y narración de audio independiente por cada tipo de material.
- **Arquitectura de audio robusta:** un `AudioManager` persistente (`DontDestroyOnLoad`) que detiene automáticamente cualquier narración al cambiar de escena, evitando solapamientos de audio.

---

## 👥 Autoría

Proyecto académico desarrollado como parte del curso de la Universidad Autónoma del Perú.

## 📄 Licencia

Este proyecto está bajo la licencia MIT — ver el archivo [LICENSE](LICENSE) para más detalles.
