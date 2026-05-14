using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200068D RID: 1677
public class SkinnedMultiMesh : MonoBehaviour
{
	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x0600414B RID: 16715 RVA: 0x00189624 File Offset: 0x00187824
	public List<Renderer> Renderers { get; } = new List<Renderer>(32);

	// Token: 0x04002EAD RID: 11949
	public bool shadowOnly;

	// Token: 0x04002EAE RID: 11950
	internal bool IsVisible = true;

	// Token: 0x04002EAF RID: 11951
	public bool eyesView;

	// Token: 0x04002EB0 RID: 11952
	public Skeleton skeleton;

	// Token: 0x04002EB1 RID: 11953
	public SkeletonSkinLod skeletonSkinLod;

	// Token: 0x04002EB2 RID: 11954
	public List<global::SkinnedMultiMesh.Part> parts = new List<global::SkinnedMultiMesh.Part>();

	// Token: 0x04002EB3 RID: 11955
	[NonSerialized]
	public List<global::SkinnedMultiMesh.Part> createdParts = new List<global::SkinnedMultiMesh.Part>();

	// Token: 0x04002EB4 RID: 11956
	[NonSerialized]
	public long lastBuildHash;

	// Token: 0x04002EB5 RID: 11957
	[NonSerialized]
	public MaterialPropertyBlock sharedPropertyBlock;

	// Token: 0x04002EB6 RID: 11958
	[NonSerialized]
	public MaterialPropertyBlock hairPropertyBlock;

	// Token: 0x04002EB7 RID: 11959
	public float skinNumber;

	// Token: 0x04002EB8 RID: 11960
	public float meshNumber;

	// Token: 0x04002EB9 RID: 11961
	public float hairNumber;

	// Token: 0x04002EBA RID: 11962
	public int skinType;

	// Token: 0x04002EBB RID: 11963
	public global::SkinSetCollection SkinCollection;

	// Token: 0x0200068E RID: 1678
	public struct Part
	{
		// Token: 0x04002EBD RID: 11965
		public global::Wearable wearable;

		// Token: 0x04002EBE RID: 11966
		public GameObject gameObject;

		// Token: 0x04002EBF RID: 11967
		public string name;

		// Token: 0x04002EC0 RID: 11968
		public global::Item item;

		// Token: 0x04002EC1 RID: 11969
		public Action<global::IItemSetup> partSetupCallback;
	}
}
