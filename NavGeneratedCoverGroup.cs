using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001868 RID: 6248
	public class NavGeneratedCoverGroup : CoverGroup
	{
		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06009081 RID: 36993 RVA: 0x00334E70 File Offset: 0x00333070
		public override bool IsSlow
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06009082 RID: 36994 RVA: 0x00334E74 File Offset: 0x00333074
		public override bool GetCovers(Transform transform, List<Cover> covers, Vector3 from)
		{
			if (this.cachedCovers.Count == 0)
			{
				return false;
			}
			foreach (Cover cover in this.cachedCovers)
			{
				Cover item = cover;
				item.position = transform.TransformPoint(cover.position);
				item.yaw = cover.yaw + transform.rotation.eulerAngles.y;
				covers.Add(item);
			}
			return true;
		}

		// Token: 0x04008A80 RID: 35456
		[SerializeField]
		public List<Cover> cachedCovers = new List<Cover>();
	}
}
