# WaveLabs — Project Brief для агентов разработки

> **Актуальный статус и полная инструкция для старта на любом рабочем месте:** см. **[`docs/HANDOFF.md`](HANDOFF.md)**.

## Контекст проекта
- **Цель:** виртуальная лаборатория **WaveLabs** (4 лабораторные работы по радиотехнике, ауд. Р421 УрФУ), полностью восстановленная на Unity 6 и доработанная по замечаниям преподавателя.
- **Эталонный оригинальный билд (для справки по 3D-стендам):** https://play.unity.com/en/games/4b14d003-a719-4aee-a24a-155967572578/wavelabs
- **Целевой движок:** **Unity `6000.2.8f1`** (URP `17.2.0`, uGUI/TMP `2.0.0`, Cinemachine `2.10.3`, InputSystem `1.14.2`, WebGL + Desktop).
- **Git-репозиторий:** `https://github.com/deathlydh/WaveLabs.git` (ветка `main`).
- **VR / XR:** сейчас **отключён** и изолирован под `#if ENABLE_VR` с возможностью вернуть позже без переписывания ядра.

## Текущее состояние репозитория
- **Все 5 сцен полностью рабочие:** `Assets/_WaveProject/_Scenes/` (`MainMenu`, `Lab1`, `Lab2`, `Lab3`, `Lab4`), свет перепечён в Unity 6, `QualitySettings` откалиброван (`WebGL: 2`, `Standalone: 2`).
- **Все ассеты и 3D-стенды 1-в-1:** `Assets/Mesh`, `Assets/GameObject`, `Assets/Texture2D` (включая калиброванные шкалы `Receiver_AnalogScale.png`, `PowerUnit` ammeter и 18 UI-спрайтов `Assets/Texture2D/UI/`), `Assets/Material`, `Assets/Font`.
- **Полная C#-логика и тесты:** чистые физические модели `Lab1Math`–`Lab4Math` строго по `docs/MATH_MODELS.md`, станции ЛР1–ЛР4, `Lab4CableRouter`, UI-система `Dark Precision Lab` (`LabUITheme`, `ControlTooltipUI`, `EquipmentGuideCatalog`, `EquipmentGuideUIView`, `LabEscKeyHandler`), билдер `Assets/Editor/WaveLabsBuilder.cs` + `Assets/link.xml`, **170 EditMode + 27 PlayMode тестов (197/197 Passed)**.
- **Этап проекта:** Фазы 0–5 и шаги Фазы 6 `T6.1`–`T6.6` завершены; остался финальный шаг **`T6.7`** (итоговый WebGL-билд + браузерный smoke-тест).

## Ключевые документы и инструменты
1. **`docs/HANDOFF.md`** — главный документ входа (текущий статус, хронология коммитов, все инварианты, настройка на ноутбуке, готовый промпт для `T6.7`, синхронизация обратно на ПК).
2. **`docs/PHASE6_ROADMAP.md`** — дорожная карта Фазы 6 и реестр всех закрытых правок (`P1`–`P9`, `P1b`, `T1`–`T3`, `U1`, `B1`).
3. **`docs/MATH_MODELS.md`** — официальные формулы всех 4 лабораторных работ (**единственный источник истины для физики**).
4. **`docs/ROADMAP.md`** — историческая дорожная карта восстановления (Фазы 0–5).
5. **`.agents/skills/unity-pipeline/SKILL.md`** — правила управления живым Unity Editor через `unity` CLI и `com.unity.pipeline`.
6. **`_recovery_ref/`** *(в `.gitignore`, локально только на основном ПК, для `T6.7` и новых фич не требуется)* — архив исходного `game.wasm` и скриншоты проверок.

## Инженерные правила (обязательны для всех задач)
1. **Правило `P2` (строгий запрет на методичку внутри приложения):**
   - В `Assets/Scripts/` и `Assets/_WaveProject/_Scenes/` запрещено добавлять кнопки, ссылки (`disk.yandex.ru`, `manual.pdf`) и тексты/спойлеры хода лабораторных работ. Справочник и интерактивный тур описывают только устройство приборов и управление стендом.
2. **Не ломать GUID/fileID сцен и префабов и сохранять 3D-приборы 1-в-1:**
   - Не пересоздавать `.meta`-файлы существующих ассетов; не добавлять лишние кнопки на 3D-корпуса приборов; не ломать `localRotation` в поворотных элементах и рантайм-клонирование мешей в `Outline.cs`.
3. **Unity 6 (`6000.2.8f1`) особенности:**
   - TextMeshPro входит в `com.unity.ugui` (`2.0.0`); используется `com.unity.cinemachine` `2.10.3`.
   - Устаревшие API (`FindObjectOfType` и т.п.) не использовать — только Unity 6 аналоги (`FindFirstObjectByType`) без предупреждений компилятора.
   - В URP 17 под `_SPECULAR_SETUP` управлять свечением индикаторов через `_EmissionColor = Color.black` / восстановление HDR-цвета.
4. **Чистая физика и тесты:**
   - Математику держать в чистых C#-классах (`Lab1Math`–`Lab4Math`) без `MonoBehaviour` и покрывать NUnit EditMode + PlayMode тестами строго по `docs/MATH_MODELS.md`.
5. **Работа через официальный `unity` CLI `1.4.0+` + `com.unity.pipeline` (`1.2.0`):**
   - Обязательно читай `.agents/skills/unity-pipeline/SKILL.md` (и глобальные скиллы `using-unity` → `unity-cli` / `unity-pipeline`, если установлены).
   - Всегда передавай `--project-path "<путь_к_WaveLabs>"` против открытого Unity `6000.2.8f1` Editor (`script recompile`, `test run`, `editor.playmode`, `script eval`, `capture game_view`, `console status`).
6. **Проверка перед сдачей каждой задачи:**
   - `unity command console status` — `compilationFailed: false`, `consoleErrors: 0`;
   - полный прогон EditMode + PlayMode тестов (`100% Passed`);
   - чистый `git status` (при необходимости откатить случайный PlayMode-шум `git checkout -- "Assets/Material/Oswald-*"`);
   - краткий отчёт об изменённых файлах, результатах тестов и скриншотах для верификатора.
