# WaveLabs — Project Brief для агентов разработки

## Контекст проекта
- **Цель:** в кратчайшие сроки полностью восстановить и воспроизвести виртуальную лабораторию **WaveLabs** (4 лабораторные работы по радиотехнике, ауд. Р421 УрФУ), после чего провести итерацию доработок.
- **Методические указания:** https://disk.yandex.ru/i/9ZImFJTUBJf56Q
- **Эталонный билд:** https://play.unity.com/en/games/4b14d003-a719-4aee-a24a-155967572578/wavelabs
- **Целевой движок:** **Unity `6000.2.8f1`** (URP, WebGL + Desktop).
- **Git-репозиторий:** `https://github.com/deathlydh/WaveLabs.git` (ветка `main`).
- **VR / XR:** сейчас **НЕ нужен** (отключить / изолировать под `#if ENABLE_VR` или лёгкими заглушками с сохранением возможности вернуть VR позже).

## Что уже восстановлено в репозитории
- `Assets/_WaveProject/_Scenes/`: все 5 сцен (`MainMenu`, `Lab1`, `Lab2`, `Lab3`, `Lab4`) с сохранёнными `[SerializeField]` ссылками.
- `Assets/Mesh`, `Assets/GameObject`, `Assets/Texture2D`, `Assets/Sprite`, `Assets/Material`, `Assets/Font`: все 3D-модели, префабы, текстуры, материалы (43 материала на 4 стандартных шейдерах: `URP/Lit`, `TMP/SDF`, `TMP/Sprite`, `URP Decal`), шрифты.
- `Assets/Scripts/Assembly-CSharp/`: ~78 восстановленных скелетов скриптов (`WaveProject.*`) + 5 утилит (`Outline`, `TubeRenderer`, `WireController`, `PlugController`, `DebugExtension`).
- `ExtractedModels_GLB/`: резервные `.glb`-копии всех мешей, префабов и 5 собранных сцен.

## Ключевые документы и инструменты
1. **`docs/ROADMAP.md`** — полная дорожная карта с разбивкой на задачи (`xhigh` и `/swarm`) и критериями приёмки.
2. **`docs/MATH_MODELS.md`** — официальные формулы всех 4 лабораторных работ (единственный источник истины для физики!).
3. **`_recovery_ref/`** *(в `.gitignore`, не коммитить!)* — локальные эталонные файлы из оригинального WebGL-билда (`game.wasm`, `il2cpp_dump/dump.cs`, `script.json`, `stringliteral.json`) и CLI-инструмент декомпиляции:
   ```powershell
   # Посмотреть методы класса:
   python _recovery_ref/decompile_class.py Receiver --list
   # Получить аннотированный WAT-код методов класса (с именами вызовов C#, строками и float-константами):
   python _recovery_ref/decompile_class.py Lab1Calculation
   ```

## Инженерные правила (обязательны для всех задач)
1. **Не ломать GUID/fileID сцен и префабов:** никогда не пересоздавать `.meta`-файлы существующих скриптов, ассетов и сцен; при миграции dummy-DLL из `Assets/Plugins/` на UPM-пакеты использовать GUID/fileID-ремаппинг.
2. **Unity 6 (`6000.2.8f1`) особенности:**
   - TextMeshPro входит в `com.unity.ugui` (`2.0.0`).
   - Использовать `com.unity.cinemachine` ветки `2.10.x` (или аккуратно мигрировать `CinemachineVirtualCamera`), чтобы сохранить существующие камеры в сценах.
   - Устаревшие API (`FindObjectOfType` и т.п.) заменять на Unity 6 аналоги (`FindFirstObjectByType`) без предупреждений компилятора.
3. **Чистая физика и тесты:** математические расчёты каждой ЛР выделять в чистые C#-классы без `MonoBehaviour` и покрывать NUnit EditMode-тестами строго по `docs/MATH_MODELS.md`.
4. **Работа через официальный `unity` CLI `1.4.0` + `com.unity.pipeline` (`1.2.0`, начиная с Фазы 6):**
   - Обязательно читай скиллы `using-unity` → `unity-cli` и `unity-pipeline` перед работой с Unity!
   - Используй установленный `unity` CLI `1.4.0` (`--project-path "C:\Users\mrart\Документы\Fork\WaveLabs"`) с пакетом `com.unity.pipeline` (`1.2.0`) против открытого Unity `6000.2.8f1` Editor: `unity command script recompile`, `unity command test run`, `unity command scene/gameobject/component`, `unity command editor.playmode`, `unity command script eval`, `unity command capture game_view`, `unity command console status` (не изобретай самописные скриншотеры и не гоняй WebGL-сборки на промежуточных шагах!).
5. **Проверка перед сдачей каждой задачи:**
   - `unity command console status` — 0 ошибок компиляции и 0 console errors;
   - прогон EditMode/PlayMode тестов (`unity command test run`);
   - краткий отчёт об изменённых файлах и результатах верификации для передачи архитектору-верификатору.
