using System;
using UnityEngine;

// Token: 0x02000FDE RID: 4062
[CreateAssetMenu(menuName = "Rust/Skin Set")]
public class SkinSet : ScriptableObject
{
	// Token: 0x060069D2 RID: 27090 RVA: 0x0026879C File Offset: 0x0026699C
	internal Color GetSkinColor(float skinNumber)
	{
		return this.SkinColour.Evaluate(skinNumber);
	}

	// Token: 0x04005A15 RID: 23061
	public string Label;

	// Token: 0x04005A16 RID: 23062
	public Gradient SkinColour;

	// Token: 0x04005A17 RID: 23063
	public global::HairSetCollection HairCollection;

	// Token: 0x04005A18 RID: 23064
	[Header("Models")]
	public global::GameObjectRef Head;

	// Token: 0x04005A19 RID: 23065
	public global::GameObjectRef Torso;

	// Token: 0x04005A1A RID: 23066
	public global::GameObjectRef Legs;

	// Token: 0x04005A1B RID: 23067
	public global::GameObjectRef Feet;

	// Token: 0x04005A1C RID: 23068
	public global::GameObjectRef Hands;

	// Token: 0x04005A1D RID: 23069
	[Header("Censored Variants")]
	public global::GameObjectRef CensoredTorso;

	// Token: 0x04005A1E RID: 23070
	public global::GameObjectRef CensoredLegs;

	// Token: 0x04005A1F RID: 23071
	[Header("Materials")]
	public Material HeadMaterial;

	// Token: 0x04005A20 RID: 23072
	public Material BodyMaterial;

	// Token: 0x04005A21 RID: 23073
	public Material EyeMaterial;
}
