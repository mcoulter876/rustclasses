using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A7C RID: 2684
public class DeployableShowVolume : global::PrefabAttribute, IClientComponent
{
	// Token: 0x06005443 RID: 21571 RVA: 0x001E2044 File Offset: 0x001E0244
	protected override Type GetIndexedType()
	{
		return typeof(global::DeployableShowVolume);
	}

	// Token: 0x06005444 RID: 21572 RVA: 0x001E2050 File Offset: 0x001E0250
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (this.volumes == null || this.volumes.Count == 0)
		{
			return;
		}
		foreach (global::DeployableShowVolume.Volume volume in this.volumes)
		{
			if (volume != null && !(volume.associatedCollider == null))
			{
				volume.size = volume.associatedCollider.radius * 2f;
				Transform transform = volume.associatedCollider.transform;
				volume.localPosition = transform.localPosition;
				volume.rotation = transform.localEulerAngles;
			}
		}
	}

	// Token: 0x0400421D RID: 16925
	public List<global::DeployableShowVolume.Volume> volumes = new List<global::DeployableShowVolume.Volume>();

	// Token: 0x02000A7D RID: 2685
	public enum VolumeType
	{
		// Token: 0x0400421F RID: 16927
		PrefabHemisphere,
		// Token: 0x04004220 RID: 16928
		PrefabSphere,
		// Token: 0x04004221 RID: 16929
		Sphere,
		// Token: 0x04004222 RID: 16930
		Hemisphere,
		// Token: 0x04004223 RID: 16931
		Cone
	}

	// Token: 0x02000A7E RID: 2686
	[Serializable]
	public class Volume
	{
		// Token: 0x04004224 RID: 16932
		public global::DeployableShowVolume.VolumeType type;

		// Token: 0x04004225 RID: 16933
		[Tooltip("Adding a sphere collider here will automatically fill out the fields below in the PreProcess step.")]
		public SphereCollider associatedCollider;

		// Token: 0x04004226 RID: 16934
		public Vector3 localPosition;

		// Token: 0x04004227 RID: 16935
		public Vector3 rotation;

		// Token: 0x04004228 RID: 16936
		public float size;
	}
}
