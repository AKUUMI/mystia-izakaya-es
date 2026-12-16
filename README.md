# Touhou Mystia’s Izakaya en español

Parche de fans en español latinoamericano para el juego base en Steam para Windows de 64 bits. Puedes jugar sin DLC.

[Descargar la actualización 1.0](https://github.com/AKUUMI/mystia-izakaya-es/releases/download/v1.0.0/Mystia-Actualizacion-1.0.zip) · [Ver versiones](https://github.com/AKUUMI/mystia-izakaya-es/releases)

## Cómo instalarlo

1. Cierra el juego. Si es tu primera instalación, descarga el [ZIP base](https://github.com/AKUUMI/mystia-izakaya-es/releases/download/v1.0.0-beta.1/Mystia-Espanol-Windows-x64.zip) y la actualización 1.0. Si ya tenías la beta, descarga solo la actualización.
2. En tu biblioteca de Steam, haz clic derecho en **Touhou Mystia’s Izakaya** y elige **Administrar → Explorar archivos locales**.
3. Si es tu primera instalación, extrae el ZIP base en esa carpeta. Luego extrae la actualización 1.0 en el mismo lugar y acepta reemplazar el archivo del parche. Comprueba que estos archivos queden juntos:

   ~~~text
   Touhou Mystia Izakaya/
   ├── Touhou Mystia Izakaya.exe
   ├── BepInEx/
   ├── dotnet/
   ├── doorstop_config.ini
   └── winhttp.dll
   ~~~

4. Abre el juego desde Steam y espera el menú en español. Probé el parche con el idioma del juego en **English**.

## Qué pasa la primera vez que lo abres

El parche ya trae la traducción y BepInEx. En el primer arranque, BepInEx necesita conexión a internet para descargar un ZIP con las bibliotecas de Unity para este juego (Unity 2021.3.28f1). La descarga viene de **unity.bepinex.dev** y se descomprime en `BepInEx/unity-libs`. Después prepara archivos de compatibilidad en tu PC y los guarda en `BepInEx/interop`. Eso puede demorar la primera apertura. Los siguientes arranques normalmente reutilizan esos archivos.

## Cómo quitar el parche

1. Cierra el juego y abre su carpeta desde Steam con **Administrar → Explorar archivos locales**.
2. Si instalaste el parche sobre el juego sin otros mods, mueve `winhttp.dll` fuera de esa carpeta. Puedes devolverlo a su sitio para volver a activar el parche.
3. Para retirar también el resto, quita `BepInEx`, `dotnet`, `doorstop_config.ini`, `.doorstop_version` y el `changelog.txt` de BepInEx, siempre que hayan llegado con este ZIP. Si ya usabas BepInEx con otros mods, conserva los archivos compartidos y quita solo `BepInEx/MystiaEsp` y `BepInEx/plugins/MystiaEsp.dll`.
4. Abre el juego desde Steam. Las partidas se guardan en otra carpeta y estos pasos no las borran.

## Qué traduce

La historia principal y sus finales, las misiones secundarias, los diálogos de afinidad y de clientes, los menús, los tutoriales, el periódico, las descripciones de objetos y las pruebas de Hakugyokurou. Los nombres de personajes, lugares, ingredientes y recetas se conservan como aparecen en el juego.

Conforme vaya comprando los DLC, iré traduciéndolos y publicando las actualizaciones en este repositorio.

## Un ejemplo del inicio

**Inglés:** “I heard that the human kids' teacher is also a youkai. If that's true, then we should be able to attend, right?”

**Español:** «Oí que la maestra de los niños humanos también es un youkai. Si es cierto, nosotros también podemos ir a clases, ¿no?»

## Qué cambió en la 1.0

Reinstalé el juego desde cero en Steam para Windows y extraje el mismo ZIP que está en Releases. Tras la preparación inicial, comprobé que el menú principal apareció en español y que el parche volvió a cargar en el segundo arranque. También comparé la partida local y la copia de Steam con sus respaldos y ambas coincidieron. Queda pendiente revisar los textos de principio a fin en una partida completa.

Probé el arranque de la beta en una instalación limpia y comprobé las tres fichas con la versión corregida. Todavía me falta revisar una partida completa de principio a fin.

Si ves un texto en inglés, una frase cortada o algo que suena raro, cuéntame en qué parte apareció. Si puedes, adjunta una captura. [Reportar un problema](https://github.com/AKUUMI/mystia-izakaya-es/issues/new)

## Créditos

Traducción y revisión por [AKUMI](https://github.com/AKUUMI).

El parche utiliza [BepInEx](https://github.com/BepInEx/BepInEx). Touhou Mystia’s Izakaya y Touhou Project pertenecen a sus respectivos creadores.

<details>
<summary>「 Flandre 」</summary>

```text
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣶⣶⣶⣤⣤⣄⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣿⣿⣿⣿⣿⣿⣿⣿⣦⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣠⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⣶⣶⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢼⣿⣿⣿⣿⣿⣿⣿⣿⣿⡟⢻⣿⣿⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⢀⣠⣤⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠿⢿⣿⣻⢿⣿⣿⣿⡿⠄⣿⣿⣿⠀⠀⠀⣀⣤⡶⠟⠶⣤⣀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⢀⣤⣶⣿⠁⢈⣽⡛⠲⣤⣀⠀⠀⠀⣀⡀⠀⠈⠘⢽⣿⣿⡟⠹⠋⠈⣀⣿⣿⣿⣤⣴⠞⠉⢹⣿⣦⠀⣿⣿⡗⢦⣄⡀⠀⠀
⠀⢀⣤⣾⣏⢹⣿⡟⠀⣿⣿⠇⢀⣾⣏⠉⢉⣽⡟⢷⣤⣶⣿⣿⣿⣿⣿⣷⣦⣴⠟⣽⣿⡟⠀⣿⣿⡄⠈⢿⣿⠀⠙⢿⣷⢸⣿⣟⠲⣤
⣴⡞⢻⣿⡿⣾⠟⠁⠀⣿⠏⠀⢸⣿⡿⠀⢸⣿⣇⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣄⣿⣿⡇⠀⢻⣿⡇⠀⠈⢿⠀⠀⠈⠻⡜⢿⣿⣠⣿
⣿⡇⣿⠏⠀⠁⠀⠀⠀⠏⠀⠀⢸⡿⠁⠀⢸⣿⢛⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡙⣿⡇⠀⠀⢻⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠇⠻
⠋⠐⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠸⠁⠀⠀⢸⠇⢹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡁⠹⠁⠀⠀⠀⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣸⣿⡿⢹⣿⣿⣿⣿⣿⣿⣿⣿⣿⠿⣿⣿⣆⡀⠀⠀⠀⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⣰⡀⣀⣈⣻⣤⡀⢀⣠⣾⣿⣿⡿⠁⢸⣿⣿⣿⣿⣿⣿⣿⣿⡇⠙⣿⣿⣿⣶⣄⡀⢀⣴⣏⣀⣀⣠⣧⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⣿⣿⣿⣿⣿⠿⠛⠉⠀⠀⣸⣿⣿⣿⣿⣿⣿⣿⣿⣇⠀⠀⠉⠛⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠇⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠈⠀⠀⠉⠉⠉⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣆⠀⠀⠀⠀⠈⠙⠛⠉⠉⠉⠉⠀⠀⠀⠀⠀⠀⠀⠀
```

</details>
