using System;
using System.ComponentModel;
using UnityEngine;

// Token: 0x02000F2E RID: 3886
public class RgbEffects : SingletonComponent<global::RgbEffects>
{
	// Token: 0x0600665F RID: 26207 RVA: 0x0024DA38 File Offset: 0x0024BC38
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ClientVar(Name = "static")]
	public static void ConVar_Static(ConsoleSystem.Arg args)
	{
	}

	// Token: 0x06006660 RID: 26208 RVA: 0x0024DA3C File Offset: 0x0024BC3C
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ClientVar(Name = "pulse")]
	public static void ConVar_Pulse(ConsoleSystem.Arg args)
	{
	}

	// Token: 0x0400569D RID: 22173
	[ClientVar(Help = "Enables RGB lighting effects (supports SteelSeries and Razer)", Saved = true)]
	public static bool Enabled = true;

	// Token: 0x0400569E RID: 22174
	[ClientVar(Help = "Controls how RGB values are mapped to LED lights on SteelSeries devices", Saved = true)]
	public static Vector3 ColorCorrection_SteelSeries = new Vector3(1.5f, 1.5f, 1.5f);

	// Token: 0x0400569F RID: 22175
	[ClientVar(Help = "Controls how RGB values are mapped to LED lights on Razer devices", Saved = true)]
	public static Vector3 ColorCorrection_Razer = new Vector3(3f, 3f, 3f);

	// Token: 0x040056A0 RID: 22176
	[ClientVar(Help = "Brightness of colors, from 0 to 1 (note: may affect color accuracy)", Saved = true)]
	public static float Brightness = 1f;

	// Token: 0x040056A1 RID: 22177
	public Color defaultColor;

	// Token: 0x040056A2 RID: 22178
	public Color buildingPrivilegeColor;

	// Token: 0x040056A3 RID: 22179
	public Color coldColor;

	// Token: 0x040056A4 RID: 22180
	public Color hotColor;

	// Token: 0x040056A5 RID: 22181
	public Color hurtColor;

	// Token: 0x040056A6 RID: 22182
	public Color healedColor;

	// Token: 0x040056A7 RID: 22183
	public Color irradiatedColor;

	// Token: 0x040056A8 RID: 22184
	public Color comfortedColor;
}
