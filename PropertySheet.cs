using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001592 RID: 5522
	public sealed class PropertySheet
	{
		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06007B5E RID: 31582 RVA: 0x002B86AC File Offset: 0x002B68AC
		// (set) Token: 0x06007B5F RID: 31583 RVA: 0x002B86B4 File Offset: 0x002B68B4
		public MaterialPropertyBlock properties { get; private set; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06007B60 RID: 31584 RVA: 0x002B86C0 File Offset: 0x002B68C0
		// (set) Token: 0x06007B61 RID: 31585 RVA: 0x002B86C8 File Offset: 0x002B68C8
		internal Material material { get; private set; }

		// Token: 0x06007B62 RID: 31586 RVA: 0x002B86D4 File Offset: 0x002B68D4
		internal PropertySheet(Material material)
		{
			this.material = material;
			this.properties = new MaterialPropertyBlock();
		}

		// Token: 0x06007B63 RID: 31587 RVA: 0x002B86F0 File Offset: 0x002B68F0
		public void ClearKeywords()
		{
			this.material.shaderKeywords = null;
		}

		// Token: 0x06007B64 RID: 31588 RVA: 0x002B8700 File Offset: 0x002B6900
		public void EnableKeyword(string keyword)
		{
			this.material.EnableKeyword(keyword);
		}

		// Token: 0x06007B65 RID: 31589 RVA: 0x002B8710 File Offset: 0x002B6910
		public void DisableKeyword(string keyword)
		{
			this.material.DisableKeyword(keyword);
		}

		// Token: 0x06007B66 RID: 31590 RVA: 0x002B8720 File Offset: 0x002B6920
		internal void Release()
		{
			RuntimeUtilities.Destroy(this.material);
			this.material = null;
		}
	}
}
