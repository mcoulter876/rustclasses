using System;
using UnityEngine;
using UnityEngine.Events;

namespace Rust.Modular
{
	// Token: 0x02001816 RID: 6166
	public class EnableDisableEvent : MonoBehaviour
	{
		// Token: 0x06008F05 RID: 36613 RVA: 0x0032CF98 File Offset: 0x0032B198
		protected void OnEnable()
		{
			if (this.enableEvent != null)
			{
				this.enableEvent.Invoke();
			}
		}

		// Token: 0x06008F06 RID: 36614 RVA: 0x0032CFB0 File Offset: 0x0032B1B0
		protected void OnDisable()
		{
			if (this.disableEvent != null)
			{
				this.disableEvent.Invoke();
			}
		}

		// Token: 0x040088EF RID: 35055
		[SerializeField]
		private UnityEvent enableEvent;

		// Token: 0x040088F0 RID: 35056
		[SerializeField]
		private UnityEvent disableEvent;
	}
}
