using System;
using UnityEngine;

// Token: 0x02001258 RID: 4696
public class DeferredAction
{
	// Token: 0x1700088C RID: 2188
	// (get) Token: 0x06006E6A RID: 28266 RVA: 0x0027472C File Offset: 0x0027292C
	// (set) Token: 0x06006E6B RID: 28267 RVA: 0x00274734 File Offset: 0x00272934
	public bool Idle { get; private set; }

	// Token: 0x1700088D RID: 2189
	// (get) Token: 0x06006E6C RID: 28268 RVA: 0x00274740 File Offset: 0x00272940
	public int Index
	{
		get
		{
			return (int)this.priority;
		}
	}

	// Token: 0x06006E6D RID: 28269 RVA: 0x00274748 File Offset: 0x00272948
	public DeferredAction(UnityEngine.Object sender, Action action, global::ActionPriority priority = global::ActionPriority.Medium)
	{
		this.sender = sender;
		this.action = action;
		this.priority = priority;
		this.Idle = true;
	}

	// Token: 0x06006E6E RID: 28270 RVA: 0x00274774 File Offset: 0x00272974
	public void Action()
	{
		if (this.Idle)
		{
			throw new Exception("Double invocation of a deferred action.");
		}
		this.Idle = true;
		if (this.sender)
		{
			this.action();
		}
	}

	// Token: 0x06006E6F RID: 28271 RVA: 0x002747A8 File Offset: 0x002729A8
	public void Invoke()
	{
		if (!this.Idle)
		{
			throw new Exception("Double invocation of a deferred action.");
		}
		global::LoadBalancer.Enqueue(this);
		this.Idle = false;
	}

	// Token: 0x06006E70 RID: 28272 RVA: 0x002747CC File Offset: 0x002729CC
	public static implicit operator bool(global::DeferredAction obj)
	{
		return obj != null;
	}

	// Token: 0x06006E71 RID: 28273 RVA: 0x002747D4 File Offset: 0x002729D4
	public static void Invoke(UnityEngine.Object sender, Action action, global::ActionPriority priority = global::ActionPriority.Medium)
	{
		new global::DeferredAction(sender, action, priority).Invoke();
	}

	// Token: 0x040067D8 RID: 26584
	private UnityEngine.Object sender;

	// Token: 0x040067D9 RID: 26585
	private Action action;

	// Token: 0x040067DA RID: 26586
	private global::ActionPriority priority = global::ActionPriority.Medium;
}
