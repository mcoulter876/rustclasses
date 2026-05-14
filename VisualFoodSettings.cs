using System;
using UnityEngine;

// Token: 0x0200081E RID: 2078
public class VisualFoodSettings : global::PrefabAttribute, IClientComponent
{
	// Token: 0x06004886 RID: 18566 RVA: 0x001AAA84 File Offset: 0x001A8C84
	protected override Type GetIndexedType()
	{
		return typeof(global::VisualFoodSettings);
	}

	// Token: 0x040034DA RID: 13530
	public Transform strippedParent;

	// Token: 0x040034DB RID: 13531
	public global::VisualFoodSettings.VisualFoodSetting[] settings;

	// Token: 0x0200081F RID: 2079
	[Serializable]
	public class VisualFoodSetting
	{
		// Token: 0x06004888 RID: 18568 RVA: 0x001AAA98 File Offset: 0x001A8C98
		public void ProcessSpawnPos(Transform rootTransform)
		{
			if (this.parents != null && this.parents.Length != 0)
			{
				this.parentPositions = new Vector3[this.parents.Length];
				this.parentRotations = new Quaternion[this.parents.Length];
				this.parentScales = new Vector3[this.parents.Length];
				for (int i = 0; i < this.parents.Length; i++)
				{
					if (this.parents[i] != null)
					{
						this.parentPositions[i] = this.parents[i].position;
						this.parentRotations[i] = this.parents[i].rotation;
						this.parentScales[i] = this.parents[i].localScale;
					}
				}
			}
			if (this.effects != null && this.effects.Length != 0)
			{
				this.effectParentPositions = new Vector3[this.effects.Length];
				this.effectParentRotations = new Quaternion[this.effects.Length];
				this.effectParentScales = new Vector3[this.effects.Length];
				for (int j = 0; j < this.effects.Length; j++)
				{
					if (this.effects[j] != null)
					{
						this.effectParentPositions[j] = this.effects[j].position;
						this.effectParentRotations[j] = this.effects[j].rotation;
						this.effectParentScales[j] = this.effects[j].localScale;
					}
				}
			}
		}

		// Token: 0x040034DC RID: 13532
		public global::GameObjectRef model;

		// Token: 0x040034DD RID: 13533
		public global::GameObjectRef effectPrefab;

		// Token: 0x040034DE RID: 13534
		public global::ItemDefinition[] items;

		// Token: 0x040034DF RID: 13535
		public Transform[] parents;

		// Token: 0x040034E0 RID: 13536
		public Transform[] effects;

		// Token: 0x040034E1 RID: 13537
		[HideInInspector]
		public Vector3[] parentPositions;

		// Token: 0x040034E2 RID: 13538
		[HideInInspector]
		public Quaternion[] parentRotations;

		// Token: 0x040034E3 RID: 13539
		[HideInInspector]
		public Vector3[] parentScales;

		// Token: 0x040034E4 RID: 13540
		[HideInInspector]
		public Vector3[] effectParentPositions;

		// Token: 0x040034E5 RID: 13541
		[HideInInspector]
		public Quaternion[] effectParentRotations;

		// Token: 0x040034E6 RID: 13542
		[HideInInspector]
		public Vector3[] effectParentScales;
	}
}
