using System;

namespace GameTips
{
	// Token: 0x020013CE RID: 5070
	public abstract class BaseTip
	{
		// Token: 0x0600746A RID: 29802
		public abstract Translate.Phrase GetPhrase();

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x0600746B RID: 29803
		public abstract bool ShouldShow { get; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x0600746C RID: 29804 RVA: 0x00290430 File Offset: 0x0028E630
		public string Type
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x0600746D RID: 29805 RVA: 0x00290440 File Offset: 0x0028E640
		public virtual bool CanShowInTutorial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x0600746E RID: 29806 RVA: 0x00290444 File Offset: 0x0028E644
		protected bool PlayerIsInTutorial
		{
			get
			{
				return false;
			}
		}
	}
}
