using System;
using Development.Attributes;
using UnityEngine;

// Token: 0x020006AF RID: 1711
[Development.Attributes.ResetStaticFields]
public class Buttons
{
	// Token: 0x020006B0 RID: 1712
	public class ConButton : ConsoleSystem.IConsoleButton
	{
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x0018D96C File Offset: 0x0018BB6C
		// (set) Token: 0x060041F2 RID: 16882 RVA: 0x0018D974 File Offset: 0x0018BB74
		public bool IsDown { get; set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x0018D980 File Offset: 0x0018BB80
		public TimeSince TimePressed
		{
			get
			{
				if (!this.IsDown)
				{
					return 0f;
				}
				return this._timePressed;
			}
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x0018D99C File Offset: 0x0018BB9C
		public void Reset()
		{
			this._timePressed = default(TimeSince);
			this.IsDown = false;
			this.frame = 0;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x0018D9B8 File Offset: 0x0018BBB8
		public bool JustPressed
		{
			get
			{
				return this.IsDown && this.frame == Time.frameCount;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060041F6 RID: 16886 RVA: 0x0018D9D4 File Offset: 0x0018BBD4
		public bool JustReleased
		{
			get
			{
				return !this.IsDown && this.frame == Time.frameCount;
			}
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x0018D9F0 File Offset: 0x0018BBF0
		public void Call(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060041F8 RID: 16888 RVA: 0x0018D9F4 File Offset: 0x0018BBF4
		// (set) Token: 0x060041F9 RID: 16889 RVA: 0x0018D9FC File Offset: 0x0018BBFC
		public bool IsPressed
		{
			get
			{
				return this.IsDown;
			}
			set
			{
				if (value == this.IsDown)
				{
					return;
				}
				this.IsDown = value;
				this.frame = Time.frameCount;
				this._timePressed = 0f;
			}
		}

		// Token: 0x04002F21 RID: 12065
		private int frame;

		// Token: 0x04002F22 RID: 12066
		private TimeSince _timePressed;
	}
}
