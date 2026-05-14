using System;
using Facepunch;
using UnityEngine;

// Token: 0x0200066C RID: 1644
public class Model : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x060040EF RID: 16623 RVA: 0x00188148 File Offset: 0x00186348
	protected void OnEnable()
	{
		this.skin = -1;
	}

	// Token: 0x060040F0 RID: 16624 RVA: 0x00188154 File Offset: 0x00186354
	public void BuildBoneDictionary()
	{
		if (this.boneDict != null)
		{
			return;
		}
		this.boneDict = new global::BoneDictionary(base.transform, this.boneTransforms, this.boneNames);
	}

	// Token: 0x060040F1 RID: 16625 RVA: 0x0018817C File Offset: 0x0018637C
	public int GetSkin()
	{
		return this.skin;
	}

	// Token: 0x060040F2 RID: 16626 RVA: 0x00188184 File Offset: 0x00186384
	private Transform FindBoneInternal(string name)
	{
		this.BuildBoneDictionary();
		return this.boneDict.FindBone(name, false);
	}

	// Token: 0x060040F3 RID: 16627 RVA: 0x0018819C File Offset: 0x0018639C
	public Transform FindBone(string name)
	{
		this.BuildBoneDictionary();
		Transform result = this.rootBone;
		if (string.IsNullOrEmpty(name))
		{
			return result;
		}
		return this.boneDict.FindBone(name, true);
	}

	// Token: 0x060040F4 RID: 16628 RVA: 0x001881D0 File Offset: 0x001863D0
	public Transform FindBone(uint hash)
	{
		this.BuildBoneDictionary();
		Transform result = this.rootBone;
		if (hash == 0U)
		{
			return result;
		}
		return this.boneDict.FindBone(hash, true);
	}

	// Token: 0x060040F5 RID: 16629 RVA: 0x00188200 File Offset: 0x00186400
	public uint FindBoneID(Transform transform)
	{
		this.BuildBoneDictionary();
		return this.boneDict.FindBoneID(transform);
	}

	// Token: 0x060040F6 RID: 16630 RVA: 0x00188214 File Offset: 0x00186414
	public bool HasBone(string name, out Transform bone)
	{
		this.BuildBoneDictionary();
		bone = this.boneDict.FindBone(name, false);
		return bone != null;
	}

	// Token: 0x060040F7 RID: 16631 RVA: 0x00188234 File Offset: 0x00186434
	public Transform[] GetBones()
	{
		this.BuildBoneDictionary();
		return this.boneDict.transforms;
	}

	// Token: 0x060040F8 RID: 16632 RVA: 0x00188248 File Offset: 0x00186448
	public Transform FindClosestBone(Vector3 worldPos)
	{
		Transform result = this.rootBone;
		float num = float.MaxValue;
		for (int i = 0; i < this.boneTransforms.Length; i++)
		{
			Transform transform = this.boneTransforms[i];
			if (!(transform == null))
			{
				float num2 = Vector3.Distance(transform.position, worldPos);
				if (num2 < num)
				{
					result = transform;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001882A0 File Offset: 0x001864A0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060040FA RID: 16634 RVA: 0x001882A4 File Offset: 0x001864A4
	public void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (this == null)
		{
			return;
		}
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.rootBone == null)
		{
			this.rootBone = base.transform;
		}
		this.boneTransforms = this.rootBone.GetComponentsInChildren<Transform>(true);
		this.boneNames = new string[this.boneTransforms.Length];
		for (int i = 0; i < this.boneTransforms.Length; i++)
		{
			this.boneNames[i] = this.boneTransforms[i].name;
		}
	}

	// Token: 0x04002E0E RID: 11790
	public SphereCollider collision;

	// Token: 0x04002E0F RID: 11791
	public Transform rootBone;

	// Token: 0x04002E10 RID: 11792
	public Transform headBone;

	// Token: 0x04002E11 RID: 11793
	public Transform eyeBone;

	// Token: 0x04002E12 RID: 11794
	public Animator animator;

	// Token: 0x04002E13 RID: 11795
	public Skeleton skeleton;

	// Token: 0x04002E14 RID: 11796
	[HideInInspector]
	public Transform[] boneTransforms;

	// Token: 0x04002E15 RID: 11797
	[HideInInspector]
	public string[] boneNames;

	// Token: 0x04002E16 RID: 11798
	internal global::BoneDictionary boneDict;

	// Token: 0x04002E17 RID: 11799
	internal int skin;
}
