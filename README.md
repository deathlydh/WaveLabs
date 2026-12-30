# WaveLabs (Unity 6000.2.8f1)

Виртуальная лаборатория по курсу радиотехники (4 лабораторные работы, ауд. Р421 УрФУ) на **Unity `6000.2.8f1`** (URP 17, uGUI/TMP 2.0, Cinemachine 2.10, WebGL + Desktop).

> **Текущий статус (ветка `main`):**
> - Фазы 0–5 (полное восстановление 5 сцен, 4 ЛР, физики и тестов) — **✅ завершены**.
> - Фаза 6 шаги **`T6.1`–`T6.6`** (освещение Unity 6, аудит матмоделей, все правки преподавателя `P1`–`P9` + `P1b`, сквозной ИИ-плейтест `T3`, редизайн UI/UX `Dark Precision Lab` + интерактивное обучение по оборудованию + контекстные ховер-тултипы `U1`) — **✅ завершены и верифицированы** (`9f87b8b`, **170/170 EditMode + 27/27 PlayMode = 197/197 Passed**, `0` console errors).
> - **Остался финальный шаг:** **`T6.7`** — итоговая сборка WebGL (`Builds/WebGL`), браузерный smoke-тест всех 5 сцен и публикация.

## Документация проекта (с чего начать агенту или разработчику)

1. **[`docs/HANDOFF.md`](docs/HANDOFF.md)** — **НАЧАТЬ ОТСЮДА!** Полный контекст проекта для продолжения на ноутбуке / новом рабочем месте: хронология коммитов, критические инженерные инварианты, чеклист развёртывания, **готовый промпт для шага `T6.7`**, шаблоны промптов для агентов и инструкция обратной синхронизации с основным ПК.
2. **[`docs/PHASE6_ROADMAP.md`](docs/PHASE6_ROADMAP.md)** — дорожная карта Фазы 6, реестр всех правок (`T1`–`T3`, `P1`–`P9`, `P1b`, `U1`, `B1`) и их актуальный статус.
3. **[`docs/PROJECT_BRIEF.md`](docs/PROJECT_BRIEF.md)** — краткий технический бриф и инженерные правила проекта.
4. **[`docs/MATH_MODELS.md`](docs/MATH_MODELS.md)** — единственный источник истины по физике и формулам ЛР №1–№4.
5. **[`docs/ROADMAP.md`](docs/ROADMAP.md)** — историческая дорожная карта восстановления (Фазы 0–5).
6. **[`.agents/skills/unity-pipeline/SKILL.md`](.agents/skills/unity-pipeline/SKILL.md)** — инструкция по управлению живым Unity Editor через `unity` CLI (`1.4.0+`) и `com.unity.pipeline` (`1.2.0`).

## Быстрый старт на новом компьютере

```bash
git clone https://github.com/deathlydh/WaveLabs.git
cd WaveLabs
```

1. Установите **Unity `6000.2.8f1`** через Unity Hub с модулем **WebGL Build Support**.
2. Установите официальный **`unity` CLI (`1.4.0+`)**:
   - Windows (PowerShell): `irm https://unity.com/install.ps1 | iex`
   - macOS / Linux: `curl -fsSL https://unity.com/install.sh | sh`
3. Откройте папку `WaveLabs` в Unity `6000.2.8f1`, дождитесь импорта и проверьте подключение:
   ```bash
   unity status --project-path "<путь_к_WaveLabs>" --until-ready
   unity command console status --project-path "<путь_к_WaveLabs>"
   ```
4. Передайте ИИ-агенту файл **`docs/HANDOFF.md`** — в нём собрано всё необходимое для выполнения **`T6.7`** и дальнейших доработок.
