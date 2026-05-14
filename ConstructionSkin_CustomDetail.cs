using System;
using UnityEngine;

// Token: 0x020005BD RID: 1469
public class ConstructionSkin_CustomDetail : global::ConstructionSkin
{
	// Token: 0x06003F26 RID: 16166 RVA: 0x0017ECF8 File Offset: 0x0017CEF8
	public override uint GetStartingDetailColour(uint playerColourIndex)
	{
		if (playerColourIndex > 0U)
		{
			return (uint)Mathf.Clamp(playerColourIndex, 1f, (float)(this.ColourLookup.AllColours.Length + 1));
		}
		return (uint)UnityEngine.Random.Range(1, this.ColourLookup.AllColours.Length + 1);
	}

	// Token: 0x04002B74 RID: 11124
	public global::ConstructionSkin_ColourLookup ColourLookup;
}
