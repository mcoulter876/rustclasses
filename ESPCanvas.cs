using System;
using UnityEngine;

namespace Facepunch.UI
{
	// Token: 0x020015DD RID: 5597
	public class ESPCanvas : SingletonComponent<ESPCanvas>
	{
		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06007C6E RID: 31854 RVA: 0x002BED98 File Offset: 0x002BCF98
		// (set) Token: 0x06007C6F RID: 31855 RVA: 0x002BEDA0 File Offset: 0x002BCFA0
		[ClientVar(ClientAdmin = true, Help = "Max amount of nameplates to show at once")]
		public static int MaxNameplates
		{
			get
			{
				return ESPCanvas.NameplateCount;
			}
			set
			{
				ESPCanvas.NameplateCount = Mathf.Clamp(value, 16, 150);
			}
		}

		// Token: 0x04007756 RID: 30550
		public Canvas canvas;

		// Token: 0x04007757 RID: 30551
		[Tooltip("Amount of times per second we should update the visible panels")]
		public float RefreshRate = 5f;

		// Token: 0x04007758 RID: 30552
		[Tooltip("This object will be duplicated in place")]
		public ESPPlayerInfo Source;

		// Token: 0x04007759 RID: 30553
		[Header("Nameplate Properties")]
		public Gradient gradientNormal;

		// Token: 0x0400775A RID: 30554
		public Gradient gradientTeam;

		// Token: 0x0400775B RID: 30555
		public global::AccessibilityColourCollection TeamLookup;

		// Token: 0x0400775C RID: 30556
		public global::AccessibilityColourCollection ClanLookup;

		// Token: 0x0400775D RID: 30557
		public global::AccessibilityColourCollection AllyLookup;

		// Token: 0x0400775E RID: 30558
		public global::AccessibilityColourCollection EnemyLookup;

		// Token: 0x0400775F RID: 30559
		private static int NameplateCount = 32;

		// Token: 0x04007760 RID: 30560
		[ClientVar(ClientAdmin = true)]
		public static float OverrideMaxDisplayDistance = 0f;

		// Token: 0x04007761 RID: 30561
		[ClientVar(ClientAdmin = true)]
		public static bool DisableOcclusionChecks = false;

		// Token: 0x04007762 RID: 30562
		[ClientVar(ClientAdmin = true)]
		public static bool ShowHealth = false;

		// Token: 0x04007763 RID: 30563
		[ClientVar(ClientAdmin = true)]
		public static bool ColourCodeTeams = false;

		// Token: 0x04007764 RID: 30564
		[ClientVar(ClientAdmin = true)]
		public static bool UseRandomTeamColours = false;
	}
}
