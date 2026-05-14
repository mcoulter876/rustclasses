using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000672 RID: 1650
public class PlayerModelHair : MonoBehaviour
{
	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x06004104 RID: 16644 RVA: 0x00188434 File Offset: 0x00186634
	public Dictionary<Renderer, global::PlayerModelHair.RendererMaterials> Materials
	{
		get
		{
			return this.materials;
		}
	}

	// Token: 0x06004105 RID: 16645 RVA: 0x0018843C File Offset: 0x0018663C
	private void CacheOriginalMaterials()
	{
		if (this.materials != null)
		{
			return;
		}
		List<SkinnedMeshRenderer> list = Pool.Get<List<SkinnedMeshRenderer>>();
		base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(true, list);
		this.materials = new Dictionary<Renderer, global::PlayerModelHair.RendererMaterials>();
		this.materials.Clear();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in list)
		{
			this.materials.Add(skinnedMeshRenderer, new global::PlayerModelHair.RendererMaterials(skinnedMeshRenderer));
		}
		Pool.FreeUnmanaged<SkinnedMeshRenderer>(ref list);
	}

	// Token: 0x06004106 RID: 16646 RVA: 0x001884D0 File Offset: 0x001866D0
	private void Setup(global::HairType type, global::HairSetCollection hair, int meshIndex, float typeNum, float dyeNum, MaterialPropertyBlock block)
	{
		this.CacheOriginalMaterials();
		global::HairSetCollection.HairSetEntry hairSetEntry = hair.Get(type, typeNum);
		if (hairSetEntry.HairSet == null)
		{
			Debug.LogWarning("Hair.Get returned a NULL hair");
			return;
		}
		int blendShapeIndex = -1;
		if (type == global::HairType.Facial || type == global::HairType.Eyebrow)
		{
			blendShapeIndex = meshIndex;
		}
		global::HairDye dye = null;
		global::HairDyeCollection hairDyeCollection = hairSetEntry.HairDyeCollection;
		if (hairDyeCollection != null)
		{
			dye = hairDyeCollection.Get(dyeNum);
		}
		hairSetEntry.HairSet.Process(this, hairDyeCollection, dye, block);
		hairSetEntry.HairSet.ProcessMorphs(base.gameObject, blendShapeIndex);
	}

	// Token: 0x06004107 RID: 16647 RVA: 0x00188550 File Offset: 0x00186750
	public void Setup(global::SkinSetCollection skin, float hairNum, float meshNum, MaterialPropertyBlock block)
	{
		int index = skin.GetIndex(meshNum);
		global::SkinSet skinSet = skin.Skins[index];
		if (skinSet == null)
		{
			Debug.LogError("Skin.Get returned a NULL skin");
			return;
		}
		if (skinSet.HairCollection == null)
		{
			return;
		}
		int typeIndex = (int)this.type;
		float typeNum;
		float dyeNum;
		global::PlayerModelHair.GetRandomVariation(hairNum, typeIndex, index, out typeNum, out dyeNum);
		this.Setup(this.type, skinSet.HairCollection, index, typeNum, dyeNum, block);
	}

	// Token: 0x06004108 RID: 16648 RVA: 0x001885BC File Offset: 0x001867BC
	public static void GetRandomVariation(float hairNum, int typeIndex, int meshIndex, out float typeNum, out float dyeNum)
	{
		int num = Mathf.FloorToInt(hairNum * 100000f);
		typeNum = global::PlayerModelHair.GetRandomHairType(hairNum, typeIndex);
		UnityEngine.Random.InitState(num + meshIndex);
		dyeNum = UnityEngine.Random.Range(0f, 1f);
	}

	// Token: 0x06004109 RID: 16649 RVA: 0x001885EC File Offset: 0x001867EC
	public static float GetRandomHairType(float hairNum, int typeIndex)
	{
		UnityEngine.Random.InitState(Mathf.FloorToInt(hairNum * 100000f) + typeIndex);
		return UnityEngine.Random.Range(0f, 1f);
	}

	// Token: 0x04002E1D RID: 11805
	public global::HairType type;

	// Token: 0x04002E1E RID: 11806
	private Dictionary<Renderer, global::PlayerModelHair.RendererMaterials> materials;

	// Token: 0x02000673 RID: 1651
	public struct RendererMaterials
	{
		// Token: 0x0600410B RID: 16651 RVA: 0x00188618 File Offset: 0x00186818
		public RendererMaterials(Renderer r)
		{
			this.original = r.sharedMaterials;
			this.replacement = (this.original.Clone() as Material[]);
			this.names = new string[this.original.Length];
			for (int i = 0; i < this.original.Length; i++)
			{
				this.names[i] = this.original[i].name;
			}
		}

		// Token: 0x04002E1F RID: 11807
		public string[] names;

		// Token: 0x04002E20 RID: 11808
		public Material[] original;

		// Token: 0x04002E21 RID: 11809
		public Material[] replacement;
	}
}
