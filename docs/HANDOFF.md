# WaveLabs — Полный Handoff-гайд для продолжения работы (Ноутбук ↔ Основной ПК)

> **Назначение документа:** этот файл даёт любому новому ИИ-агенту (или разработчику на ноутбуке) **100% актуальный контекст проекта WaveLabs**, список уже принятых и верифицированных изменений, жёсткие инженерные инварианты, инструкцию развёртывания с нуля, **готовый промпт для следующего шага `T6.7`** и протокол синхронизации обратно на основной ПК.

---

## 1. Текущий снимок проекта (Snapshot)

| Параметр | Значение |
|---|---|
| **Репозиторий / ветка** | `https://github.com/deathlydh/WaveLabs.git` · ветка `main` |
| **Последний верифицированный кодовый коммит** | `9f87b8b` (`T6.6`: UI/UX-редизайн `Dark Precision Lab`, интерактивный тур и справочник оборудования, ховер-тултипы) |
| **Версия Unity** | **`6000.2.8f1`** (`c9992ac36c34`) |
| **Ключевые пакеты (`Packages/manifest.json`)** | `com.unity.render-pipelines.universal` `17.2.0`, `com.unity.ugui` `2.0.0` (вкл. TMP), `com.unity.cinemachine` `2.10.3`, `com.unity.inputsystem` `1.14.2`, `com.unity.test-framework` `1.6.0`, **`com.unity.pipeline` `1.2.0`**, DOTween, Quick Outline |
| **VR / XR** | Отключён и изолирован под `#if ENABLE_VR` (с возможностью вернуть позже без переписывания ядра) |
| **Сцены в `EditorBuildSettings` (все 5 включены)** | `MainMenu`, `Lab1`, `Lab2`, `Lab3`, `Lab4` (`Assets/_WaveProject/_Scenes/`) |
| **Автотесты (последний независимый прогон на `9f87b8b`)** | **170 / 170 EditMode Passed** + **27 / 27 PlayMode Passed** = **197 / 197 Passed (`0 Failed`)** |
| **Консоль и компиляция Unity Editor** | `compilationFailed: false`, `consoleErrors: 0` |
| **Что осталось по роадмапе Фазы 6** | **Только финальный шаг `T6.7`** (итоговый WebGL-билд `Builds/WebGL` + браузерный smoke-тест всех 5 сцен + финальный push) |

---

## 2. Хронология выполненной работы (Фаза 6: `T6.1`–`T6.6`)

Фазы 0–5 полностью завершены (см. `docs/ROADMAP.md`): проект перенесён на Unity `6000.2.8f1`, все 5 сцен и ~80 скриптов восстановлены, математика 4 ЛР вынесена в чистые классы (`Lab1Math`–`Lab4Math`) и покрыта NUnit-тестами, добавлен `Assets/Editor/WaveLabsBuilder.cs` + `Assets/link.xml`.

В **Фазе 6** каждый шаг прошёл независимую приёмку (код + тесты + визуальный осмотр скриншотов через `unity command capture game_view`):

| Шаг | Коммит | Статус | Закрытые требования и суть изменений |
|---|---|---|---|
| **T6.1** | `327c31d` | ✅ PASS | Установлен `com.unity.pipeline 1.2.0`, глобальный `unity` CLI обновлён до `1.4.0`; исправлены индексы `QualitySettings.asset` (`WebGL: 3 → 2`, `Standalone: 5 → 2`); перепечён свет (`LightingData.asset`) во всех 5 сценах в Unity 6. |
| **T6.2** | `8f92927` | ✅ PASS | **T2, P8, P9:** полная сверка `Lab1Math`–`Lab4Math` с 4 исходными `.docx` и `docs/MATH_MODELS.md`; перевод `RotateInteractable` / `StateRotateInteractable` / `InfiniteRotateInteractable` / стрелок на `localRotation` + `Utils.GetSignedAngleAroundAxis`; фикс дефолта `MultiplierHandle` (`×1`, индекс `0`, `-72°`) по текстуре приёмника; исправление формулы угла в ЛР3 ($\beta_{\text{lab}} = \frac{1}{2}\operatorname{atan2}(1-A^2, 2A\cos\psi)$, устранён скачок $45^\circ$); фикс URP 17 emission (`_EmissionColor = Color.black` вместо отключения `_EMISSION` под `_SPECULAR_SETUP`); единый источник $\theta_{\text{нач}}$ в `PowerUnit`; подтверждены `P8` (`80 дБ` → ~`0`) и `P9` (`PowerToggle` + `FreqHandler` в ЛР1–ЛР4). |
| **T6.3** | `88ca841` | ✅ PASS | **P1–P5:** убрана лишняя надпись `kHz` и отцентрирован цифровой дисплей приёмника в `Lab1`–`Lab4` (**P1**); удалены все кнопки/ссылки методических указаний и URL Яндекс.Диска из `MainMenu`, `MenuUIView`, `Utils` + обновлены тесты (**P2**); добавлена калиброванная аналоговая шкала `0–1.0 A` на амперметре `PowerUnit` в ЛР4 (**P3**); шаг ослабления генератора ЛР4 `0.1 дБ` (`WeakeningStep = 0.1f`, формат `0.0`) + точная подкрутка с `Shift` (`×0.12`) с описанием в управлении (**P4**); живой дисплей угла `0..359 DEG` в `PowerUnit` ЛР4 + отключён неиспользуемый `PowerHandler` и убраны декоративные коллайдеры (**P5**). |
| **T6.4** | `3aee04c` | ✅ PASS | **P6, P7, P1b + фикс `Outline.cs`:** поворотный пирамидальный рупор с дисплеем `DEG` перенесён **налево**, статичный конический с ферритом — **направо**; вместо перекрещивания кабелей сделана анимированная перестановка двух волноводных секций за фланцами перед рупорами (`PowerUnit.cs` + `ChangeWiresUIView.cs`, меши вынесены в `Assets/Mesh/Lab4_*.asset`) (**P7**); все 3 кабеля проложены сзади за `TableMiddle`/`PowerUnit` через `Lab4CableRouter.cs` (**P6**); исправлено обрезание цифры `100` на аналоговой шкале приёмника во всех 4 ЛР новой чёткой калиброванной шкалой `Receiver_AnalogScale.png` (**P1b**); исправлена мутация `sharedMesh` в `Outline.cs` (теперь рантайм-клоны с `HideFlags.DontSave` и подсчётом ссылок — `Assets/Mesh/*.asset` больше не пачкаются в PlayMode). |
| **T6.5** | `1e5d3a7` | ✅ PASS | **T3:** сквозной ИИ-плейтест всех 4 ЛР от лица студента (реальные raycast-клики, измерения сошлись с теорией Р421 в пределах `0.02 мм` / `0.08 дБ`), закрыто 8 найденных багов: сквозные 3D-клики через UI + `SetOverlayInputBlocked` + защита `TMP_InputField`; `anchoredPosition.x` в `MenuUIView`/`HelpUIView`; инвертированный `WaitUntil` в `FovChanger`; мёртвые коллайдеры слоя 6 (`lamp_zero`/`lamp_power`) и перекрытие левой секции в ЛР4; телепорт/дрейф вставки в ЛР1; софтлок кнопки `Назад` в ЛР2; перезапись многозначного ввода и поза повторной вставки в `PlateUiView` ЛР3; опечатки в `MainMenu`. |
| **T6.6** | `9f87b8b` | ✅ PASS | **U1:** единая дизайн-система **`Dark Precision Lab`** (`LabUITheme.cs` + 18 UI-спрайтов `Assets/Texture2D/UI/`) во всех 5 сценах; контекстные ховер-тултипы на 3D-органах (`ControlTooltipUI.cs`); интерактивный пошаговый тур по приборам с подсветкой 3D-цели и справочник оборудования с вкладками (`EquipmentGuideCatalog.cs`, `EquipmentGuideUIView.cs`) строго без спойлеров методички (**P2**); приоритетная обработка `Esc` (`LabEscKeyHandler.cs`); обновлённые настройки с карточкой управления (`Shift`, колесо мыши, `Esc`); добавлены тесты `UiAndEquipmentGuideTests.cs` и 2 PlayMode-теста `T66_*`. |
| **T6.7** | — | 🔄 **NEXT** | **B1:** финальный WebGL-билд (`Builds/WebGL`) через `WaveLabsBuilder.BuildWebGL()`, браузерный smoke-тест всех 5 сцен, финальные правки (если всплывут в браузере), упаковка и push в `origin/main`. |

---

## 3. Критические архитектурные инварианты (НЕ НАРУШАТЬ!)

Любой агент, работающий с проектом дальше, **обязан** сохранять следующие инварианты:

1. **Жёсткий запрет на методические указания внутри приложения (`P2`):**
   - В `Assets/Scripts/` и `Assets/_WaveProject/_Scenes/` должно быть **0** упоминаний `disk.yandex`, `manual.pdf`, `методическ`, `_manualButton` и любых спойлеров хода/ответов лабораторной работы.
   - Интерактивное обучение (`EquipmentGuideUIView`) и тултипы (`ControlTooltipUI`) описывают **только управление стендом и устройство приборов**.
   - Инвариант автоматически проверяется тестом `P2_AllFiveScenes_HaveNoManualButtonsTextsOrRemovedCodeMembers`.
2. **3D-приборы 1-в-1:**
   - Не добавлять инородные кнопки/панели на 3D-корпуса приборов.
   - Шаг `0.1 дБ` в ЛР4 (`P4`) работает через плавное вращение ручки (`WeakeningStep = 0.1f`, формат `0.0`) + удержание **`Shift`** для точной подкрутки (`×0.12`).
   - Накладные аналоговые шкалы (`Receiver_AnalogScale.png` в ЛР1–ЛР4, шкала `0–1.0 A` на `PowerUnit` в ЛР4) не имеют коллайдеров (не мешают raycast).
3. **Математика и локальные повороты (`docs/MATH_MODELS.md`):**
   - Все формулы ЛР1–ЛР4 сверяются исключительно с `docs/MATH_MODELS.md` и EditMode-тестами (`170` тестов).
   - Все вращаемые ручки и рупоры используют `localRotation` + `Utils.GetSignedAngleAroundAxis` (не мировой `Transform.rotation`).
   - В ЛР3 формула угла наклона эллипса: $\beta_{\text{lab}} = \frac{1}{2}\operatorname{atan2}(1 - A^2, 2A\cos\psi)$.
   - В ЛР4 `MultiplierHandle` стартует с `×1` (индекс `0`, `-72°`), $\theta_{\text{нач}}$ хранится в едином источнике (`PowerUnit`), а `80 дБ` опускает сигнал почти в ноль.
4. **Стенд ЛР4 (`P6`–`P7`):**
   - Поворотный пирамидальный рупор с живым индикатором `DEG` (`0..359`) стоит **СЛЕВА**, статичный конический рупор с ферритом — **СПРАВА**.
   - Переключение прямого/обратного направления меняет **волноводные секции за фланцами перед рупорами**, а кабели проведены сзади (`Lab4CableRouter`) и никогда не перекрывают экран/стрелку `PowerUnit`.
5. **URP 17, `Outline.cs`, UI-блокировка ввода и WebGL:**
   - Индикаторы питания в URP 17 управляются через `_EmissionColor = Color.black` / восстановление исходного HDR-цвета (не `DisableKeyword("_EMISSION")` под `_SPECULAR_SETUP`).
   - `Outline.cs` клонирует меши с `HideFlags.DontSave` — `Assets/Mesh/*.asset` должны оставаться чистыми после PlayMode.
   - Все модалки/меню/справка обязаны держать `InputController.SetOverlayInputBlocked(...)` и закрываться по `Esc` через `LabEscKeyHandler`.
   - Для WebGL используются настройки из `Assets/Editor/WaveLabsBuilder.cs` (`Gzip`, `decompressionFallback = true`, `ManagedStrippingLevel.Minimal`, `Assets/link.xml`, `QualitySettings` WebGL = index `2`, heap `32..2048 MB` `Geometric`).
6. **Известный нюанс TMP после PlayMode (не баг):**
   - После запуска PlayMode-тестов TextMeshPro иногда пересчитывает `_ScaleRatioA/B/C` в трёх файлах:
     - `Assets/Material/Oswald-Bold Atlas Material.mat`
     - `Assets/Material/Oswald-Medium Atlas Material.mat`
     - `Assets/Material/Oswald-SemiBold Atlas Material.mat`
   - Если вы намеренно не редактировали шрифты, перед коммитом откатывайте этот шум:
     ```bash
     git checkout -- "Assets/Material/Oswald-*"
     ```

---

## 4. Чеклист развёртывания на ноутбуке (с чистого листа)

### Шаг 1. Клонировать репозиторий
```bash
git clone https://github.com/deathlydh/WaveLabs.git
cd WaveLabs
```
> **Важно про `.gitignore`:** папки `Library/`, `Builds/` и `_recovery_ref/` в Git не хранятся и **не нужны** для дальнейшей работы и шага `T6.7`:
> - `Library/` пересоберётся автоматически при первом открытии в Unity;
> - `Builds/WebGL/` будет сгенерирован с нуля на шаге `T6.7`;
> - `_recovery_ref/` содержал исходные бинарники реверс-инжиниринга из Фаз 0–5; все скрипты, сцены и ассеты уже в Git (`WaveLabsBuilder.BuildWebGL()` сам создаст папку `_recovery_ref/` для JSON-отчёта сборки).

### Шаг 2. Установить Unity `6000.2.8f1` + WebGL Build Support
- Откройте **Unity Hub** → Installs → установите точно версию **`6000.2.8f1`** (`c9992ac36c34`).
- Обязательно отметьте модуль **WebGL Build Support** (без него не соберётся `T6.7`!).
- (Опционально) модуль для текущей ОС (Windows/macOS/Linux Build Support), если понадобится десктопный билд.

### Шаг 3. Установить официальный `unity` CLI (`1.4.0+`)
- **Windows (PowerShell):**
  ```powershell
  irm https://unity.com/install.ps1 | iex
  unity --version
  ```
- **macOS / Linux:**
  ```bash
  curl -fsSL https://unity.com/install.sh | sh
  unity --version
  ```

### Шаг 4. Открыть проект и проверить живой Editor + Pipeline
1. Откройте папку `WaveLabs` в **Unity `6000.2.8f1`** (первый импорт займёт ~2–5 минут; `com.unity.pipeline 1.2.0` и все UPM-пакеты подтянутся автоматически из `Packages/manifest.json`).
2. Проверьте подключение CLI (всегда передавайте `--project-path "<путь_к_WaveLabs>"`):
   ```bash
   unity status --project-path "<путь_к_WaveLabs>" --until-ready
   unity command editor set_auto_tick --enabled true --project-path "<путь_к_WaveLabs>"
   unity command editor status --project-path "<путь_к_WaveLabs>"
   unity command console status --project-path "<путь_к_WaveLabs>"
   ```
   Ожидаемо: `status: ready`, `compilationFailed: false`, `consoleErrors: 0`.
3. Полезные заметки по тестам через `unity` CLI `1.4.0`:
   - `unity command test run --mode editor --format json --project-path "<путь>"` выводит **NDJSON** (по одному JSON-объекту на строку).
   - `unity command test run --mode playmode --async-tests true --wait --format json --project-path "<путь>"` выводит **один JSON-объект** с `summary: { total: 27, passed: 27, failed: 0 }`.
   - Полный справочник по pipeline-командам уже лежит в репозитории: `.agents/skills/unity-pipeline/SKILL.md`.

---

## 5. Готовый Промпт №16 — Шаг `T6.7` (`xhigh`): Финальный WebGL-билд + браузерный smoke-тест

Скопируйте текст ниже в новый чат агента-исполнителя на ноутбуке (после открытия `WaveLabs` в Unity `6000.2.8f1`):

```text
Задача: выполнить финальный шаг T6.7 дорожной карты WaveLabs (docs/PHASE6_ROADMAP.md) — итоговая сборка WebGL (Builds/WebGL) и полный браузерный smoke-тест всех 5 сцен.

Перед началом обязательно прочитай:
1. docs/HANDOFF.md (текущий статус, коммиты и критические инварианты — ничего из них не нарушать!)
2. docs/PHASE6_ROADMAP.md
3. Assets/Editor/WaveLabsBuilder.cs и Assets/link.xml
4. .agents/skills/unity-pipeline/SKILL.md

Работай с открытым Unity 6000.2.8f1 Editor через официальный `unity` CLI (`--project-path "<текущая_папка_репозитория>"`).

План выполнения T6.7:
1. Предварительная проверка (Pre-build Gate):
   - Убедись, что Editor готов (`unity status --until-ready`), включи `editor set_auto_tick --enabled true`.
   - Проверь `unity command console status` (`compilationFailed: false`, `consoleErrors: 0`).
   - Прогони полный набор автотестов:
     * EditMode (`--mode editor`) — должно быть 170/170 Passed (0 Failed);
     * PlayMode (`--mode playmode --async-tests true --wait`) — должно быть 27/27 Passed (0 Failed).
   - Проверь `EditorBuildSettings` (все 5 сцен включены: MainMenu, Lab1, Lab2, Lab3, Lab4), `QualitySettings.asset` (WebGL = index 2), наличие `Assets/link.xml`.
   - Если PlayMode задел `Assets/Material/Oswald-* Atlas Material.mat` (`_ScaleRatioA/B/C`), откати их (`git checkout -- "Assets/Material/Oswald-*"`).

2. Сборка финального WebGL-билда:
   - Выполни `WaveLabsBuilder.BuildWebGL()` (через `unity command script eval "WaveLabsBuilder.BuildWebGL();" --timeout 900` или через batchmode, если Editor нужно переключить на WebGL target).
   - Убедись, что сборка завершилась со статусом `Succeeded`, `totalErrors: 0`, создала `Builds/WebGL/index.html` + `Builds/WebGL/Build/*` и отчёт `_recovery_ref/t52_webgl_build_report.json`.
   - Зафиксируй время сборки, размеры файлов в `Builds/WebGL/Build/` и общий размер билда.

3. Локальный HTTP-сервер и браузерный smoke-тест всех 5 сцен:
   - Подними локальный HTTP-сервер для `Builds/WebGL` (например, на `http://127.0.0.1:8080`, проверив корректную работу с `decompressionFallback = true` и/или `Content-Encoding: gzip`).
   - Открой `http://127.0.0.1:8080` в реальном браузере и проведи полный визуальный + функциональный smoke-тест:
     * MainMenu: загрузка без ошибок в консоли браузера (0 JS/WASM/IL2CPP/404 ошибок), чёткая кириллица в новом UI `Dark Precision Lab`, открытие Настроек (видна карточка управления и `Shift`), открытие Справочника оборудования, проверка `P2` (ни одной кнопки/ссылки/упоминания методички).
     * Lab1, Lab2, Lab3, Lab4 (проверить КАЖДУЮ из 4 сцен):
       - сцена загружается и рендерится с нормальной яркостью, без розовых материалов и обрезанных шрифтов;
       - наведение на 3D-приборы показывает нижний ховер-тултип;
       - запускается интерактивный тур по оборудованию и открывается справочник по вкладкам, `Esc` корректно закрывает окна / открывает меню;
       - включение генератора (`PowerToggle` + свечение лампы) и вращение ручек работают в браузере (mouse drag + `Shift` fine adjust + колесо мыши);
       - в Lab1–Lab4 на приёмнике нет `kHz`, аналоговая шкала `0..100` не обрезана;
       - в Lab4 дополнительно проверить: шкалу амперметра `0–1.0 A`, шаг генератора `0.1 дБ` (`0.0`) + `Shift`, поворотный рупор СЛЕВА с живыми `DEG`, статичный СПРАВА, кабели сзади не перекрывают `PowerUnit`, переключение волноводных секций (прямое/обратное), падение сигнала при `80 дБ`;
       - возврат в `MainMenu` из ЛР проходит чисто без залипаний и ошибок в консоли браузера.
   - Сделай скриншоты из браузера (`_recovery_ref/screenshots/t67_*.png`) для MainMenu и всех 4 ЛР.
   - Останови локальный HTTP-сервер по завершении проверки.

4. Исправление WebGL-специфичных проблем (если обнаружатся):
   - Если в браузере нашёлся IL2CPP stripping / shader / TMP / UI / Input / WebGL-баг — исправь минимально и аккуратно, перепрогони EditMode + PlayMode (100% зелёные), пересобери `Builds/WebGL` и повторно проверь в браузере.

5. Финализация и упаковка:
   - Собери готовый архив `Builds/WaveLabs_WebGL.zip` (содержимое папки `Builds/WebGL/` в корне архива — готово к загрузке на itch.io / Unity Play).
   - Проверь `git status` (убедись, что `Builds/` и `_recovery_ref/` не трекаются; откати случайный шум `Oswald-* Atlas Material.mat`, если не менялись намеренно).
   - Если были правки кода/настроек/сцены — закоммить и `git push origin main`.
   - Верни подробный отчёт: статус EditMode/PlayMode, метрики сборки WebGL, список проверок по всем 5 сценам в браузере, 0 ошибок в консоли браузера, пути к скриншотам `_recovery_ref/screenshots/t67_*.png` и путь к `Builds/WaveLabs_WebGL.zip`.
```

---

## 6. Стартовые промпты для чатов на ноутбуке

### А. Если открываешь чат-исполнитель (для новых фич/правок после `T6.7`)
```text
Ознакомься с проектом WaveLabs: прочитай docs/HANDOFF.md, docs/PHASE6_ROADMAP.md, docs/PROJECT_BRIEF.md и .agents/skills/unity-pipeline/SKILL.md.
Соблюдай все инварианты из раздела 3 docs/HANDOFF.md (особенно P2 — никаких ссылок/текстов методички внутри приложения, 3D-приборы 1-в-1, localRotation, URP 17 emission, 100% зелёные EditMode и PlayMode тесты).
Работай с открытым Unity 6000.2.8f1 Editor через `unity` CLI (`--project-path ...`).
После подтверждения контекста скажи, что готов к задаче: <опиши задачу>.
```

### Б. Если хочешь временного агента-верификатора на ноутбуке (пока в отъезде)
```text
Ты — мой строгий Архитектор и Верификатор для Unity-проекта WaveLabs.
КОД, сцены и ассеты ты НЕ ПИШЕШЬ (редактировать можно только markdown-документацию по моему прямому запросу).
Прочитай docs/HANDOFF.md, docs/PHASE6_ROADMAP.md и docs/PROJECT_BRIEF.md, проверь `git log -n 10 --oneline` и `git status`.
Твоя задача: проверять работу агентов-исполнителей по реальным git diff, независимым прогонам EditMode/PlayMode тестов, `unity command console status` и скриншотам, сверять с инвариантами из docs/HANDOFF.md и выдавать следующие промпты.
```

---

## 7. Как синхронизироваться обратно на основной ПК (Return-to-PC)

### Перед возвращением (на ноутбуке)
1. Проверь чистоту репозитория:
   ```bash
   git status -sb
   ```
   - Если висят только непрошенные правки `Assets/Material/Oswald-* Atlas Material.mat` после PlayMode — откати их: `git checkout -- "Assets/Material/Oswald-*"`.
   - Папки `Builds/`, `Library/`, `_recovery_ref/` игнорируются `.gitignore` — их в Git не коммитим.
2. Закоммить все выполненные правки (и при желании допиши 3–5 строк в раздел 8 ниже «Журнал работы на ноутбуке» с хешами коммитов и результатами `T6.7`) и отправь на GitHub:
   ```bash
   git push origin main
   ```

### По возвращении (на основном ПК)
1. В папке `C:\Users\mrart\Документы\Fork\WaveLabs` выполни:
   ```powershell
   git pull --ff-only origin main
   ```
   Если Unity Editor открыт, дай ему обновить ассеты и перекомпилировать скрипты.
2. Вернись в основной чат-верификатор (`1eebb904-cb8c-44f7-a145-3363525f5009`) и напиши:
   > «Я вернулся, спуллил изменения с ноута. Проверь `git log`, `docs/HANDOFF.md` и продолжим.»

---

## 8. Журнал работы на ноутбуке *(заполняется в поездке)*

- *(Пока пусто — базовая точка перед отъездом: кодовый коммит `9f87b8b`, `T6.1`–`T6.6` PASS, 197/197 тестов Passed, следующий шаг — `T6.7`.)*
