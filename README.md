# Radeon Power & GPU Profile Manager

Utilidad ligera de escritorio para Windows desarrollada en **C# (Windows Forms)** que permite alternar rápidamente entre planes de energía del sistema, asignar preferencias de GPU por aplicación en Windows y abrir AMD Software: Adrenalin Edition desde una interfaz limpia y minimalista.

---

## Características

- **Cambio rápido de planes de energía:** Alterna con un clic entre los perfiles **Alto rendimiento** y **Equilibrado** mediante `powercfg`, además de listar los esquemas disponibles en el equipo.
- **Preferencia de GPU por aplicación:** Configura el valor `GpuPreference` en el registro de Windows (`HKCU\Software\Microsoft\DirectX\UserGpuPreferences`) para cualquier ejecutable (`.exe`) seleccionado mediante explorador de archivos:
  - `Alto rendimiento` (`GpuPreference=2`)
  - `Ahorro de energía` (`GpuPreference=1`)
  - `Predeterminado del sistema` (restablece la entrada)
- **Registro en tiempo real:** Muestra cada operación ejecutada y su resultado con marca de tiempo dentro de la ventana.
- **Cero dependencias externas:** Compilable directamente con el compilador nativo `csc.exe` incluido en Windows (.NET Framework 4.x), sin necesidad de instalar SDKs pesados.

---

## Requisitos

- **Sistema operativo:** Windows 10 o Windows 11 (x64 / x86).
- **Compilador:** `csc.exe` de .NET Framework 4.x (incluido por defecto en Windows en `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\`).
- **Permisos:** Algunos planes de energía personalizados o bloqueados por políticas del sistema pueden requerir ejecutar la herramienta como Administrador.

---

## Nota

Todavía no se puede ejecutar RadeonSoftware. (podría depender en tu caso, ya que mi PC tiene instalado Adrenalin Edition en su lugar.

