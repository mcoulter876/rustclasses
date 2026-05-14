using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine.Assertions;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001907 RID: 6407
	public class LockState
	{
		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060093A9 RID: 37801 RVA: 0x00348BBC File Offset: 0x00346DBC
		public bool IsLocked
		{
			get
			{
				return this.locks.Count > 0;
			}
		}

		// Token: 0x060093AA RID: 37802 RVA: 0x00348BCC File Offset: 0x00346DCC
		public LockState.LockHandle AddLock()
		{
			LockState.LockHandle lockHandle = Pool.Get<LockState.LockHandle>();
			this.locks.Add(lockHandle);
			return lockHandle;
		}

		// Token: 0x060093AB RID: 37803 RVA: 0x00348BF0 File Offset: 0x00346DF0
		public bool RemoveLock(ref LockState.LockHandle handle)
		{
			if (handle == null)
			{
				return false;
			}
			bool flag = this.locks.Remove(handle);
			Assert.IsTrue(flag, "Trying to remove a lock that doesn't exist");
			if (flag)
			{
				Pool.FreeUnsafe<LockState.LockHandle>(ref handle);
			}
			return flag;
		}

		// Token: 0x04008D10 RID: 36112
		private HashSet<LockState.LockHandle> locks = new HashSet<LockState.LockHandle>();

		// Token: 0x02001908 RID: 6408
		public class LockHandle
		{
		}
	}
}
