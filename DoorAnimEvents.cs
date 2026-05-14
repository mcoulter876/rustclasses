using System;
using Rust;
using UnityEngine;

// Token: 0x020006FA RID: 1786
public class DoorAnimEvents : MonoBehaviour, IClientComponent
{
	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x0600433C RID: 17212 RVA: 0x00194250 File Offset: 0x00192450
	public Animator animator
	{
		get
		{
			if (this._animator == null)
			{
				this._animator = base.GetComponent<Animator>();
			}
			return this._animator;
		}
	}

	// Token: 0x0600433D RID: 17213 RVA: 0x0019426C File Offset: 0x0019246C
	public void DoorOpenStart()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!this.openStart.isValid)
		{
			return;
		}
		if (this.animator.IsInTransition(0))
		{
			return;
		}
		if (this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
		{
			return;
		}
		if (this.checkAnimSpeed && this.animator.GetCurrentAnimatorStateInfo(0).speed < 0f)
		{
			return;
		}
		global::Effect.client.Run(this.openStart.resourcePath, (this.soundTarget == null) ? base.gameObject : this.soundTarget);
	}

	// Token: 0x0600433E RID: 17214 RVA: 0x0019430C File Offset: 0x0019250C
	public void DoorOpenEnd()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!this.openEnd.isValid)
		{
			return;
		}
		if (this.animator.IsInTransition(0))
		{
			return;
		}
		if (this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.5f)
		{
			return;
		}
		if (this.checkAnimSpeed && this.animator.GetCurrentAnimatorStateInfo(0).speed < 0f)
		{
			return;
		}
		global::Effect.client.Run(this.openEnd.resourcePath, (this.soundTarget == null) ? base.gameObject : this.soundTarget);
	}

	// Token: 0x0600433F RID: 17215 RVA: 0x001943AC File Offset: 0x001925AC
	public void DoorCloseStart()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!this.closeStart.isValid)
		{
			return;
		}
		if (this.animator.IsInTransition(0))
		{
			return;
		}
		if (this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
		{
			return;
		}
		if (this.checkAnimSpeed && this.animator.GetCurrentAnimatorStateInfo(0).speed > 0f)
		{
			return;
		}
		global::Effect.client.Run(this.closeStart.resourcePath, (this.soundTarget == null) ? base.gameObject : this.soundTarget);
	}

	// Token: 0x06004340 RID: 17216 RVA: 0x0019444C File Offset: 0x0019264C
	public void DoorCloseEnd()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!this.closeEnd.isValid)
		{
			return;
		}
		if (this.animator.IsInTransition(0))
		{
			return;
		}
		if (this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.5f)
		{
			return;
		}
		if (this.checkAnimSpeed && this.animator.GetCurrentAnimatorStateInfo(0).speed > 0f)
		{
			return;
		}
		global::Effect.client.Run(this.closeEnd.resourcePath, (this.soundTarget == null) ? base.gameObject : this.soundTarget);
	}

	// Token: 0x0400305F RID: 12383
	public global::GameObjectRef openStart;

	// Token: 0x04003060 RID: 12384
	public global::GameObjectRef openEnd;

	// Token: 0x04003061 RID: 12385
	public global::GameObjectRef closeStart;

	// Token: 0x04003062 RID: 12386
	public global::GameObjectRef closeEnd;

	// Token: 0x04003063 RID: 12387
	public GameObject soundTarget;

	// Token: 0x04003064 RID: 12388
	public bool checkAnimSpeed;

	// Token: 0x04003065 RID: 12389
	private Animator _animator;
}
