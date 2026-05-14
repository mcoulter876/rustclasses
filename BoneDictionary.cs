using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200061A RID: 1562
public class BoneDictionary
{
	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x06004048 RID: 16456 RVA: 0x00185730 File Offset: 0x00183930
	public int Count
	{
		get
		{
			return this.transforms.Length;
		}
	}

	// Token: 0x06004049 RID: 16457 RVA: 0x0018573C File Offset: 0x0018393C
	public BoneDictionary(Transform rootBone)
	{
		this.transform = rootBone;
		this.transforms = rootBone.GetComponentsInChildren<Transform>(true);
		this.names = new string[this.transforms.Length];
		for (int i = 0; i < this.transforms.Length; i++)
		{
			Transform transform = this.transforms[i];
			if (transform != null)
			{
				this.names[i] = transform.name;
			}
		}
		this.BuildBoneDictionary();
	}

	// Token: 0x0600404A RID: 16458 RVA: 0x001857D8 File Offset: 0x001839D8
	public BoneDictionary(Transform rootBone, Transform[] boneTransforms, string[] boneNames)
	{
		this.transform = rootBone;
		this.transforms = boneTransforms;
		this.names = boneNames;
		this.BuildBoneDictionary();
	}

	// Token: 0x0600404B RID: 16459 RVA: 0x0018582C File Offset: 0x00183A2C
	private void BuildBoneDictionary()
	{
		for (int i = 0; i < this.transforms.Length; i++)
		{
			Transform transform = this.transforms[i];
			string text = this.names[i];
			uint num = global::StringPool.Get(text);
			if (!this.nameDict.ContainsKey(text))
			{
				this.nameDict.Add(text, transform);
			}
			if (!this.hashDict.ContainsKey(num))
			{
				this.hashDict.Add(num, transform);
			}
			if (transform != null && !this.transformDict.ContainsKey(transform))
			{
				this.transformDict.Add(transform, num);
			}
		}
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x001858C4 File Offset: 0x00183AC4
	public Transform FindBone(string name, bool defaultToRoot = true)
	{
		Transform result = null;
		if (this.nameDict.TryGetValue(name, out result))
		{
			return result;
		}
		if (!defaultToRoot)
		{
			return null;
		}
		return this.transform;
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x001858F0 File Offset: 0x00183AF0
	public Transform FindBone(uint hash, bool defaultToRoot = true)
	{
		Transform result = null;
		if (this.hashDict.TryGetValue(hash, out result))
		{
			return result;
		}
		if (!defaultToRoot)
		{
			return null;
		}
		return this.transform;
	}

	// Token: 0x0600404E RID: 16462 RVA: 0x0018591C File Offset: 0x00183B1C
	public uint FindBoneID(Transform transform)
	{
		uint result;
		if (!this.transformDict.TryGetValue(transform, out result))
		{
			return global::StringPool.closest;
		}
		return result;
	}

	// Token: 0x04002CD6 RID: 11478
	public Transform transform;

	// Token: 0x04002CD7 RID: 11479
	public Transform[] transforms;

	// Token: 0x04002CD8 RID: 11480
	public string[] names;

	// Token: 0x04002CD9 RID: 11481
	private Dictionary<string, Transform> nameDict = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04002CDA RID: 11482
	private Dictionary<uint, Transform> hashDict = new Dictionary<uint, Transform>();

	// Token: 0x04002CDB RID: 11483
	private Dictionary<Transform, uint> transformDict = new Dictionary<Transform, uint>();
}
