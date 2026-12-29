using UnityEngine;

namespace WaveProject.UI
{
	/// <summary>
	/// Single source of truth for the "Dark Precision Lab" visual design tokens.
	/// Harmonizes deep dark-slate chalkboard surfaces with warm G4-83 LED amber
	/// and calm laboratory cyan accents.
	/// </summary>
	public static class LabUITheme
	{
		// Surfaces
		public static readonly Color PanelBg = new Color(15f / 255f, 24f / 255f, 24f / 255f, 0.96f);
		public static readonly Color PanelBgDeep = new Color(10f / 255f, 17f / 255f, 18f / 255f, 0.98f);
		public static readonly Color CardBg = new Color(22f / 255f, 36f / 255f, 37f / 255f, 0.92f);
		public static readonly Color CardBgHover = new Color(32f / 255f, 52f / 255f, 54f / 255f, 0.96f);
		public static readonly Color CardBgPressed = new Color(18f / 255f, 30f / 255f, 31f / 255f, 0.98f);
		public static readonly Color HudPillBg = new Color(15f / 255f, 24f / 255f, 24f / 255f, 0.88f);
		public static readonly Color HudPillHover = new Color(25f / 255f, 42f / 255f, 44f / 255f, 0.95f);
		public static readonly Color BackdropDim = new Color(6f / 255f, 11f / 255f, 12f / 255f, 0.62f);
		public static readonly Color DrawerBackdropDim = new Color(6f / 255f, 11f / 255f, 12f / 255f, 0.36f);
		public static readonly Color KeycapBg = new Color(29f / 255f, 46f / 255f, 48f / 255f, 0.98f);
		public static readonly Color InputFieldBg = new Color(11f / 255f, 19f / 255f, 20f / 255f, 0.96f);

		// Borders
		public static readonly Color BorderSubtle = new Color(50f / 255f, 77f / 255f, 80f / 255f, 0.82f);
		public static readonly Color BorderMuted = new Color(40f / 255f, 62f / 255f, 65f / 255f, 0.55f);
		public static readonly Color BorderAmber = new Color(245f / 255f, 158f / 255f, 11f / 255f, 0.92f);
		public static readonly Color BorderCyan = new Color(56f / 255f, 189f / 255f, 248f / 255f, 0.85f);

		// Primary & Secondary Accents
		public static readonly Color Amber = new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);          // #F59E0B
		public static readonly Color AmberHover = new Color(251f / 255f, 191f / 255f, 36f / 255f, 1f);     // #FBBF24
		public static readonly Color AmberPressed = new Color(217f / 255f, 119f / 255f, 6f / 255f, 1f);    // #D97706
		public static readonly Color AmberDisabled = new Color(120f / 255f, 86f / 255f, 34f / 255f, 0.55f);
		public static readonly Color AmberSoftBg = new Color(245f / 255f, 158f / 255f, 11f / 255f, 0.16f);

		public static readonly Color Cyan = new Color(56f / 255f, 189f / 255f, 248f / 255f, 1f);           // #38BDF8
		public static readonly Color CyanHover = new Color(125f / 255f, 211f / 255f, 252f / 255f, 1f);     // #7DD3FC
		public static readonly Color CyanSoftBg = new Color(56f / 255f, 189f / 255f, 248f / 255f, 0.15f);

		// Semantic Colors
		public static readonly Color SuccessGreen = new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f);   // #10B981
		public static readonly Color SuccessSoftBg = new Color(16f / 255f, 185f / 255f, 129f / 255f, 0.18f);
		public static readonly Color DangerBg = new Color(68f / 255f, 24f / 255f, 28f / 255f, 0.88f);
		public static readonly Color DangerHover = new Color(96f / 255f, 32f / 255f, 36f / 255f, 0.96f);
		public static readonly Color DangerBorder = new Color(248f / 255f, 113f / 255f, 113f / 255f, 0.72f);
		public static readonly Color DangerText = new Color(254f / 255f, 202f / 255f, 202f / 255f, 1f);

		// Typography Colors
		public static readonly Color TextPrimary = new Color(241f / 255f, 245f / 255f, 244f / 255f, 1f);   // #F1F5F4
		public static readonly Color TextSecondary = new Color(172f / 255f, 194f / 255f, 194f / 255f, 1f); // #ACC2C2
		public static readonly Color TextMuted = new Color(124f / 255f, 148f / 255f, 149f / 255f, 1f);     // #7C9495
		public static readonly Color TextOnAmber = new Color(11f / 255f, 18f / 255f, 18f / 255f, 1f);      // #0B1212
		public static readonly Color TextDisabled = new Color(124f / 255f, 148f / 255f, 149f / 255f, 0.65f);

		// Hex shortcuts for TMP rich text
		public const string HexAmber = "#F59E0B";
		public const string HexCyan = "#38BDF8";
		public const string HexPrimary = "#F1F5F4";
		public const string HexSecondary = "#ACC2C2";
	}
}
