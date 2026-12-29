using System;
using System.Collections.Generic;

namespace WaveProject.UI
{
	public enum LabId
	{
		MainMenu = 0,
		Lab1 = 1,
		Lab2 = 2,
		Lab3 = 3,
		Lab4 = 4
	}

	public enum GuideCategory
	{
		Controls = 0,
		Generator = 1,
		Receiver = 2,
		Stand = 3
	}

	public enum GuideAccent
	{
		Neutral = 0,
		Amber = 1,
		Cyan = 2
	}

	public sealed class LabMetadata
	{
		public LabId Id { get; }
		public string Badge { get; }
		public string HudTitle { get; }
		public string CardTitle { get; }
		public string CardTag { get; }
		public string StandSummary { get; }
		public int BuildIndex { get; }

		public LabMetadata(LabId id, string badge, string hudTitle, string cardTitle, string cardTag, string standSummary, int buildIndex)
		{
			Id = id;
			Badge = badge;
			HudTitle = hudTitle;
			CardTitle = cardTitle;
			CardTag = cardTag;
			StandSummary = standSummary;
			BuildIndex = buildIndex;
		}
	}

	public sealed class TourStepInfo
	{
		public string Title { get; }
		public string Body { get; }
		public string Tip { get; }
		public string TargetKey { get; }
		public string TargetLabel { get; }

		public TourStepInfo(string title, string body, string tip, string targetKey, string targetLabel)
		{
			Title = title;
			Body = body;
			Tip = tip;
			TargetKey = targetKey;
			TargetLabel = targetLabel;
		}
	}

	public sealed class EquipmentItemInfo
	{
		public string Name { get; }
		public string Badge { get; }
		public string Description { get; }
		public GuideAccent Accent { get; }

		public EquipmentItemInfo(string name, string badge, string description, GuideAccent accent = GuideAccent.Neutral)
		{
			Name = name;
			Badge = badge;
			Description = description;
			Accent = accent;
		}
	}

	public readonly struct ControlTooltipInfo
	{
		public string Title { get; }
		public string Hint { get; }
		public bool SupportsFineAdjustment { get; }

		public ControlTooltipInfo(string title, string hint, bool supportsFineAdjustment = false)
		{
			Title = title;
			Hint = hint;
			SupportsFineAdjustment = supportsFineAdjustment;
		}

		public bool IsValid => !string.IsNullOrEmpty(Title);
	}

	/// <summary>
	/// Pure C# catalog of WaveLabs equipment, interactive controls, hover tooltips,
	/// and guided tours for all four laboratory stands.
	/// Strictly covers instruments, knobs, toggles, displays, and camera/input controls.
	/// </summary>
	public static class EquipmentGuideCatalog
	{
		private static readonly LabMetadata[] Labs =
		{
			new LabMetadata(
				LabId.Lab1,
				"ЛР №1",
				"ЛР №1 · Прямоугольный волновод",
				"Прямоугольный волновод (H10)",
				"Волна H10",
				"Волноводная линия, КЗ-поршень, штырь и петля",
				1),
			new LabMetadata(
				LabId.Lab2,
				"ЛР №2",
				"ЛР №2 · Круглый волновод",
				"Круглый волновод (E01, H11)",
				"Волны E01 / H11",
				"Поворотная секция, плавный и ступенчатый переходы",
				2),
			new LabMetadata(
				LabId.Lab3,
				"ЛР №3",
				"ЛР №3 · Поляризация волн",
				"Поляризация волн",
				"Фазовые пластинки",
				"Квадратный волновод, металл./диэлектр. пластинки, рупор",
				3),
			new LabMetadata(
				LabId.Lab4,
				"ЛР №4",
				"ЛР №4 · Эффект Фарадея",
				"Эффект Фарадея в феррите",
				"Шаг 0.1 дБ · Феррит",
				"Источник тока, шаг 0.1 дБ, перестановка секций",
				4)
		};

		private static readonly EquipmentItemInfo[] ControlsGuideItems =
		{
			new EquipmentItemInfo(
				"Обзор камеры",
				"ПКМ + мышь",
				"Зажмите правую кнопку мыши и перемещайте курсор, чтобы повернуть камеру и осмотреть шкалы приборов под нужным углом.",
				GuideAccent.Cyan),
			new EquipmentItemInfo(
				"Перемещение вокруг стенда",
				"W A S D",
				"Сдвигает точку наблюдения вдоль и поперёк стола, чтобы подойти ближе к генератору, приёмнику или волноводному тракту.",
				GuideAccent.Neutral),
			new EquipmentItemInfo(
				"Приближение (зум)",
				"Колесо мыши",
				"Плавно изменяет угол обзора камеры для удобного считывания показаний цифровых табло и стрелочных индикаторов.",
				GuideAccent.Neutral),
			new EquipmentItemInfo(
				"Тумблеры, кнопки и ручки",
				"ЛКМ",
				"Короткий клик ЛКМ переключает тумблеры или открывает окно выбора детали. Для ручек, кареток, поршня и рупора зажмите ЛКМ и тяните мышью.",
				GuideAccent.Cyan),
			new EquipmentItemInfo(
				"Точная настройка",
				"Shift + ЛКМ",
				"Удерживайте Shift во время вращения ручек или перемещения элементов — шаг движения уменьшается для точной установки 0.1 дБ, тока 0.01 А, градусов и миллиметров.",
				GuideAccent.Amber),
			new EquipmentItemInfo(
				"Закрытие активного окна",
				"Esc",
				"Последовательно закрывает обучение, панель управления, меню настроек или открытое окно выбора узла стенда.",
				GuideAccent.Neutral)
		};

		private static readonly EquipmentItemInfo[] GeneratorGuideItems =
		{
			new EquipmentItemInfo(
				"Тумблер «Сеть» и индикатор питания",
				"ЛКМ",
				"Включает и выключает высокочастотный генератор Г4-83. При включении загорается световой индикатор и активируются цифровые табло.",
				GuideAccent.Amber),
			new EquipmentItemInfo(
				"Ручка настройки частоты",
				"7500–10500 МГц",
				"Задаёт рабочую частоту генератора в сантиметровом диапазоне. Значение отображается на левом цифровом индикаторе в МГц. С клавишей Shift частота подстраивается плавно.",
				GuideAccent.Cyan),
			new EquipmentItemInfo(
				"Ручка уровня сигнала (ЛР №1–№3)",
				"Плавная регулировка",
				"Изменяет амплитуду выходного СВЧ-сигнала генератора, позволяя вывести стрелку приёмного усилителя в удобный участок шкалы.",
				GuideAccent.Neutral),
			new EquipmentItemInfo(
				"Ручка ослабления (ЛР №4)",
				"20.0–80.0 дБ · шаг 0.1",
				"Устанавливает затухание встроенного аттенюатора в децибелах (отображается на правом табло с точностью до десятых). Удерживайте Shift для точного подбора 0.1 дБ.",
				GuideAccent.Amber),
			new EquipmentItemInfo(
				"Цифровые табло генератора",
				"Индикация",
				"Левое табло показывает текущую частоту в МГц, правое табло (в ЛР №4) — ослабление в дБ. При выключенном питании индикаторы показывают 0.",
				GuideAccent.Neutral)
		};

		private static readonly EquipmentItemInfo[] ReceiverGuideItems =
		{
			new EquipmentItemInfo(
				"Тумблер «Сеть»",
				"ЛКМ",
				"Подаёт питание на приёмный усилитель. Рядом загорается индикатор питания, а стрелка и цифровое табло начинают отслеживать входной уровень.",
				GuideAccent.Amber),
			new EquipmentItemInfo(
				"Тумблер «Уст. 0» (установка нуля)",
				"ЛКМ",
				"Переключает прибор в режим контроля нулевого смещения: входной СВЧ-сигнал отключается, и шкала показывает только положение механического/электрического нуля.",
				GuideAccent.Cyan),
			new EquipmentItemInfo(
				"Ручка коррекции нуля",
				"Shift — точно",
				"Смещает начальное положение стрелки и цифрового отсчёта. Удобно выставлять ноль при включённом тумблере «Уст. 0».",
				GuideAccent.Neutral),
			new EquipmentItemInfo(
				"Ручка усиления",
				"Плавная регулировка",
				"Регулирует чувствительность приёмного усилителя, масштабируя показания стрелочного и цифрового индикаторов.",
				GuideAccent.Neutral),
			new EquipmentItemInfo(
				"Переключатель множителя шкалы (ЛР №4)",
				"×1 · ×10 · ×100 · ×1000 · ×10000",
				"Ступенчато ослабляет чувствительность приёмника в 1, 10, 100, 1000 или 10000 раз, чтобы сильный сигнал не зашкаливал.",
				GuideAccent.Amber),
			new EquipmentItemInfo(
				"Стрелочный и цифровой индикаторы",
				"Шкала 0–100",
				"Отображают относительный уровень принятого сигнала на калиброванной аналоговой шкале со стрелкой и на цифровом дисплее под ней.",
				GuideAccent.Neutral)
		};

		private static readonly Dictionary<LabId, EquipmentItemInfo[]> StandGuideItems = new Dictionary<LabId, EquipmentItemInfo[]>
		{
			{
				LabId.Lab1,
				new[]
				{
					new EquipmentItemInfo(
						"Измерительная секция (штырь / петля)",
						"ЛКМ по головке",
						"Открывает окно выбора типа зонда (электрический штырь или магнитная петля) и щели установки: продольной или поперечной.",
						GuideAccent.Amber),
					new EquipmentItemInfo(
						"Кнопка «Убрать секцию»",
						"Всплывающая кнопка",
						"Появляется над установленным зондом и плавно возвращает измерительную секцию на исходное место для переустановки.",
						GuideAccent.Neutral),
					new EquipmentItemInfo(
						"Короткозамыкающий поршень",
						"0–70 мм · Shift",
						"Перемещается вдоль оси прямоугольного волновода; текущая координата отображается на цифровом табло в миллиметрах.",
						GuideAccent.Cyan),
					new EquipmentItemInfo(
						"Продольная каретка",
						"0–172 мм · Shift",
						"Сдвигает зонд вдоль продольной щели волноводной линии. Положение каретки в мм выводится на встроенном индикаторе.",
						GuideAccent.Cyan),
					new EquipmentItemInfo(
						"Поперечная каретка",
						"0–23 мм · Shift",
						"Перемещает зонд поперёк широкой стенки прямоугольного волновода с цифровым отсчётом координаты в мм.",
						GuideAccent.Cyan)
				}
			},
			{
				LabId.Lab2,
				new[]
				{
					new EquipmentItemInfo(
						"Сменный волноводный переход",
						"ЛКМ по переходу",
						"Клик по установленному переходу переводит камеру на узел стыковки: выдвиньте деталь, выберите плавный или ступенчатый переход и вставьте обратно до упора.",
						GuideAccent.Amber),
					new EquipmentItemInfo(
						"Поворотная измерительная секция",
						"0–360° · Shift",
						"Вращается вокруг оси круглого волновода на полный оборот. Текущий угол отображается на цифровом табло в градусах.",
						GuideAccent.Cyan),
					new EquipmentItemInfo(
						"Короткозамыкающий поршень",
						"0–70 мм · Shift",
						"Подвижный поршень в конце круглого волновода; его координата выводится в миллиметрах на цифровом индикаторе.",
						GuideAccent.Cyan)
				}
			},
			{
				LabId.Lab3,
				new[]
				{
					new EquipmentItemInfo(
						"Металлическая и диэлектрическая пластинки",
						"ЛКМ по лотку",
						"Клик по лотку на столе открывает окно задания параметров: длина l (1–200 мм), толщина t (0.1–5 мм) и проницаемость ε (2–10 для диэлектрика). Значения вводятся слайдером или с клавиатуры.",
						GuideAccent.Amber),
					new EquipmentItemInfo(
						"Установка и удаление пластинки",
						"Перетаскивание / кнопка",
						"После нажатия «Применить» зажмите ЛКМ на пластинке и задвиньте её в квадратный волновод. Кнопка «Убрать пластинку» извлекает её обратно.",
						GuideAccent.Neutral),
					new EquipmentItemInfo(
						"Передающий рупор",
						"Зажать ЛКМ · Shift",
						"Перемещается вдоль направляющей, изменяя расстояние между излучающим и приёмным рупорами.",
						GuideAccent.Cyan),
					new EquipmentItemInfo(
						"Приёмный поворотный рупор",
						"0–360° · Shift",
						"Вращается вокруг оси тракта на полный оборот; угол поворота отображается на цифровом индикаторе DEG.",
						GuideAccent.Cyan)
				}
			},
			{
				LabId.Lab4,
				new[]
				{
					new EquipmentItemInfo(
						"Источник тока катушки",
						"Сеть · 0.00–1.00 А",
						"Содержит тумблер питания, ручку регулировки тока (с Shift — плавно по 0.01 А), калиброванный стрелочный амперметр и цифровой индикатор тока.",
						GuideAccent.Amber),
					new EquipmentItemInfo(
						"Поворотный пирамидальный рупор (слева)",
						"0–360° · Shift",
						"Вращается вокруг продольной оси на 0–360°. Цифровое табло DEG под рупором показывает текущий угол поворота.",
						GuideAccent.Cyan),
					new EquipmentItemInfo(
						"Статичный конический рупор с ферритом (справа)",
						"Ферритовая секция",
						"Неподвижный круглый волновод с ферритовым стержнем внутри намагничивающей катушки, питаемой от источника тока.",
						GuideAccent.Neutral),
					new EquipmentItemInfo(
						"Волноводные секции (прямое / обратное включение)",
						"ЛКМ по секциям",
						"Клик по волноводной секции или разъёму открывает окно смены направления: секции генератора и приёмника автоматически меняются местами перед рупорами.",
						GuideAccent.Amber)
				}
			}
		};

		private static readonly Dictionary<LabId, TourStepInfo[]> TourSteps = new Dictionary<LabId, TourStepInfo[]>
		{
			{
				LabId.Lab1,
				new[]
				{
					new TourStepInfo(
						"Управление камерой и точная настройка",
						"Осматривайте стенд правой кнопкой мыши, перемещайтесь клавишами WASD и приближайте шкалы колесом. Для ручек, кареток и поршня зажмите ЛКМ и тяните мышью.",
						"Удерживайте Shift во время перетаскивания для плавной точной настройки.",
						string.Empty,
						string.Empty),
					new TourStepInfo(
						"Генератор Г4-83",
						"Включите питание тумблером «Сеть». Левая ручка задаёт частоту (7500–10500 МГц) с выводом на табло, правая регулирует уровень выходного сигнала.",
						"При наведении на любую ручку внизу экрана появляется подсказка с её назначением.",
						"Generator",
						"Генератор Г4-83"),
					new TourStepInfo(
						"Приёмный усилитель и «Уст. 0»",
						"Включите тумблер «Сеть» на приёмнике. Тумблер «Уст. 0» переводит прибор в режим проверки нуля, который подстраивается ручкой коррекции. Ручка усиления меняет масштаб шкалы.",
						"Считывайте показания по аналоговой стрелке или цифровому табло под ней.",
						"Receiver",
						"Приёмный усилитель"),
					new TourStepInfo(
						"Короткозамыкающий поршень",
						"Подвижный поршень в торце волноводной линии перемещается в диапазоне 0–70 мм. Его точное положение выводится на цифровом индикаторе в миллиметрах.",
						"Зажмите Shift + ЛКМ, чтобы смещать поршень на доли миллиметра.",
						"Piston",
						"КЗ-поршень"),
					new TourStepInfo(
						"Измерительная секция: штырь и петля",
						"Нажмите ЛКМ на измерительную головку, чтобы выбрать тип зонда (штырь или петля) и щель установки (продольную или поперечную). После установки появится кнопка «Убрать секцию».",
						"Переустанавливать секцию можно в любой момент без перезапуска сцены.",
						"InsertableWaveguides",
						"Измерительная секция"),
					new TourStepInfo(
						"Продольная и поперечная каретки",
						"Перемещайте зонд вдоль продольной щели (0–172 мм) или поперёк широкой стенки волновода (0–23 мм). Координата выбранной каретки отображается на цифровом табло.",
						"Все подробности по каждому прибору всегда доступны во вкладке «Справочник».",
						"Stand",
						"Каретки волновода")
				}
			},
			{
				LabId.Lab2,
				new[]
				{
					new TourStepInfo(
						"Управление камерой и точная настройка",
						"Вращайте обзор правой кнопкой мыши, двигайте камеру клавишами WASD и используйте колесо мыши для зума. Для ручек, секции и поршня зажмите ЛКМ и тяните.",
						"Клавиша Shift включает замедленный режим для точного выставления градусов и миллиметров.",
						string.Empty,
						string.Empty),
					new TourStepInfo(
						"Генератор Г4-83",
						"Включите генератор тумблером «Сеть». Отрегулируйте рабочую частоту (7500–10500 МГц) и уровень выходного сигнала поворотными ручками на передней панели.",
						"Подсказка внизу экрана показывает название органа управления под курсором.",
						"Generator",
						"Генератор Г4-83"),
					new TourStepInfo(
						"Приёмный усилитель",
						"Включите питание приёмника. Используйте тумблер «Уст. 0» и ручку коррекции для выставления нуля, а ручку усиления — для выбора удобного масштаба шкалы.",
						"Если стрелка доходит до 100, уменьшите усиление приёмника или уровень генератора.",
						"Receiver",
						"Приёмный усилитель"),
					new TourStepInfo(
						"Сменный волноводный переход",
						"Нажмите ЛКМ на переход между прямоугольным и круглым волноводами. Выдвиньте деталь, выберите в окне плавный или ступенчатый переход и задвиньте его обратно до упора.",
						"Чтобы отменить замену перехода, нажмите кнопку «Назад» или клавишу Esc.",
						"Connector",
						"Волноводный переход"),
					new TourStepInfo(
						"Поворотная секция и КЗ-поршень",
						"Вращайте круглую измерительную секцию на 0–360° и сдвигайте короткозамыкающий поршень на 0–70 мм. Текущий угол в градусах и координата в мм видны на цифровых табло.",
						"Удерживайте Shift для точной подстройки угла поворотной секции.",
						"RotatingStation",
						"Поворотная секция и поршень")
				}
			},
			{
				LabId.Lab3,
				new[]
				{
					new TourStepInfo(
						"Управление камерой и точная настройка",
						"Осматривайте установку с помощью ПКМ + мышь, перемещайтесь клавишами WASD и приближайте шкалы колесом. Ручки и рупоры регулируются зажатием ЛКМ и движением мыши.",
						"Удерживайте Shift при вращении рупора и ручек для точного позиционирования.",
						string.Empty,
						string.Empty),
					new TourStepInfo(
						"Генератор Г4-83",
						"Включите генератор тумблером «Сеть», настройте рабочую частоту (7500–10500 МГц) и выберите уровень сигнала перед началом работы со стендом.",
						"Наводите курсор на элементы панели — нижняя подсказка подскажет доступное действие.",
						"Generator",
						"Генератор Г4-83"),
					new TourStepInfo(
						"Приёмный усилитель",
						"Включите приёмник тумблером «Сеть». Проверьте нулевое положение тумблером «Уст. 0» и при необходимости подстройте его ручкой коррекции нуля и ручкой усиления.",
						"Показания дублируются стрелочным индикатором и цифровым табло.",
						"Receiver",
						"Приёмный усилитель"),
					new TourStepInfo(
						"Фазосдвигающие пластинки",
						"Кликните по лотку металлической или диэлектрической пластинки на столе. В окне параметров задайте длину l (мм), толщину t (мм) и проницаемость ε слайдером или вводом числа.",
						"Кнопка «Применить» активируется после настройки всех требуемых параметров.",
						"Plates",
						"Лотки пластинок"),
					new TourStepInfo(
						"Установка и удаление пластинки",
						"После нажатия «Применить» зажмите ЛКМ на пластинке и задвиньте её внутрь квадратного волновода. Для снятия пластинки используйте кнопку «Убрать пластинку» над стендом.",
						"Положение передающего рупора также можно двигать вдоль направляющей.",
						"BroadcastAntenna",
						"Передающий рупор"),
					new TourStepInfo(
						"Приёмный поворотный рупор",
						"Зажмите ЛКМ на приёмном рупоре и вращайте его на полный оборот 0–360°. Цифровое табло DEG рядом с рупором показывает текущий угол поворота.",
						"Используйте Shift + ЛКМ для плавного поворота с шагом по одному градусу.",
						"ReceivingAntenna",
						"Приёмный рупор")
				}
			},
			{
				LabId.Lab4,
				new[]
				{
					new TourStepInfo(
						"Управление камерой и точная настройка",
						"Вращайте обзор правой кнопкой мыши, двигайте камеру клавишами WASD и приближайте приборы колесом. Для ручек и рупора зажмите ЛКМ и тяните мышью.",
						"В этой установке Shift + ЛКМ особенно удобен для шага 0.1 дБ, тока 0.01 А и угла рупора.",
						string.Empty,
						string.Empty),
					new TourStepInfo(
						"Генератор Г4-83 (ослабление 0.1 дБ)",
						"Включите генератор тумблером «Сеть». Левая ручка задаёт частоту (7500–10500 МГц), а правая ручка ослабления настраивает затухание 20.0–80.0 дБ с шагом 0.1 дБ.",
						"Удерживайте Shift во время вращения ручки ослабления для точной подстройки до 0.1 дБ.",
						"Generator",
						"Генератор Г4-83"),
					new TourStepInfo(
						"Приёмник и множитель шкалы",
						"Включите приёмник и при необходимости выставьте ноль («Уст. 0»). Помимо плавного усиления, здесь активен ступенчатый переключатель множителя ×1 · ×10 · ×100 · ×1000 · ×10000.",
						"Если стрелка приёмника упирается в 100, переключите множитель на следующую ступень.",
						"Receiver",
						"Приёмный усилитель"),
					new TourStepInfo(
						"Источник тока катушки",
						"Включите питание источника тока в центре стола. Поворотная ручка задаёт ток катушки от 0.00 до 1.00 А; значение видно на стрелочном амперметре и цифровом дисплее.",
						"Зажмите Shift + ЛКМ для плавного изменения тока с точностью до 0.01 А.",
						"ElectricGenerator",
						"Источник тока"),
					new TourStepInfo(
						"Поворотный и ферритовый рупоры",
						"Слева находится поворотный пирамидальный рупор (0–360°) с цифровым индикатором угла DEG. Справа закреплён статичный конический рупор с ферритовым стержнем внутри катушки.",
						"Вращайте левый рупор зажатием ЛКМ; Shift замедляет поворот для точного отсчёта угла.",
						"ReceivingAntenna",
						"Поворотный рупор"),
					new TourStepInfo(
						"Перестановка волноводных секций",
						"Нажмите ЛКМ на любую волноводную секцию за рупорами (или на разъём генератора), чтобы переключить прямое и обратное включение: секции автоматически поменяются местами.",
						"Подробный перечень всех приборов и органов управления доступен во вкладке «Справочник».",
						"WaveguideSections",
						"Волноводные секции")
				}
			}
		};

		public static IReadOnlyList<LabMetadata> GetAllLabs()
		{
			return Labs;
		}

		public static LabMetadata GetLabMetadata(LabId lab)
		{
			for (int i = 0; i < Labs.Length; i++)
			{
				if (Labs[i].Id == lab)
				{
					return Labs[i];
				}
			}

			return Labs[0];
		}

		public static LabId FromSceneName(string sceneName)
		{
			if (string.IsNullOrEmpty(sceneName))
			{
				return LabId.MainMenu;
			}

			if (sceneName.Equals("Lab1", StringComparison.OrdinalIgnoreCase)) return LabId.Lab1;
			if (sceneName.Equals("Lab2", StringComparison.OrdinalIgnoreCase)) return LabId.Lab2;
			if (sceneName.Equals("Lab3", StringComparison.OrdinalIgnoreCase)) return LabId.Lab3;
			if (sceneName.Equals("Lab4", StringComparison.OrdinalIgnoreCase)) return LabId.Lab4;
			return LabId.MainMenu;
		}

		public static IReadOnlyList<TourStepInfo> GetTourSteps(LabId lab)
		{
			if (TourSteps.TryGetValue(lab, out TourStepInfo[] steps))
			{
				return steps;
			}

			return Array.Empty<TourStepInfo>();
		}

		public static string GetCategoryTitle(GuideCategory category)
		{
			switch (category)
			{
				case GuideCategory.Controls: return "Управление";
				case GuideCategory.Generator: return "Генератор Г4-83";
				case GuideCategory.Receiver: return "Приёмник";
				case GuideCategory.Stand: return "Стенд ЛР";
				default: return "Справочник";
			}
		}

		public static IReadOnlyList<EquipmentItemInfo> GetGuideItems(GuideCategory category, LabId standLab)
		{
			switch (category)
			{
				case GuideCategory.Controls:
					return ControlsGuideItems;
				case GuideCategory.Generator:
					return GeneratorGuideItems;
				case GuideCategory.Receiver:
					return ReceiverGuideItems;
				case GuideCategory.Stand:
					LabId resolvedLab = standLab == LabId.MainMenu ? LabId.Lab1 : standLab;
					return StandGuideItems.TryGetValue(resolvedLab, out EquipmentItemInfo[] items)
						? items
						: Array.Empty<EquipmentItemInfo>();
				default:
					return Array.Empty<EquipmentItemInfo>();
			}
		}

		/// <summary>
		/// Resolves a concise Russian label and action hint for any interactive 3D control in Labs 1-4.
		/// </summary>
		public static ControlTooltipInfo ResolveControlTooltip(string objectName, string hierarchyPath, LabId lab)
		{
			string name = objectName ?? string.Empty;
			string path = hierarchyPath ?? string.Empty;

			// Generator controls
			if (name.Equals("PowerToggle", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Генератор Г4-83 · Сеть",
					"ЛКМ — включить / выключить");
			}

			if (name.Equals("FreqHandler", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Частота генератора (7500–10500 МГц)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("DBWeakeningHandle", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Ослабление генератора (20–80 дБ, шаг 0.1 дБ)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("PowerHandler", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Уровень сигнала генератора",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			// PowerUnit (Lab 4) controls — check before generic Receiver PowerSwitcher
			if (path.IndexOf("ElectricGenerator", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (name.Equals("PowerSwitcher", StringComparison.OrdinalIgnoreCase))
				{
					return new ControlTooltipInfo(
						"Источник тока · Сеть",
						"ЛКМ — включить / выключить");
				}

				if (name.Equals("PowerHandle", StringComparison.OrdinalIgnoreCase))
				{
					return new ControlTooltipInfo(
						"Ток катушки (0.00–1.00 А)",
						"Зажмите ЛКМ и тяните · Shift — точно",
						supportsFineAdjustment: true);
				}
			}

			if (name.Equals("PowerHandle", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Ток катушки (0.00–1.00 А)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			// Receiver controls
			if (name.Equals("PowerSwitcher", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Приёмный усилитель · Сеть",
					"ЛКМ — включить / выключить");
			}

			if (name.Equals("ZeroSwitcher", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Приёмник · Режим «Уст. 0»",
					"ЛКМ — проверить и выставить ноль");
			}

			if (name.Equals("ZeroOffsetHandler", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Коррекция нуля приёмника",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("ScaleFactorHandle", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Усиление приёмника",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("MultiplierHandle", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Множитель шкалы (×1 · ×10 · ×100 · ×1000 · ×10000)",
					"Зажмите ЛКМ и тяните");
			}

			// Lab 1 controls
			if (name.Equals("MovablePiston", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Короткозамыкающий поршень (0–70 мм)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("MovingCartL", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Продольная каретка (0–172 мм)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("MovingCartC", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Поперечная каретка (0–23 мм)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("InsertableWithPin", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Измерительная секция (штырь / петля)",
					"ЛКМ — выбрать зонд и щель установки");
			}

			// Lab 2 controls
			if (name.Equals("TubeModel", StringComparison.OrdinalIgnoreCase) ||
				name.Equals("TubeModel_1", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Плавный волноводный переход",
					"ЛКМ — снять или заменить переход");
			}

			if (name.Equals("DiskModel", StringComparison.OrdinalIgnoreCase) ||
				name.Equals("DiskModel_1", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Ступенчатый волноводный переход",
					"ЛКМ — снять или заменить переход");
			}

			// RotatablePart shared across Lab 2, Lab 3, Lab 4
			if (name.Equals("RotatablePart", StringComparison.OrdinalIgnoreCase))
			{
				if (lab == LabId.Lab2 || path.IndexOf("RotatingStation", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return new ControlTooltipInfo(
						"Поворотная секция (0–360°)",
						"Зажмите ЛКМ и тяните · Shift — точно",
						supportsFineAdjustment: true);
				}

				if (lab == LabId.Lab4)
				{
					return new ControlTooltipInfo(
						"Поворотный пирамидальный рупор (0–360°)",
						"Зажмите ЛКМ и тяните · Shift — точно",
						supportsFineAdjustment: true);
				}

				return new ControlTooltipInfo(
					"Приёмный рупор (0–360°)",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			// Lab 3 controls
			if (name.Equals("MovePart", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Передающий рупор",
					"Зажмите ЛКМ и тяните · Shift — точно",
					supportsFineAdjustment: true);
			}

			if (name.Equals("BoxModel", StringComparison.OrdinalIgnoreCase))
			{
				if (path.IndexOf("Dielectric", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return new ControlTooltipInfo(
						"Диэлектрическая пластинка",
						"ЛКМ — задать l, t и ε");
				}

				return new ControlTooltipInfo(
					"Металлическая пластинка",
					"ЛКМ — задать длину l и толщину t");
			}

			if (name.Equals("PlateModel", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Установка фазосдвигающей пластинки",
					"Зажмите ЛКМ и задвиньте в волновод");
			}

			// Lab 4 waveguide section swap controls
			if (name.Equals("GeneratorWaveguideSection", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Волноводная секция генератора",
					"ЛКМ — поменять секции местами");
			}

			if (name.Equals("ReceiverWaveguideSection", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Волноводная секция приёмника",
					"ЛКМ — поменять секции местами");
			}

			if (name.Equals("WireConnector", StringComparison.OrdinalIgnoreCase))
			{
				return new ControlTooltipInfo(
					"Перестановка волноводных секций",
					"ЛКМ — переключить прямое / обратное включение");
			}

			return new ControlTooltipInfo(
				"Интерактивный элемент стенда",
				"ЛКМ — взаимодействовать");
		}

		/// <summary>
		/// Enumerates every user-facing string in the catalog for automated P2 hygiene verification.
		/// </summary>
		public static IEnumerable<string> EnumerateAllTexts()
		{
			foreach (LabMetadata lab in Labs)
			{
				yield return lab.Badge;
				yield return lab.HudTitle;
				yield return lab.CardTitle;
				yield return lab.CardTag;
				yield return lab.StandSummary;
			}

			foreach (GuideCategory category in (GuideCategory[])Enum.GetValues(typeof(GuideCategory)))
			{
				yield return GetCategoryTitle(category);
				if (category == GuideCategory.Stand)
				{
					foreach (LabMetadata lab in Labs)
					{
						foreach (EquipmentItemInfo item in GetGuideItems(category, lab.Id))
						{
							yield return item.Name;
							yield return item.Badge;
							yield return item.Description;
						}
					}
				}
				else
				{
					foreach (EquipmentItemInfo item in GetGuideItems(category, LabId.Lab1))
					{
						yield return item.Name;
						yield return item.Badge;
						yield return item.Description;
					}
				}
			}

			foreach (var kvp in TourSteps)
			{
				foreach (TourStepInfo step in kvp.Value)
				{
					yield return step.Title;
					yield return step.Body;
					yield return step.Tip;
					yield return step.TargetLabel;
				}
			}
		}
	}
}
