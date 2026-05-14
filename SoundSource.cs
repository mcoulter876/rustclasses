using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005A4 RID: 1444
public class SoundSource : MonoBehaviour, IClientComponentEx, global::ILOD
{
	// Token: 0x06003ED6 RID: 16086 RVA: 0x0017C784 File Offset: 0x0017A984
	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(this);
	}

	// Token: 0x06003ED7 RID: 16087 RVA: 0x0017C790 File Offset: 0x0017A990
	public bool IsSyncedToParent()
	{
		return false;
	}

	// Token: 0x04002AB4 RID: 10932
	[Header("Occlusion")]
	public bool handleOcclusionChecks;

	// Token: 0x04002AB5 RID: 10933
	public LayerMask occlusionLayerMask;

	// Token: 0x04002AB6 RID: 10934
	public List<global::SoundSource.OcclusionPoint> occlusionPoints = new List<global::SoundSource.OcclusionPoint>();

	// Token: 0x04002AB7 RID: 10935
	public bool isOccluded;

	// Token: 0x04002AB8 RID: 10936
	public float occlusionAmount;

	// Token: 0x04002AB9 RID: 10937
	public float lodDistance = 100f;

	// Token: 0x04002ABA RID: 10938
	public bool inRange;

	// Token: 0x020005A5 RID: 1445
	[Serializable]
	public class OcclusionPoint
	{
		// Token: 0x04002ABB RID: 10939
		public Vector3 offset = Vector3.zero;

		// Token: 0x04002ABC RID: 10940
		public bool isOccluded;
	}
}
