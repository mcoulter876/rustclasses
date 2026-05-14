using System;
using UnityEngine;

// Token: 0x02000EA3 RID: 3747
public abstract class TerrainModifier : global::PrefabAttribute
{
	// Token: 0x060064BA RID: 25786 RVA: 0x00245578 File Offset: 0x00243778
	public void Apply(Vector3 pos, float scale)
	{
		float opacity = this.Opacity;
		float radius = scale * this.Radius;
		float fade = scale * this.Fade;
		this.Apply(pos, opacity, radius, fade);
	}

	// Token: 0x060064BB RID: 25787
	protected abstract void Apply(Vector3 position, float opacity, float radius, float fade);

	// Token: 0x060064BC RID: 25788 RVA: 0x002455A8 File Offset: 0x002437A8
	protected override Type GetIndexedType()
	{
		return typeof(global::TerrainModifier);
	}

	// Token: 0x040053E2 RID: 21474
	public float Opacity = 1f;

	// Token: 0x040053E3 RID: 21475
	public float Radius;

	// Token: 0x040053E4 RID: 21476
	public float Fade;
}
