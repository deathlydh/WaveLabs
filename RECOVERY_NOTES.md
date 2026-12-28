# WaveLabs — заметки по восстановленному проекту

Проект восстановлен из опубликованного WebGL-билда `WaveLabs` (`play.unity.com`) с помощью **AssetRipper 2.1.0** и **Il2CppDumper v6.7.46**.

## Версия Unity
- Исходный билд собран в **Unity `2022.3.59f1`** (указано в `ProjectSettings/ProjectVersion.txt`).
- Рекомендуется открывать проект в `2022.3.59f1` (или близкой версии ветки `2022.3 LTS`).

## Структура папки
- `Assets/`, `Packages/`, `ProjectSettings/` — восстановленный Unity-проект:
  - `Assets/_WaveProject/_Scenes/` — все 5 сцен (`MainMenu`, `Lab1`, `Lab2`, `Lab3`, `Lab4`) с сохранённой иерархией и значениями сериализованных полей в Inspector.
  - `Assets/Mesh/` — 177+ мешей в родном формате Unity (`.asset`), привязанных к сценам и префабам.
  - `Assets/GameObject/` — 34 префаба (`.prefab`).
  - `Assets/Texture2D/`, `Assets/Sprite/`, `Assets/Material/`, `Assets/Font/` — текстуры (`.png`), спрайты, материалы (`.mat`), шрифты (`.ttf`).
  - `Assets/Scripts/Assembly-CSharp/` — 80+ C#-скриптов (`WaveProject.*`) со всеми классами, полями `[SerializeField]` и сигнатурами методов.
- `ExtractedModels_GLB/` — готовые 3D-модели в формате **`.glb`** (можно сразу открывать в Blender, Windows 3D Viewer или конвертировать в `.fbx`):
  - `Scenes/` — 5 полных собранных 3D-сцен (`Lab1.glb`..`Lab4.glb`, `MainMenu.glb`) с материалами и текстурами;
  - `Meshes/` — 181 отдельный 3D-меш;
  - `Prefabs/` — 32 префаба с иерархией.

## Важно перед запуском (Play Mode) в Unity
1. **Тела методов в C#-скриптах пустые**: WebGL компилируется через IL2CPP в WebAssembly (`game.wasm`), поэтому в `.cs` сохранены структуры классов, поля и ссылки в сценах, но логику внутри методов нужно восстановить (или переписать из декомпилированного `game.wasm`).
2. **Dummy-DLL в `Assets/Plugins/`**: сейчас там лежат заглушки пакетов (`Unity.RenderPipelines.Universal.*`, `Unity.TextMeshPro.dll`, `UnityEngine.UI.dll`, `Unity.InputSystem.dll`, `Cinemachine.dll`, `DOTween.dll`, `Unity.XR.*`, `Il2CppDummyDll.dll`), чтобы сцены и компоненты открывались без ошибок `Missing Script`. Когда будете оживлять проект для запуска:
   - установите оригинальные пакеты через **Unity Package Manager** (URP, TextMeshPro, Input System, Cinemachine, XR Interaction Toolkit) и **DOTween**;
   - удалите соответствующие dummy-DLL из `Assets/Plugins/` (и `Il2CppDummyDll.dll` вместе с атрибутами `[Token]`/`[FieldOffset]`/`[Address]` в скриптах).
3. **Шейдеры**: экспортированы в режиме `Dummy`, чтобы материалы сохраняли параметры. Для стандартных URP-материалов достаточно переподключить стандартный шейдер `Universal Render Pipeline/Lit` после установки пакета URP.
4. **Git**: добавлен стандартный `.gitignore` для Unity. При необходимости `ExtractedModels_GLB/Scenes/*.glb` (~139 МБ суммарно, каждый файл 32–39 МБ) можно либо запушить как есть (все файлы < 50 МБ), либо перенести на Git LFS / убрать из репозитория.
