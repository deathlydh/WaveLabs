using System;
using System.Collections.Generic;
using NUnit.Framework;
using WaveProject.UI;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class UiAndEquipmentGuideTests
	{
		private static readonly string[] ForbiddenP2Substrings =
		{
			"disk.yandex",
			"manual.pdf",
			"методич",
			"http://",
			"https://"
		};

		private static readonly char[] UnsupportedTmpGlyphs = { '⚙', '✓', '✕' };

		[Test]
		public void Catalog_AllFourLabs_HaveCompleteMetadataAndTourSteps()
		{
			IReadOnlyList<LabMetadata> labs = EquipmentGuideCatalog.GetAllLabs();
			Assert.AreEqual(4, labs.Count);

			for (int i = 0; i < labs.Count; i++)
			{
				LabMetadata meta = labs[i];
				Assert.AreEqual((LabId)(i + 1), meta.Id);
				Assert.AreEqual(i + 1, meta.BuildIndex);
				Assert.IsFalse(string.IsNullOrWhiteSpace(meta.Badge));
				Assert.IsFalse(string.IsNullOrWhiteSpace(meta.HudTitle));
				Assert.IsFalse(string.IsNullOrWhiteSpace(meta.CardTitle));
				Assert.IsFalse(string.IsNullOrWhiteSpace(meta.CardTag));
				Assert.IsFalse(string.IsNullOrWhiteSpace(meta.StandSummary));

				IReadOnlyList<TourStepInfo> steps = EquipmentGuideCatalog.GetTourSteps(meta.Id);
				Assert.GreaterOrEqual(steps.Count, 5, $"{meta.Id} must have at least 5 tour steps.");
				Assert.LessOrEqual(steps.Count, 6, $"{meta.Id} should stay concise (<= 6 tour steps).");

				for (int s = 0; s < steps.Count; s++)
				{
					Assert.IsFalse(string.IsNullOrWhiteSpace(steps[s].Title), $"{meta.Id} step {s} Title empty.");
					Assert.IsFalse(string.IsNullOrWhiteSpace(steps[s].Body), $"{meta.Id} step {s} Body empty.");
					Assert.IsFalse(string.IsNullOrWhiteSpace(steps[s].Tip), $"{meta.Id} step {s} Tip empty.");

					if (s > 0)
					{
						Assert.IsFalse(string.IsNullOrWhiteSpace(steps[s].TargetKey), $"{meta.Id} step {s} must name a 3D highlight TargetKey.");
						Assert.IsFalse(string.IsNullOrWhiteSpace(steps[s].TargetLabel), $"{meta.Id} step {s} must name a TargetLabel.");
					}
				}
			}

			Assert.AreEqual(0, EquipmentGuideCatalog.GetTourSteps(LabId.MainMenu).Count);
		}

		[Test]
		public void Catalog_AllGuideCategoriesAndStands_HaveStructuredEntries()
		{
			foreach (GuideCategory category in (GuideCategory[])Enum.GetValues(typeof(GuideCategory)))
			{
				Assert.IsFalse(string.IsNullOrWhiteSpace(EquipmentGuideCatalog.GetCategoryTitle(category)));

				if (category == GuideCategory.Stand)
				{
					foreach (LabId lab in new[] { LabId.Lab1, LabId.Lab2, LabId.Lab3, LabId.Lab4 })
					{
						IReadOnlyList<EquipmentItemInfo> items = EquipmentGuideCatalog.GetGuideItems(category, lab);
						Assert.GreaterOrEqual(items.Count, 3, $"Stand guide for {lab} must contain >= 3 entries.");
						AssertEntriesPopulated(items, $"Stand/{lab}");
					}
				}
				else
				{
					IReadOnlyList<EquipmentItemInfo> items = EquipmentGuideCatalog.GetGuideItems(category, LabId.Lab1);
					Assert.GreaterOrEqual(items.Count, 5, $"Guide category {category} must contain >= 5 entries.");
					AssertEntriesPopulated(items, category.ToString());
				}
			}
		}

		[Test]
		public void Catalog_RuleP2_ZeroManualLinksOrForbiddenTexts_AndZeroUnsupportedGlyphs()
		{
			int checkedCount = 0;
			foreach (string text in EquipmentGuideCatalog.EnumerateAllTexts())
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}

				checkedCount++;
				AssertCleanText(text, "EquipmentGuideCatalog");
			}

			Assert.Greater(checkedCount, 80, "Expected catalog to expose all user-facing strings.");
		}

		[Test]
		public void ControlTooltipResolver_CoversEveryInteractiveControlAcrossAllFourLabs()
		{
			var cases = new (string objName, string path, LabId lab, string expectedTitleFragment, bool expectedFine)[]
			{
				// Generator
				("PowerToggle", "[GAME]/Station/Generator/Model/Generator/PowerToggle", LabId.Lab1, "Г4-83", false),
				("FreqHandler", "[GAME]/Station/Generator/Model/Generator/FreqHandler", LabId.Lab1, "Частота", true),
				("PowerHandler", "[GAME]/Station/Generator/Model/Generator/PowerHandler", LabId.Lab2, "Уровень сигнала", true),
				("DBWeakeningHandle", "[GAME]/Station/Generator/Model/Generator/DBWeakeningHandle", LabId.Lab4, "0.1 дБ", true),

				// Receiver
				("PowerSwitcher", "[GAME]/Station/Receiver/Model/Receiver/PowerSwitcher", LabId.Lab1, "Приёмный усилитель", false),
				("ZeroSwitcher", "[GAME]/Station/Receiver/Model/Receiver/ZeroSwitcher", LabId.Lab1, "Уст. 0", false),
				("ZeroOffsetHandler", "[GAME]/Station/Receiver/Model/Receiver/ZeroOffsetHandler", LabId.Lab3, "нуля", true),
				("ScaleFactorHandle", "[GAME]/Station/Receiver/Model/Receiver/ScaleFactorHandle", LabId.Lab4, "Усиление", true),
				("MultiplierHandle", "[GAME]/Station/Receiver/Model/Receiver/MultiplierHandle", LabId.Lab4, "×10000", false),

				// Lab 1
				("MovablePiston", "[GAME]/Station_lab1/Stand/Piston/MovablePiston", LabId.Lab1, "поршень", true),
				("MovingCartL", "[GAME]/Station_lab1/Stand/LongCarriage/MovingCartL", LabId.Lab1, "Продольная каретка", true),
				("MovingCartC", "[GAME]/Station_lab1/Stand/CrossCarriage/MovingCartC", LabId.Lab1, "Поперечная каретка", true),
				("InsertableWithPin", "[GAME]/Station_lab1/InsertableWaveguides/InsertableWithPin", LabId.Lab1, "штырь / петля", false),

				// Lab 2
				("TubeModel", "[GAME]/Station/DielectricTube/TubeModel", LabId.Lab2, "Плавный", false),
				("DiskModel", "[GAME]/Station/Diskinsert/DiskModel", LabId.Lab2, "Ступенчатый", false),
				("RotatablePart", "[GAME]/Station/RotatingStation/Model/RotatablePart", LabId.Lab2, "Поворотная секция", true),

				// Lab 3
				("MovePart", "[GAME]/Station/BroadcastAntenna/MovePart", LabId.Lab3, "Передающий рупор", true),
				("RotatablePart", "[GAME]/Station/ReceivingAntenna/Model/RotatablePart", LabId.Lab3, "Приёмный рупор", true),
				("BoxModel", "[GAME]/Station/Plates/Metal/BoxModel", LabId.Lab3, "Металлическая", false),
				("BoxModel", "[GAME]/Station/Plates/Dielectric/BoxModel", LabId.Lab3, "Диэлектрическая", false),
				("PlateModel", "[GAME]/Station/Plates/MetalPlate/PlateModel", LabId.Lab3, "пластинки", false),

				// Lab 4
				("PowerSwitcher", "[GAME]/Station/ElectricGenerator/Model/PowerSwitcher", LabId.Lab4, "Источник тока", false),
				("PowerHandle", "[GAME]/Station/ElectricGenerator/PowerHandle", LabId.Lab4, "Ток катушки", true),
				("RotatablePart", "[GAME]/Station/ReceivingAntenna/Model/RotatablePart", LabId.Lab4, "Поворотный пирамидальный рупор", true),
				("GeneratorWaveguideSection", "[GAME]/Station/WaveguideSections/GeneratorWaveguideSection", LabId.Lab4, "секция генератора", false),
				("ReceiverWaveguideSection", "[GAME]/Station/WaveguideSections/ReceiverWaveguideSection", LabId.Lab4, "секция приёмника", false),
				("WireConnector", "[GAME]/Station/Generator/Model/Generator/WireConnector", LabId.Lab4, "Перестановка волноводных секций", false)
			};

			foreach (var tc in cases)
			{
				ControlTooltipInfo info = EquipmentGuideCatalog.ResolveControlTooltip(tc.objName, tc.path, tc.lab);
				Assert.IsTrue(info.IsValid, $"Missing tooltip for {tc.objName} ({tc.path})");
				Assert.AreNotEqual("Интерактивный элемент стенда", info.Title, $"Control {tc.objName} ({tc.lab}) fell back to generic title.");
				StringAssert.Contains(tc.expectedTitleFragment, info.Title, $"Unexpected tooltip title for {tc.objName} in {tc.lab}.");
				Assert.IsFalse(string.IsNullOrWhiteSpace(info.Hint), $"Missing hint for {tc.objName}.");
				Assert.AreEqual(tc.expectedFine, info.SupportsFineAdjustment, $"SupportsFineAdjustment mismatch for {tc.objName}.");
				if (tc.expectedFine)
				{
					StringAssert.Contains("Shift", info.Hint, $"Fine-adjustable control {tc.objName} hint must mention Shift.");
				}

				AssertCleanText(info.Title, $"TooltipTitle/{tc.objName}");
				AssertCleanText(info.Hint, $"TooltipHint/{tc.objName}");
			}
		}

		private static void AssertEntriesPopulated(IReadOnlyList<EquipmentItemInfo> items, string context)
		{
			for (int i = 0; i < items.Count; i++)
			{
				Assert.IsFalse(string.IsNullOrWhiteSpace(items[i].Name), $"{context}[{i}] Name empty.");
				Assert.IsFalse(string.IsNullOrWhiteSpace(items[i].Badge), $"{context}[{i}] Badge empty.");
				Assert.IsFalse(string.IsNullOrWhiteSpace(items[i].Description), $"{context}[{i}] Description empty.");
			}
		}

		private static void AssertCleanText(string text, string context)
		{
			foreach (string forbidden in ForbiddenP2Substrings)
			{
				Assert.IsFalse(
					text.IndexOf(forbidden, StringComparison.OrdinalIgnoreCase) >= 0,
					$"P2 violation in {context}: forbidden token '{forbidden}' found in '{text}'.");
			}

			foreach (char badGlyph in UnsupportedTmpGlyphs)
			{
				Assert.IsFalse(
					text.IndexOf(badGlyph) >= 0,
					$"Unsupported TMP glyph '{badGlyph}' found in {context}: '{text}'.");
			}
		}
	}
}
