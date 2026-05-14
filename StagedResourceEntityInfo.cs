using System;
using UnityEngine;

// Token: 0x0200090C RID: 2316
public class StagedResourceEntityInfo : global::PrefabAttribute
{
	// Token: 0x06004D1A RID: 19738 RVA: 0x001BF9DC File Offset: 0x001BDBDC
	public Mesh GetCollisionMesh(int index)
	{
		index = Mathf.Clamp(index, 0, this.Stages.Length);
		return this.Stages[index].CollisionMesh;
	}

	// Token: 0x06004D1B RID: 19739 RVA: 0x001BF9FC File Offset: 0x001BDBFC
	public Mesh[] GetVisualMeshLods(int index)
	{
		index = Mathf.Clamp(index, 0, this.Stages.Length);
		return this.Stages[index].VisualMeshLods;
	}

	// Token: 0x06004D1C RID: 19740 RVA: 0x001BFA1C File Offset: 0x001BDC1C
	public float GetHealth(int index)
	{
		index = Mathf.Clamp(index, 0, this.Stages.Length);
		return this.Stages[index].Health;
	}

	// Token: 0x06004D1D RID: 19741 RVA: 0x001BFA3C File Offset: 0x001BDC3C
	protected override Type GetIndexedType()
	{
		return typeof(global::StagedResourceEntityInfo);
	}

	// Token: 0x04003A52 RID: 14930
	public global::StagedResourceEntityInfo.ResourceStage[] Stages;

	// Token: 0x0200090D RID: 2317
	[Serializable]
	public class ResourceStage
	{
		// Token: 0x04003A53 RID: 14931
		public float Health;

		// Token: 0x04003A54 RID: 14932
		public Mesh CollisionMesh;

		// Token: 0x04003A55 RID: 14933
		public Mesh[] VisualMeshLods;
	}
}
