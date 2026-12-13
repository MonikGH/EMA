<div align="center">

# 🎪 EMA

**Aplicación de escritorio para gestionar festivales de música, desde el cartel hasta el plano del recinto.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework_4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-0C54C2?style=for-the-badge&logo=windows&logoColor=white)
![XAML](https://img.shields.io/badge/XAML-0C54C2?style=for-the-badge&logo=xaml&logoColor=white)
![XML](https://img.shields.io/badge/XML-FF6600?style=for-the-badge&logo=xml&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

*Proyecto de la asignatura **Interacción Persona-Ordenador (IPO)**, Universidad de Castilla-La Mancha · v1.0.0 (2025)*

</div>

---

## 📖 Sobre el proyecto

**EMA** es una aplicación de escritorio para Windows pensada para los organizadores de festivales de música. Reúne en una sola interfaz todo lo que hace falta para planificar un festival: sus ediciones, el cartel de artistas, los escenarios, las entradas, los patrocinadores y la distribución del recinto.

El objetivo principal del proyecto era aplicar los principios de **diseño centrado en el usuario**: navegación clara, retroalimentación constante, prevención de errores y ayuda contextual en cada pantalla.

## ✨ Funcionalidades

| | Funcionalidad | Descripción |
|---|---|---|
| 🔐 | **Inicio de sesión** | Validación de correo y contraseña, mensajes de error claros, ayuda en cada campo y registro del último acceso. |
| 🎉 | **Festivales y ediciones** | Gestión de varios festivales, cada uno con sus ediciones: fechas, ubicación, estado (*Planeado, Confirmado, Atrasado, Cancelado, Pasado*) y precios Normal/VIP. |
| 🎤 | **Artistas y grupos** | Alta, modificación y baja de artistas con datos artísticos (género, biografía, caché), datos personales y detalles de la actuación (escenario, día, hora y peticiones). |
| 🏟️ | **Escenarios** | Lista de escenarios con su aforo, alojamiento y detalles de cada uno. |
| 🗺️ | **Plano interactivo** | Editor del recinto en el que se arrastran (*drag & drop*) puntos de interés sobre el plano: escenarios, baños, comida, barras, parking, entradas, salidas de emergencia… |
| 🖼️ | **Multimedia** | Galería de carteles, logos de patrocinadores, vídeo promocional y enlaces a las redes sociales (YouTube, Instagram, X) y a Google My Maps. |
| 👁️ | **Modo lectura / escritura** | Permite consultar los datos sin riesgo de modificarlos por accidente. |
| ⚠️ | **Prevención de errores** | Avisos de confirmación antes de eliminar o modificar datos, campos obligatorios señalados y *tooltips* en toda la interfaz. |

## 🛠️ Tecnologías

- **Lenguaje:** C#
- **Framework:** .NET Framework 4.7.2 · WPF (Windows Presentation Foundation)
- **Interfaz:** XAML, Data Binding, `ObservableCollection`, `DataGrid`, `Canvas`, Drag & Drop
- **Persistencia:** XML con LINQ to XML (`XDocument`) y serialización binaria para el plano del recinto
- **Validación:** expresiones regulares (Regex)
- **Herramientas:** Visual Studio, Git y GitHub

## 📂 Estructura

```
EMA/
├── MainWindow.xaml            # Ventana principal: festivales, ediciones, artistas y escenarios
├── VentanaLogin.xaml          # Inicio de sesión
├── VentanaUsuario.xaml        # Perfil del usuario
├── PlanoFestival.xaml         # Editor del plano del recinto (drag & drop)
├── AvisoEliminacion.xaml      # Confirmación de borrado
├── AvisoModificacion.xaml     # Confirmación de cambios
├── MecanismoDeAyuda*.xaml     # Ayuda contextual del login
├── About.xaml                 # Información del equipo y de la versión
├── Festival.cs                # Modelo de datos (Festival, Edicion, Grupo, Artista, Escenario)
├── Festivales.xml             # Datos de los festivales
└── Images*/                   # Recursos gráficos
```

## 🚀 Cómo ejecutarlo

**Requisitos:** Windows y Visual Studio 2019 o posterior, con la carga de trabajo *Desarrollo de escritorio de .NET*.

```bash
git clone https://github.com/MonikGH/EMA.git
```

1. Abre `EMA.sln` en Visual Studio.
2. Compila y ejecuta con **F5**.

## 👥 Equipo

| Nombre | Contacto |
|---|---|
| **Mónica Novillo González** | [@MonikGH](https://github.com/MonikGH) |
| **Alberto Lillo García** | |
| **Elouan Rabaud Coca** | |

---

<div align="center">
<sub>Hecho con 🎶 en la UCLM · Interacción Persona-Ordenador</sub>
</div>
