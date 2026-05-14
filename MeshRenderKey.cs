using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001442 RID: 5186
	public struct MeshRenderKey : IEquatable<MeshRenderKey>
	{
		// Token: 0x06007605 RID: 30213 RVA: 0x002993E8 File Offset: 0x002975E8
		public MeshRenderKey(Mesh mesh, Material[] materials, ShadowCastingMode castShadows, bool recieveShadows, LightProbeUsage lightProbes)
		{
			this.Mesh = mesh;
			this.Materials = materials;
			this.CastShadows = castShadows;
			this.RecieveShadows = recieveShadows;
			this.LightProbeUsages = lightProbes;
		}

		// Token: 0x06007606 RID: 30214 RVA: 0x00299410 File Offset: 0x00297610
		public bool Equals(MeshRenderKey other)
		{
			if (this.Mesh != other.Mesh || this.CastShadows != other.CastShadows || this.RecieveShadows != other.RecieveShadows || this.LightProbeUsages != other.LightProbeUsages)
			{
				return false;
			}
			if (this.Materials == null || other.Materials == null)
			{
				return this.Materials == other.Materials;
			}
			for (int i = 0; i < this.Materials.Length; i++)
			{
				if (this.Materials[i] != other.Materials[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06007607 RID: 30215 RVA: 0x002994A8 File Offset: 0x002976A8
		public override bool Equals(object obj)
		{
			if (obj is MeshRenderKey)
			{
				MeshRenderKey other = (MeshRenderKey)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06007608 RID: 30216 RVA: 0x002994D0 File Offset: 0x002976D0
		public override int GetHashCode()
		{
			int num = 17 * 31;
			Mesh mesh = this.Mesh;
			return (num + ((mesh != null) ? new int?(mesh.GetHashCode()) : null)).GetValueOrDefault();
		}

		// Token: 0x04006F85 RID: 28549
		public Mesh Mesh;

		// Token: 0x04006F86 RID: 28550
		public Material[] Materials;

		// Token: 0x04006F87 RID: 28551
		public ShadowCastingMode CastShadows;

		// Token: 0x04006F88 RID: 28552
		public bool RecieveShadows;

		// Token: 0x04006F89 RID: 28553
		public LightProbeUsage LightProbeUsages;
	}
}
