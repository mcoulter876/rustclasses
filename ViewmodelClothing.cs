using System;
using Facepunch;
using UnityEngine;

// Token: 0x0200132A RID: 4906
public class ViewmodelClothing : MonoBehaviour
{
	// Token: 0x04006A41 RID: 27201
	public SkeletonSkin[] SkeletonSkins;

	// Token: 0x04006A42 RID: 27202
	public bool DisableHandsEntirely;

	// Token: 0x04006A43 RID: 27203
	[Header("Conditional Logic")]
	public bool isConditional;

	// Token: 0x04006A44 RID: 27204
	[Tooltip("This is the slot the clothing will fit into. Over clothing will use MaxSkins when on top of under clothing.")]
	public global::ViewmodelClothing.Slot ClothingSlot;

	// Token: 0x04006A45 RID: 27205
	[Tooltip("A mask to allow multiple over clothing on the same model, but affecting different areas.")]
	public global::ViewmodelClothing.SkinArea AreasCovered = global::ViewmodelClothing.SkinArea.Arms | global::ViewmodelClothing.SkinArea.Hands;

	// Token: 0x04006A46 RID: 27206
	[Tooltip("Max Skins are the skins displayed if clothing is on top.")]
	public SkeletonSkin[] MaxSkin;

	// Token: 0x0200132B RID: 4907
	[Flags]
	public enum SkinArea
	{
		// Token: 0x04006A48 RID: 27208
		Arms = 1,
		// Token: 0x04006A49 RID: 27209
		Hands = 2
	}

	// Token: 0x0200132C RID: 4908
	public enum Slot
	{
		// Token: 0x04006A4B RID: 27211
		Under,
		// Token: 0x04006A4C RID: 27212
		Over
	}
}
