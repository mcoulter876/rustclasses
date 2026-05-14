using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000FBF RID: 4031
[CreateAssetMenu(menuName = "Rust/Hair Set")]
public class HairSet : ScriptableObject
{
	// Token: 0x06006975 RID: 26997 RVA: 0x002666B8 File Offset: 0x002648B8
	public void Process(global::PlayerModelHair playerModelHair, global::HairDyeCollection dyeCollection, global::HairDye dye, MaterialPropertyBlock block)
	{
		List<SkinnedMeshRenderer> list = Pool.Get<List<SkinnedMeshRenderer>>();
		playerModelHair.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(true, list);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in list)
		{
			if (!(skinnedMeshRenderer.sharedMesh == null) && !(skinnedMeshRenderer.sharedMaterial == null))
			{
				string name = skinnedMeshRenderer.sharedMesh.name;
				string name2 = skinnedMeshRenderer.sharedMaterial.name;
				if (!skinnedMeshRenderer.gameObject.activeSelf)
				{
					skinnedMeshRenderer.gameObject.SetActive(true);
				}
				for (int i = 0; i < this.MeshReplacements.Length; i++)
				{
					this.MeshReplacements[i].Test(name);
				}
				if (dye != null && skinnedMeshRenderer.gameObject.activeSelf)
				{
					dye.Apply(dyeCollection, block);
				}
			}
		}
		Pool.FreeUnmanaged<SkinnedMeshRenderer>(ref list);
	}

	// Token: 0x06006976 RID: 26998 RVA: 0x002667AC File Offset: 0x002649AC
	public void ProcessMorphs(GameObject obj, int blendShapeIndex = -1)
	{
	}

	// Token: 0x04005972 RID: 22898
	public global::HairSet.MeshReplace[] MeshReplacements;

	// Token: 0x02000FC0 RID: 4032
	[Serializable]
	public class MeshReplace
	{
		// Token: 0x06006978 RID: 27000 RVA: 0x002667B8 File Offset: 0x002649B8
		public bool Test(string materialName)
		{
			return this.FindName == materialName;
		}

		// Token: 0x04005973 RID: 22899
		[HideInInspector]
		public string FindName;

		// Token: 0x04005974 RID: 22900
		public Mesh Find;

		// Token: 0x04005975 RID: 22901
		public Mesh[] ReplaceShapes;
	}
}
