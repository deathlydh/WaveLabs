# Дорожная карта WaveLabs (Unity 6000.2.8f1 · Fast-Track)

> **Формат работы:**
> - **Архитектор / Верификатор (основной чат):** выдаёт промпты по шагам, проверяет диффы/логи/тесты и корректирует курс.
> - **Чат разработки (workspace `C:\Users\mrart\Документы\Fork\WaveLabs`):** выполняет задачи по промптам:
>   - `xhigh` — одиночные последовательные задачи (миграция, сцены, тонкая интеграция, сборка);
>   - `/swarm` — объёмные параллельные задачи (массовое восстановление независимых подсистем/скриптов/лабораторных работ).
>
> **Целевые решения:**
> - Движок: **Unity `6000.2.8f1`** (URP, WebGL + Desktop).
> - VR/XR: **отключён сейчас**, но изолирован так, чтобы в будущем вернуть без переписывания ядра (`#if ENABLE_VR` / заглушки).
> - Цель Фаз 0–5: **100% функциональное повторение WaveLabs** + точные формулы из `docs/MATH_MODELS.md`.
> - Фаза 6: итерация правок и улучшений по твоему списку замечаний.

---

## 1. Аудит зависимостей для миграции на Unity 6000.2.8f1

По аудиту всех `.unity`, `.prefab`, `.asset` файлов в `Assets/` реальные ссылки существуют только на **5 наборов DLL** (остальные 20 dummy-DLL имеют **0 ссылок** в сериализованных ассетах и удаляются безопасно):

| Dummy-DLL в `Assets/Plugins/` | Ссылок в сценах/ассетах | Замена в Unity `6000.2.8f1` |
|---|---|---|
| `UnityEngine.UI.dll` | 672 (34 файла) | `com.unity.ugui` (`2.0.0`, встроенный UPM) |
| `Unity.TextMeshPro.dll` | 172 (16 файлов) | `com.unity.ugui` (`2.0.0` — TMP объединён с uGUI в Unity 6!) |
| `Unity.RenderPipelines.Core.Runtime.dll` + `Universal.Runtime.dll` | 97 + 37 | `com.unity.render-pipelines.universal` (`17.x`) |
| `Cinemachine.dll` | 42 (5 файлов) | `com.unity.cinemachine` (`2.10.x` — полная совместимость с `CinemachineVirtualCamera`) |
| `DOTween.dll` | 1 (`DOTweenSettings.asset`) | **DOTween Free** (Demigiant) |
| `Unity.XR.Interaction.Toolkit.dll` + `OpenXR.dll` | 2 + 2 (4 XR-конфиг ассета) | Убираем XR-DLL сейчас; VR-скрипты оборачиваем в `#if ENABLE_VR` |
| Остальные 20 dummy-DLL (вкл. `Il2CppDummyDll.dll`, `InputSystem`, `Burst`...) | **0** | Удаляем; `com.unity.inputsystem` ставим через UPM |

**Шейдеры (43 материала):** только 4 стандартных (`URP/Lit` — 32, `TMP/SDF` — 9, `TMP/Sprite` — 1, `URP Decal` — 1) + `Quick Outline`. Кастомных шейдеров восстанавливать не нужно.

---

## 2. Матрица задач: `xhigh` vs `/swarm`

| Шаг | Фаза | Задача | Режим | Результат и критерий приёмки |
|---|---|---|---|---|
| **T0.1** | Фаза 0 | Первый Git-коммит baseline + настройка `Packages/manifest.json` под Unity `6000.2.8f1` (URP, uGUI/TMP, InputSystem, Cinemachine 2.10, TestFramework) | `xhigh` | Чистая точка отката в Git; `ProjectVersion.txt` = `6000.2.8f1`; пакеты резолвятся Unity без ошибок |
| **T0.2** | Фаза 0 | Установка DOTween & Quick Outline + Python-ремаппинг GUID/fileID сцен/префабов (UI, TMP, URP, Cinemachine) + удаление всех dummy-DLL + изоляция VR (`#if ENABLE_VR`) + очистка `[Token]`/`[FieldOffset]`/`[Address]` из `.cs` | `xhigh` | Проект открывается в Unity `6000.2.8f1` в batchmode с **0 compile errors** и **0 Missing Scripts** в 5 сценах |
| **T1.1** | Фаза 1 | Переподключение 4 стандартных шейдеров на 43 материалах, проверка URP RenderPipelineAsset / PostProcessing (Unity 6 Compatibility), перегенерация 4 TMP-атласов `Oswald-*` из `.ttf` | `xhigh` | Все 5 сцен рендерятся без розовых материалов и битых кириллических шрифтов |
| **T2.1** | Фаза 2 | Восстановление подсистем ядра, ввода, камеры и всех 3D-интеракций по `_recovery_ref/decompile_class.py` (3 параллельных воркера: Core/Services/Utils · Input/Camera/Magnification · Interaction/Outline) | `/swarm` | Все ~30 скриптов ядра/ввода/интеракций восстановлены, 0 compile errors, в Play Mode работают камера, zoom, подсветка, крутилки, слайдеры и тумблеры |
| **T3.1** | Фаза 3 | Восстановление общих приборов, проводов и UI-системы (3 параллельных воркера: Generator/Receiver/Antenna/Blackboard · TubeRenderer/Wire/Plug/Connectable · UIManager/MainMenu/Menu/Help/Settings/ExtendedButton) | `/swarm` | Работает главное меню, переход в сцены ЛР1–ЛР4, приборы реагируют на ручки/тумблеры, провода рендерятся и коммутируются |
| **T4.1** | Фаза 4 | Чистые математические модули ЛР №1–№4 строго по `docs/MATH_MODELS.md` + полный набор NUnit EditMode Unit-тестов (4 параллельных воркера — по одному на каждую ЛР) | `/swarm` | 100% прохождение EditMode Unit-тестов на формулы, граничные случаи (`A→1`, критические частоты, случайные диапазоны, мм→м, ГГц→Гц, дБ в ЛР4) |
| **T4.2** | Фаза 4 | Восстановление станций и контекстных UI для всех 4 ЛР и подключение к математическим модулям (4 параллельных воркера: ЛР1 `CarriageStation`/`Insertable` · ЛР2 `RotatableStation` · ЛР3 `PlateGenerator`/пластинки/`PlateUiView` · ЛР4 `PowerUnit`/`ChangeWires`) | `/swarm` | Все 4 ЛР полностью работают в Unity Editor от включения приборов до снятия показаний $U_s$ |
| **T5.1** | Фаза 5 | Интеграционное тестирование всех 4 ЛР по методичке Р421, фикс багов стыковки и VR-заглушек | `xhigh` | Все 4 ЛР проходятся без `NullReferenceException` / ошибок в консоли, случайные параметры сбрасываются при старте |
| **T5.2** | Фаза 5 | Настройка и сборка **WebGL** (Unity 6) + проверка в браузере (FPS, шрифты, управление, размер бандла) | `xhigh` | Рабочий WebGL-билд, готовый к заливке на itch.io / Unity Play |
| **T6.x** | Фаза 6 | Правки и улучшения поверх полного клона `WaveLabs` (по твоему списку после приёмки Фазы 5) | `xhigh` / `/swarm` | По утверждённому списку доработок |

---

## 3. Архитектура параллельного выполнения (`/swarm`)

Чтобы агенты в `/swarm` не наступали друг другу на файлы и не ломали `.meta`:
1. **Каждый воркер владеет строго своей папкой `.cs`-файлов** (пересечений по файлам нет).
2. **Воркеры не трогают `.unity`-сцены и `.meta`-файлы** — интеграционные правки сцен (если понадобятся) делаются отдельным `xhigh`-шагом.
3. **Каждый воркер опирается на 2 источника истины:**
   - `_recovery_ref/decompile_class.py <ClassName>` — точное поведение оригинального `WaveLabs` и контракты со сценой;
   - `docs/MATH_MODELS.md` — приоритетный источник истины для всех физических формул.
4. **После каждого шага (T0.1 → T5.2)** ты приносишь результат (список изменений + вывод компиляции/тестов) в чат-верификатор, я проверяю и выдаю следующий промпт.

---

## 4. Главные технические риски (Unity 6000.2.8f1)

| Риск | Как снимаем заранее |
|---|---|
| `TMP` объединён с `com.unity.ugui 2.0` в Unity 6 — изменение GUID компонентов `TextMeshProUGUI` | В **T0.2** проверяем реальные GUID из `Library/PackageCache/com.unity.ugui@*` перед запуском Python-ремаппера |
| `Cinemachine 3.x` переименовал `CinemachineVirtualCamera` → `CinemachineCamera` | Явно фиксируем `com.unity.cinemachine: "2.10.3"` в `manifest.json`, чтобы все 42 ссылки в 5 сценах остались рабочими без пересборки камер |
| `URP 17` в Unity 6 включает RenderGraph по умолчанию (старые RendererFeatures могут жаловаться) | Проверяем `URP-*-Renderer.asset` в **T1.1**; при необходимости включаем Compatibility Mode или обновляем стандартный `DecalRendererFeature` |
| Отсутствие `DOTween` в UPM | Скачиваем бесплатный DOTween Free (Asset Store / Demigiant) и кладём в `Assets/Plugins/Demigiant/DOTween/` на шаге **T0.2** |
| Разночтения старого `game.wasm` и новых PDF-формул | Для поведения UI/приборов сверяемся с `game.wasm`, для **математики показаний $U_s$** — безоговорочный приоритет у `docs/MATH_MODELS.md` |
