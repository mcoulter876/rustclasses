using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001867 RID: 6247
	[Serializable]
	public class BoxCoverGroup : CoverGroup
	{
		// Token: 0x0600907D RID: 36989 RVA: 0x00334AE8 File Offset: 0x00332CE8
		public override void GenerateCovers(GameObject gameObject)
		{
			this.covers.Clear();
			global::BaseEntity component = gameObject.GetComponent<global::BaseEntity>();
			MeshRenderer componentInChildren = gameObject.GetComponentInChildren<MeshRenderer>();
			if (component != null)
			{
				Bounds bounds = component.bounds;
				this.obb = new OBB(gameObject.transform.position + bounds.center, bounds.size, gameObject.transform.rotation);
			}
			else if (componentInChildren != null)
			{
				this.obb = new OBB(gameObject.transform.position + componentInChildren.localBounds.center * componentInChildren.transform.lossyScale.x, componentInChildren.localBounds.size * componentInChildren.transform.lossyScale.x, gameObject.transform.rotation);
			}
			else
			{
				this.obb = new OBB(gameObject.transform.position + this.size.y * 0.5f * Vector3.up, this.size, gameObject.transform.rotation);
			}
			this.isTall = (this.obb.extents.y * 2f >= 1.8f);
			for (int i = 0; i < BoxCoverGroup.boxCorners.Length; i++)
			{
				ValueTuple<int, int> valueTuple = BoxCoverGroup.boxCorners[i];
				ValueTuple<int, int> valueTuple2 = BoxCoverGroup.boxCorners[(i + 1) % BoxCoverGroup.boxCorners.Length];
				Vector3 vector = this.obb.GetPoint((float)valueTuple.Item1, -1f, (float)valueTuple.Item2);
				Vector3 vector2 = this.obb.GetPoint((float)valueTuple2.Item1, -1f, (float)valueTuple2.Item2);
				Vector3 normalized = (vector2 - vector).normalized;
				vector += normalized * 0.875f;
				vector2 -= normalized * 0.875f;
				int num = Mathf.FloorToInt(Vector3.Distance(vector, vector2) / 1f);
				for (int j = 0; j < num; j++)
				{
					Cover.Peeks peeks = Cover.Peeks.None;
					if (!this.isTall)
					{
						peeks |= Cover.Peeks.Up;
					}
					else
					{
						if (j == 0)
						{
							peeks |= Cover.Peeks.Right;
						}
						if (j == num - 1)
						{
							peeks |= Cover.Peeks.Left;
						}
					}
					if (peeks != Cover.Peeks.None)
					{
						Vector3 vector3 = Vector3.Lerp(vector, vector2, (float)(j / (num - 1)));
						vector3 += Vector3.Cross(normalized, Vector3.up).normalized * 0.5f;
						Cover item = new Cover(vector3, Mathf.Atan2(vector2.x - vector.x, vector2.z - vector.z) * 57.29578f + 90f, peeks);
						this.covers.Add(item);
					}
				}
			}
		}

		// Token: 0x0600907E RID: 36990 RVA: 0x00334DE0 File Offset: 0x00332FE0
		public override bool GetCovers(Transform transform, List<Cover> covers, Vector3 from)
		{
			covers.AddRange(this.covers);
			return this.covers.Count > 0;
		}

		// Token: 0x04008A7D RID: 35453
		[SerializeField]
		private Vector3 size = new Vector3(5f, 1.5f, 1f);

		// Token: 0x04008A7E RID: 35454
		private OBB obb;

		// Token: 0x04008A7F RID: 35455
		[TupleElementNames(new string[]
		{
			"x",
			"z"
		})]
		private static readonly ValueTuple<int, int>[] boxCorners = new ValueTuple<int, int>[]
		{
			new ValueTuple<int, int>(1, 1),
			new ValueTuple<int, int>(1, -1),
			new ValueTuple<int, int>(-1, -1),
			new ValueTuple<int, int>(-1, 1)
		};
	}
}
