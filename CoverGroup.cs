using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001864 RID: 6244
	[Serializable]
	public class CoverGroup : Pool.IPooled, IDisposable
	{
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x0600906E RID: 36974 RVA: 0x003345D4 File Offset: 0x003327D4
		public bool HasCovers
		{
			get
			{
				return this.covers.Count > 0;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x0600906F RID: 36975 RVA: 0x003345E4 File Offset: 0x003327E4
		public virtual bool IsSlow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009070 RID: 36976 RVA: 0x003345E8 File Offset: 0x003327E8
		public virtual void GenerateCovers(GameObject gameObject)
		{
		}

		// Token: 0x06009071 RID: 36977 RVA: 0x003345EC File Offset: 0x003327EC
		public virtual bool GetCovers(Transform transform, List<Cover> covers, Vector3 from)
		{
			return false;
		}

		// Token: 0x06009072 RID: 36978 RVA: 0x003345F0 File Offset: 0x003327F0
		public virtual void EnterPool()
		{
			this.covers.Clear();
		}

		// Token: 0x06009073 RID: 36979 RVA: 0x00334600 File Offset: 0x00332800
		public virtual void LeavePool()
		{
		}

		// Token: 0x06009074 RID: 36980 RVA: 0x00334604 File Offset: 0x00332804
		public void Dispose()
		{
			CoverGroup coverGroup = this;
			Pool.Free<CoverGroup>(ref coverGroup);
		}

		// Token: 0x04008A74 RID: 35444
		[SerializeField]
		protected bool isTall;

		// Token: 0x04008A75 RID: 35445
		protected List<Cover> covers = new List<Cover>();
	}
}
