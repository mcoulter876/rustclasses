using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E9 RID: 5865
	[RequireComponent(typeof(FGroundFitter_Movement))]
	public abstract class FGroundFitter_InputBase : MonoBehaviour
	{
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06008691 RID: 34449 RVA: 0x002F8594 File Offset: 0x002F6794
		// (set) Token: 0x06008692 RID: 34450 RVA: 0x002F859C File Offset: 0x002F679C
		public float RotationOffset { get; protected set; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06008693 RID: 34451 RVA: 0x002F85A8 File Offset: 0x002F67A8
		// (set) Token: 0x06008694 RID: 34452 RVA: 0x002F85B0 File Offset: 0x002F67B0
		public bool Sprint { get; protected set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06008695 RID: 34453 RVA: 0x002F85BC File Offset: 0x002F67BC
		// (set) Token: 0x06008696 RID: 34454 RVA: 0x002F85C4 File Offset: 0x002F67C4
		public Vector3 MoveVector { get; protected set; }

		// Token: 0x06008697 RID: 34455 RVA: 0x002F85D0 File Offset: 0x002F67D0
		public virtual void Start()
		{
			this.fitter = base.GetComponent<FGroundFitter>();
			this.controller = base.GetComponent<FGroundFitter_Movement>();
			this.RotationOffset = 0f;
			this.Sprint = false;
			this.MoveVector = Vector3.zero;
		}

		// Token: 0x06008698 RID: 34456 RVA: 0x002F8608 File Offset: 0x002F6808
		protected virtual void TriggerJump()
		{
			this.controller.Jump();
		}

		// Token: 0x04007FF7 RID: 32759
		protected FGroundFitter fitter;

		// Token: 0x04007FF8 RID: 32760
		protected FGroundFitter_Movement controller;
	}
}
