using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001865 RID: 6245
	[Serializable]
	public class LineCoverGroup : CoverGroup
	{
		// Token: 0x06009076 RID: 36982 RVA: 0x00334630 File Offset: 0x00332830
		public static Vector3 GetCircleInscribedInCorner(Vector3 corner, Vector3 dir1, Vector3 dir2, float radius)
		{
			dir1 = dir1.NormalizeXZ();
			dir2 = dir2.NormalizeXZ();
			float num = Vector3.Angle(dir1, dir2);
			float d = radius / Mathf.Sin(num * 0.5f * 0.017453292f);
			Vector3 normalized = (dir1 + dir2).normalized;
			return corner + normalized * d;
		}

		// Token: 0x06009077 RID: 36983 RVA: 0x00334688 File Offset: 0x00332888
		public static ValueTuple<Cover, Cover> GetLineCovers(Vector3 a, Vector3 b, Vector3 from)
		{
			bool flag = Vector3.Cross(b - a, from - a).y < 0f;
			Vector3 circleInscribedInCorner = LineCoverGroup.GetCircleInscribedInCorner(a, a - from, b - a, 0.5f);
			float y = Quaternion.LookRotation(from - a).eulerAngles.y;
			Cover item = new Cover(circleInscribedInCorner, y, flag ? Cover.Peeks.Left : Cover.Peeks.Right);
			Vector3 circleInscribedInCorner2 = LineCoverGroup.GetCircleInscribedInCorner(b, b - from, a - b, 0.5f);
			float y2 = Quaternion.LookRotation(from - b).eulerAngles.y;
			Cover item2 = new Cover(circleInscribedInCorner2, y2, flag ? Cover.Peeks.Right : Cover.Peeks.Left);
			return new ValueTuple<Cover, Cover>(item, item2);
		}

		// Token: 0x06009078 RID: 36984 RVA: 0x00334748 File Offset: 0x00332948
		public override bool GetCovers(Transform transform, List<Cover> covers, Vector3 threatLocation)
		{
			Vector3 vector = this.rotate90 ? transform.right : transform.forward;
			Vector3 vector2 = (threatLocation - transform.position).NormalizeXZ();
			vector = Vector3.Project(vector2, vector).normalized;
			Vector3 a = new Vector3(vector.z, 0f, -vector.x);
			if (Vector3.Dot(vector, vector2) < 0.5f)
			{
				return false;
			}
			Vector3 b = -vector * this.thickness;
			float num = this.length - 1f + 0.25f;
			if (num < 0f)
			{
				return false;
			}
			if (num <= 0.5f)
			{
				num = this.length;
			}
			Vector3 a2 = transform.position + b + a * num * 0.5f;
			Vector3 b2 = transform.position + b - a * num * 0.5f;
			ValueTuple<Cover, Cover> lineCovers = LineCoverGroup.GetLineCovers(a2, b2, threatLocation);
			covers.Add(lineCovers.Item1);
			covers.Add(lineCovers.Item2);
			return true;
		}

		// Token: 0x04008A76 RID: 35446
		[SerializeField]
		private float length = 5f;

		// Token: 0x04008A77 RID: 35447
		[SerializeField]
		private float thickness = 0.5f;

		// Token: 0x04008A78 RID: 35448
		[SerializeField]
		private bool rotate90;
	}
}
