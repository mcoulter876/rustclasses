using System;

// Token: 0x02000D37 RID: 3383
public class BoundsCheck : global::PrefabAttribute
{
	// Token: 0x06005F16 RID: 24342 RVA: 0x0021AA40 File Offset: 0x00218C40
	protected override Type GetIndexedType()
	{
		return typeof(global::BoundsCheck);
	}

	// Token: 0x04004E0E RID: 19982
	public global::BoundsCheck.BlockType IsType;

	// Token: 0x02000D38 RID: 3384
	public enum BlockType
	{
		// Token: 0x04004E10 RID: 19984
		Tree
	}
}
