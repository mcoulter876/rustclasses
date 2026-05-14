using System;

// Token: 0x02000E68 RID: 3688
public class PlaceCliffParameters : global::PrefabAttribute
{
	// Token: 0x0600643B RID: 25659 RVA: 0x0023EA14 File Offset: 0x0023CC14
	protected override Type GetIndexedType()
	{
		return typeof(global::PlaceCliffParameters);
	}

	// Token: 0x040052BB RID: 21179
	public int CutoffSlopeInitial = 10;

	// Token: 0x040052BC RID: 21180
	public int CutoffSlopeRepeat = 10;

	// Token: 0x040052BD RID: 21181
	public int MinTerrainHeight;

	// Token: 0x040052BE RID: 21182
	public int MaxTerrainHeight = 500;

	// Token: 0x040052BF RID: 21183
	public int MinCliffHeight;

	// Token: 0x040052C0 RID: 21184
	public int MaxCliffHeight = 500;

	// Token: 0x040052C1 RID: 21185
	public float MinCliffScale = 1f;

	// Token: 0x040052C2 RID: 21186
	public float MaxCliffScale = 2f;
}
