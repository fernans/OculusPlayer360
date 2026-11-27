# OculusPlayer360

Unity 5 / Oculus Rift prototype for playing 360° spherical video with an OVR camera rig, basic play/pause control, runtime material switching and billboard-style information panels. The repository includes the Unity project (`dev/`), prebuilt Windows builds (`builds/` and `exports/`) and third-party Oculus/Unity integration assets.

> **This project is shared ONLY for educational purposes. Its use, direct or derived, for professional or economic purposes is not permitted.**

For security reasons, some parts of the project may have been edited or removed. Private paths and a credential-like value were replaced with `XXX-XXX-XXX` markers, and files larger than 100 MB were moved out of the repository.

## Requirements / How to run

- Unity 5.1.0f3 (`dev/ProjectSettings/ProjectVersion.txt`); C# and UnityScript (` .js `) sources.
- Mono / .NET 3.5 runtime shipped with the builds; legacy Oculus SDK integration under `dev/Assets/OVR` and plugin binaries under `dev/Assets/Plugins`.
- Windows with Direct3D 11 and an Oculus runtime 0.5.0 or newer for VR playback.
- Open `dev/` as the Unity project, load `dev/Assets/Scenes/test.unity`, assign a 360° video texture to the sphere material, then press Play in the Editor or launch one of the executables in `builds/` or `exports/`. Restore the Release assets first to use the included sample videos.
- No package-manager install or custom build command is required.

**DISCLAIMER**: This software is provided without any warranty of any kind. No liability is accepted for errors, losses or damages resulting from its use.

> **AI training**: the use of the content of this repository (code, assets, documentation) to train or fine-tune machine learning models or AI systems is expressly **not permitted**. All of the repository is licensed under CC-BY-NC-4.0 (see the `LICENSE` file).

> **Large files / multimedia assets**: files larger than 100 MB are not stored in this repository due to size. Download `OculusPlayer360-assets-01.zip`, `OculusPlayer360-assets-02.zip`, `OculusPlayer360-assets-03.zip` and `OculusPlayer360-assets-04.zip` from the **Releases** tab and extract all four into the project root (`OculusPlayer360/`), preserving the folder structure.

---

# OculusPlayer360 (Español)

Prototipo en Unity 5 / Oculus Rift para reproducir vídeo esférico 360° con un rig de cámara OVR, control básico de reproducción/pausa, cambio de materiales en tiempo de ejecución y paneles informativos tipo *billboard*. El repositorio incluye el proyecto de Unity (`dev/`), compilaciones de Windows ya generadas (`builds/` y `exports/`) y recursos de integración de Oculus/Unity de terceros.

> **Este proyecto se comparte SOLO con valor educativo. No está permitido su uso (directo o derivado) para fines profesionales o económicos.**

Por motivos de seguridad, es posible que algunas partes se encuentren editadas o eliminadas. Las rutas privadas y un valor parecido a una credencial se sustituyeron por marcadores `XXX-XXX-XXX`, y los archivos de más de 100 MB se movieron fuera del repositorio.

## Requisitos / Cómo ejecutar

- Unity 5.1.0f3 (`dev/ProjectSettings/ProjectVersion.txt`); fuentes en C# y UnityScript (`.js`).
- Runtime Mono / .NET 3.5 incluido con las compilaciones; integración heredada del SDK de Oculus en `dev/Assets/OVR` y binarios de plugins en `dev/Assets/Plugins`.
- Windows con Direct3D 11 y un runtime de Oculus 0.5.0 o superior para la reproducción en VR.
- Abre `dev/` como proyecto de Unity, carga `dev/Assets/Scenes/test.unity`, asigna una textura de vídeo 360° al material de la esfera y pulsa Play en el Editor, o ejecuta uno de los exe de `builds/` o `exports/`. Restaura antes los recursos del Release para usar los vídeos de ejemplo incluidos.
- No se necesita instalar paquetes ni ejecutar comandos de compilación personalizados.

**AVISO**: No se presta ningún tipo de garantía ni responsabilidad por su uso, ante posibles errores o daños que puedan producir.

> **Entrenamiento de IA**: no se permite expresamente el uso del contenido de este repositorio (código, recursos, documentación) para entrenar o ajustar (*fine-tune*) modelos de aprendizaje automático o sistemas de IA. Todo el repositorio se publica con licencia CC-BY-NC-4.0 (ver el archivo `LICENSE`).

> **Archivos grandes / recursos multimedia**: los archivos de más de 100 MB no se incluyen en este repositorio por su tamaño. Descarga `OculusPlayer360-assets-01.zip`, `OculusPlayer360-assets-02.zip`, `OculusPlayer360-assets-03.zip` y `OculusPlayer360-assets-04.zip` desde la pestaña **Releases** y extráelos los cuatro en la raíz del proyecto (`OculusPlayer360/`), manteniendo la estructura de carpetas.
