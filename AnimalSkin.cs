using System;
using UnityEngine;

// Token: 0x02000606 RID: 1542
public class AnimalSkin : MonoBehaviour, IClientComponent
{
	// Token: 0x06004021 RID: 16417 RVA: 0x00184B74 File Offset: 0x00182D74
	private void Start()
	{
		this.model = base.gameObject.GetComponent<global::Model>();
		if (!this.dontRandomizeOnStart)
		{
			int iSkin = Mathf.FloorToInt((float)UnityEngine.Random.Range(0, this.animalSkins.Length));
			this.ChangeSkin(iSkin);
		}
	}

	// Token: 0x06004022 RID: 16418 RVA: 0x00184BB8 File Offset: 0x00182DB8
	public void ChangeSkin(int iSkin)
	{
		if (this.animalSkins.Length == 0)
		{
			return;
		}
		iSkin = Mathf.Clamp(iSkin, 0, this.animalSkins.Length - 1);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in this.animalMesh)
		{
			Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			if (sharedMaterials != null)
			{
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					sharedMaterials[j] = this.animalSkins[iSkin].multiSkin[j];
				}
				skinnedMeshRenderer.sharedMaterials = sharedMaterials;
			}
		}
		if (this.model != null)
		{
			this.model.skin = iSkin;
		}
	}

	// Token: 0x04002C87 RID: 11399
	public SkinnedMeshRenderer[] animalMesh;

	// Token: 0x04002C88 RID: 11400
	public global::AnimalMultiSkin[] animalSkins;

	// Token: 0x04002C89 RID: 11401
	private global::Model model;

	// Token: 0x04002C8A RID: 11402
	public bool dontRandomizeOnStart;
}
