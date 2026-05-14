using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x0200124C RID: 4684
public class ConvarComponent : MonoBehaviour
{
	// Token: 0x06006E50 RID: 28240 RVA: 0x0027424C File Offset: 0x0027244C
	protected void OnEnable()
	{
		if (!this.ShouldRun())
		{
			return;
		}
		foreach (global::ConvarComponent.ConvarEvent convarEvent in this.List)
		{
			convarEvent.OnEnable();
		}
	}

	// Token: 0x06006E51 RID: 28241 RVA: 0x002742A8 File Offset: 0x002724A8
	protected void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		if (!this.ShouldRun())
		{
			return;
		}
		foreach (global::ConvarComponent.ConvarEvent convarEvent in this.List)
		{
			convarEvent.OnDisable();
		}
	}

	// Token: 0x06006E52 RID: 28242 RVA: 0x0027430C File Offset: 0x0027250C
	private bool ShouldRun()
	{
		return this.runOnServer;
	}

	// Token: 0x040067B4 RID: 26548
	public bool runOnServer = true;

	// Token: 0x040067B5 RID: 26549
	public bool runOnClient = true;

	// Token: 0x040067B6 RID: 26550
	public List<global::ConvarComponent.ConvarEvent> List = new List<global::ConvarComponent.ConvarEvent>();

	// Token: 0x0200124D RID: 4685
	[Serializable]
	public class ConvarEvent
	{
		// Token: 0x06006E54 RID: 28244 RVA: 0x00274340 File Offset: 0x00272540
		public void OnEnable()
		{
			this.cmd = ConsoleSystem.Index.Client.Find(this.convar);
			if (this.cmd == null)
			{
				this.cmd = ConsoleSystem.Index.Server.Find(this.convar);
			}
			if (this.cmd == null)
			{
				return;
			}
			this.cmd.OnValueChanged += this.cmd_OnValueChanged;
			this.cmd_OnValueChanged(this.cmd);
		}

		// Token: 0x06006E55 RID: 28245 RVA: 0x002743A4 File Offset: 0x002725A4
		private void cmd_OnValueChanged(ConsoleSystem.Command obj)
		{
			if (this.component == null)
			{
				return;
			}
			bool flag = obj.String == this.on;
			if (this.component.enabled == flag)
			{
				return;
			}
			this.component.enabled = flag;
		}

		// Token: 0x06006E56 RID: 28246 RVA: 0x002743F0 File Offset: 0x002725F0
		public void OnDisable()
		{
			if (Rust.Application.isQuitting)
			{
				return;
			}
			if (this.cmd == null)
			{
				return;
			}
			this.cmd.OnValueChanged -= this.cmd_OnValueChanged;
		}

		// Token: 0x040067B7 RID: 26551
		public string convar;

		// Token: 0x040067B8 RID: 26552
		public string on;

		// Token: 0x040067B9 RID: 26553
		public MonoBehaviour component;

		// Token: 0x040067BA RID: 26554
		internal ConsoleSystem.Command cmd;
	}
}
