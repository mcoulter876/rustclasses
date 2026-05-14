using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000B22 RID: 2850
[CreateAssetMenu(menuName = "Rust/Skeleton Properties")]
public class SkeletonProperties : ScriptableObject
{
	// Token: 0x0600565B RID: 22107 RVA: 0x001EA8F0 File Offset: 0x001E8AF0
	public void OnValidate()
	{
		if (this.boneReference == null)
		{
			Debug.LogWarning("boneReference is null on " + base.name, this);
			return;
		}
		List<global::SkeletonProperties.BoneProperty> list = this.bones.ToList<global::SkeletonProperties.BoneProperty>();
		using (List<Transform>.Enumerator enumerator = this.boneReference.transform.GetAllChildren().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Transform child = enumerator.Current;
				if (list.All((global::SkeletonProperties.BoneProperty x) => x.bone != child.gameObject))
				{
					list.Add(new global::SkeletonProperties.BoneProperty
					{
						bone = child.gameObject,
						boneName = child.name.ToLower()
					});
				}
			}
		}
		this.bones = list.ToArray();
	}

	// Token: 0x0600565C RID: 22108 RVA: 0x001EA9D4 File Offset: 0x001E8BD4
	private void BuildDictionary()
	{
		this.quickLookup = new Dictionary<uint, global::SkeletonProperties.BoneProperty>();
		if (this.boneReference == null)
		{
			Debug.LogWarning("boneReference is null on " + base.name, this);
			return;
		}
		foreach (global::SkeletonProperties.BoneProperty boneProperty in this.bones)
		{
			if (boneProperty == null || boneProperty.bone == null || boneProperty.bone.name == null)
			{
				Debug.LogWarning("Bone error in SkeletonProperties.BuildDictionary for " + this.boneReference.name);
			}
			else
			{
				uint key = global::StringPool.Get(boneProperty.bone.name);
				if (!this.quickLookup.ContainsKey(key))
				{
					this.quickLookup.Add(key, boneProperty);
				}
				else
				{
					string name = boneProperty.bone.name;
					string name2 = this.quickLookup[key].bone.name;
					Debug.LogWarning(string.Concat(new string[]
					{
						"Duplicate bone id ",
						key.ToString(),
						" for ",
						name,
						" and ",
						name2
					}));
				}
			}
		}
	}

	// Token: 0x0600565D RID: 22109 RVA: 0x001EAAFC File Offset: 0x001E8CFC
	public global::SkeletonProperties.BoneProperty FindBone(uint id)
	{
		if (this.quickLookup == null)
		{
			this.BuildDictionary();
		}
		global::SkeletonProperties.BoneProperty result = null;
		if (!this.quickLookup.TryGetValue(id, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x0400448F RID: 17551
	public GameObject boneReference;

	// Token: 0x04004490 RID: 17552
	[global::BoneProperty]
	public global::SkeletonProperties.BoneProperty[] bones;

	// Token: 0x04004491 RID: 17553
	[NonSerialized]
	private Dictionary<uint, global::SkeletonProperties.BoneProperty> quickLookup;

	// Token: 0x02000B23 RID: 2851
	[Serializable]
	public class BoneProperty
	{
		// Token: 0x04004492 RID: 17554
		public GameObject bone;

		// Token: 0x04004493 RID: 17555
		public string boneName;

		// Token: 0x04004494 RID: 17556
		public global::HitArea area;
	}
}
