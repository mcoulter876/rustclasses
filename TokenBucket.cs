using System;
using Facepunch;
using Network;

namespace CompanionServer
{
	// Token: 0x020013F8 RID: 5112
	public class TokenBucket : Pool.IPooled
	{
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x0600752E RID: 29998 RVA: 0x0029423C File Offset: 0x0029243C
		public bool IsFull
		{
			get
			{
				this.Update();
				return this._tokens >= this.Settings.MaxTokens;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x0600752F RID: 29999 RVA: 0x0029425C File Offset: 0x0029245C
		public bool IsNaughty
		{
			get
			{
				this.Update();
				return this._tokens <= -10.0;
			}
		}

		// Token: 0x06007530 RID: 30000 RVA: 0x00294278 File Offset: 0x00292478
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06007531 RID: 30001 RVA: 0x0029427C File Offset: 0x0029247C
		void Pool.IPooled.EnterPool()
		{
			this.Settings = null;
			this._lastUpdate = 0.0;
			this._tokens = 0.0;
		}

		// Token: 0x06007532 RID: 30002 RVA: 0x002942A4 File Offset: 0x002924A4
		public void Reset()
		{
			this._lastUpdate = TimeEx.realtimeSinceStartup;
			ITokenBucketSettings settings = this.Settings;
			this._tokens = ((settings != null) ? settings.MaxTokens : 0.0);
		}

		// Token: 0x06007533 RID: 30003 RVA: 0x002942D4 File Offset: 0x002924D4
		public bool TryTake(double requestedTokens)
		{
			this.Update();
			if (requestedTokens > this._tokens)
			{
				this._tokens -= 1.0;
				return false;
			}
			this._tokens -= requestedTokens;
			return true;
		}

		// Token: 0x06007534 RID: 30004 RVA: 0x0029430C File Offset: 0x0029250C
		private void Update()
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			double num = realtimeSinceStartup - this._lastUpdate;
			this._lastUpdate = realtimeSinceStartup;
			double num2 = num * this.Settings.TokensPerSec;
			this._tokens = Math.Min(this._tokens + num2, this.Settings.MaxTokens);
		}

		// Token: 0x04006E90 RID: 28304
		private double _lastUpdate;

		// Token: 0x04006E91 RID: 28305
		private double _tokens;

		// Token: 0x04006E92 RID: 28306
		public ITokenBucketSettings Settings;
	}
}
