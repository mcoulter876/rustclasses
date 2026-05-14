using System;
using System.Collections;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001834 RID: 6196
	public class CoverPoint
	{
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06008F91 RID: 36753 RVA: 0x0032EDD8 File Offset: 0x0032CFD8
		// (set) Token: 0x06008F92 RID: 36754 RVA: 0x0032EDE0 File Offset: 0x0032CFE0
		public CoverPointVolume Volume { get; private set; }

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06008F93 RID: 36755 RVA: 0x0032EDEC File Offset: 0x0032CFEC
		// (set) Token: 0x06008F94 RID: 36756 RVA: 0x0032EE18 File Offset: 0x0032D018
		public Vector3 Position
		{
			get
			{
				if (this.IsDynamic && this.SourceTransform != null)
				{
					return this.SourceTransform.position;
				}
				return this._staticPosition;
			}
			set
			{
				this._staticPosition = value;
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06008F95 RID: 36757 RVA: 0x0032EE24 File Offset: 0x0032D024
		// (set) Token: 0x06008F96 RID: 36758 RVA: 0x0032EE50 File Offset: 0x0032D050
		public Vector3 Normal
		{
			get
			{
				if (this.IsDynamic && this.SourceTransform != null)
				{
					return this.SourceTransform.forward;
				}
				return this._staticNormal;
			}
			set
			{
				this._staticNormal = value;
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06008F97 RID: 36759 RVA: 0x0032EE5C File Offset: 0x0032D05C
		// (set) Token: 0x06008F98 RID: 36760 RVA: 0x0032EE64 File Offset: 0x0032D064
		public global::BaseEntity ReservedFor { get; set; }

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06008F99 RID: 36761 RVA: 0x0032EE70 File Offset: 0x0032D070
		public bool IsReserved
		{
			get
			{
				return this.ReservedFor != null;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06008F9A RID: 36762 RVA: 0x0032EE80 File Offset: 0x0032D080
		// (set) Token: 0x06008F9B RID: 36763 RVA: 0x0032EE88 File Offset: 0x0032D088
		public bool IsCompromised { get; set; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06008F9C RID: 36764 RVA: 0x0032EE94 File Offset: 0x0032D094
		// (set) Token: 0x06008F9D RID: 36765 RVA: 0x0032EE9C File Offset: 0x0032D09C
		public float Score { get; set; }

		// Token: 0x06008F9E RID: 36766 RVA: 0x0032EEA8 File Offset: 0x0032D0A8
		public bool IsValidFor(global::BaseEntity entity)
		{
			return !this.IsCompromised && (this.ReservedFor == null || this.ReservedFor == entity);
		}

		// Token: 0x06008F9F RID: 36767 RVA: 0x0032EED0 File Offset: 0x0032D0D0
		public CoverPoint(CoverPointVolume volume, float score)
		{
			this.Volume = volume;
			this.Score = score;
		}

		// Token: 0x06008FA0 RID: 36768 RVA: 0x0032EEE8 File Offset: 0x0032D0E8
		public void CoverIsCompromised(float cooldown)
		{
			if (this.IsCompromised)
			{
				return;
			}
			if (this.Volume != null)
			{
				this.Volume.StartCoroutine(this.StartCooldown(cooldown));
			}
		}

		// Token: 0x06008FA1 RID: 36769 RVA: 0x0032EF14 File Offset: 0x0032D114
		private IEnumerator StartCooldown(float cooldown)
		{
			this.IsCompromised = true;
			yield return UnityEngine.CoroutineEx.waitForSeconds(cooldown);
			this.IsCompromised = false;
			yield break;
		}

		// Token: 0x06008FA2 RID: 36770 RVA: 0x0032EF2C File Offset: 0x0032D12C
		public bool ProvidesCoverFromPoint(Vector3 point, float arcThreshold)
		{
			Vector3 normalized = (this.Position - point).normalized;
			return Vector3.Dot(this.Normal, normalized) < arcThreshold;
		}

		// Token: 0x04008964 RID: 35172
		public CoverPoint.CoverType NormalCoverType;

		// Token: 0x04008965 RID: 35173
		public bool IsDynamic;

		// Token: 0x04008966 RID: 35174
		public Transform SourceTransform;

		// Token: 0x04008967 RID: 35175
		private Vector3 _staticPosition;

		// Token: 0x04008968 RID: 35176
		private Vector3 _staticNormal;

		// Token: 0x02001835 RID: 6197
		public enum CoverType
		{
			// Token: 0x0400896D RID: 35181
			Full,
			// Token: 0x0400896E RID: 35182
			Partial,
			// Token: 0x0400896F RID: 35183
			None
		}
	}
}
