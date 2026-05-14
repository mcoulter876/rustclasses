using System;
using UnityEngine;

// Token: 0x02001326 RID: 4902
[Serializable]
public struct ViewModelDrawEvent : IEquatable<global::ViewModelDrawEvent>
{
	// Token: 0x06007163 RID: 29027 RVA: 0x00280D18 File Offset: 0x0027EF18
	public bool Equals(global::ViewModelDrawEvent other)
	{
		return object.Equals(this.viewModelRenderer, other.viewModelRenderer) && object.Equals(this.renderer, other.renderer) && this.skipDepthPrePass == other.skipDepthPrePass && object.Equals(this.material, other.material) && this.subMesh == other.subMesh && this.pass == other.pass;
	}

	// Token: 0x06007164 RID: 29028 RVA: 0x00280D8C File Offset: 0x0027EF8C
	public override bool Equals(object obj)
	{
		if (obj is global::ViewModelDrawEvent)
		{
			global::ViewModelDrawEvent other = (global::ViewModelDrawEvent)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06007165 RID: 29029 RVA: 0x00280DB4 File Offset: 0x0027EFB4
	public override int GetHashCode()
	{
		return ((((((this.viewModelRenderer != null) ? this.viewModelRenderer.GetHashCode() : 0) * 397 ^ ((this.renderer != null) ? this.renderer.GetHashCode() : 0)) * 397 ^ this.skipDepthPrePass.GetHashCode()) * 397 ^ ((this.material != null) ? this.material.GetHashCode() : 0)) * 397 ^ this.subMesh) * 397 ^ this.pass;
	}

	// Token: 0x04006A30 RID: 27184
	public global::ViewModelRenderer viewModelRenderer;

	// Token: 0x04006A31 RID: 27185
	public Renderer renderer;

	// Token: 0x04006A32 RID: 27186
	public bool skipDepthPrePass;

	// Token: 0x04006A33 RID: 27187
	public Material material;

	// Token: 0x04006A34 RID: 27188
	public int subMesh;

	// Token: 0x04006A35 RID: 27189
	public int pass;
}
