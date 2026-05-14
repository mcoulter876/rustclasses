using System;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x0200183A RID: 6202
	public class ManualCoverPoint : FacepunchBehaviour
	{
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06008FB6 RID: 36790 RVA: 0x0032F69C File Offset: 0x0032D89C
		public Vector3 Position
		{
			get
			{
				return base.transform.position;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06008FB7 RID: 36791 RVA: 0x0032F6AC File Offset: 0x0032D8AC
		public float DirectionMagnitude
		{
			get
			{
				if (this.Volume != null)
				{
					return this.Volume.CoverPointRayLength;
				}
				return 1f;
			}
		}

		// Token: 0x06008FB8 RID: 36792 RVA: 0x0032F6D0 File Offset: 0x0032D8D0
		private void Awake()
		{
			if (base.transform.parent != null)
			{
				this.Volume = base.transform.parent.GetComponent<CoverPointVolume>();
			}
		}

		// Token: 0x06008FB9 RID: 36793 RVA: 0x0032F6FC File Offset: 0x0032D8FC
		public CoverPoint ToCoverPoint(CoverPointVolume volume)
		{
			this.Volume = volume;
			if (this.IsDynamic)
			{
				CoverPoint coverPoint = new CoverPoint(this.Volume, this.Score);
				coverPoint.IsDynamic = true;
				coverPoint.SourceTransform = base.transform;
				coverPoint.NormalCoverType = this.NormalCoverType;
				Transform transform = base.transform;
				coverPoint.Position = ((transform != null) ? transform.position : Vector3.zero);
				return coverPoint;
			}
			Vector3 normalized = (base.transform.rotation * this.Normal).normalized;
			return new CoverPoint(this.Volume, this.Score)
			{
				IsDynamic = false,
				Position = base.transform.position,
				Normal = normalized,
				NormalCoverType = this.NormalCoverType
			};
		}

		// Token: 0x04008984 RID: 35204
		public bool IsDynamic;

		// Token: 0x04008985 RID: 35205
		public float Score = 2f;

		// Token: 0x04008986 RID: 35206
		public CoverPointVolume Volume;

		// Token: 0x04008987 RID: 35207
		public Vector3 Normal;

		// Token: 0x04008988 RID: 35208
		public CoverPoint.CoverType NormalCoverType;
	}
}
