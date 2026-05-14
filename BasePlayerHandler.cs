using System;

namespace CompanionServer.Handlers
{
	// Token: 0x02001401 RID: 5121
	public abstract class BasePlayerHandler<T> : BaseHandler<T> where T : class
	{
		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600756E RID: 30062 RVA: 0x00295320 File Offset: 0x00293520
		// (set) Token: 0x0600756F RID: 30063 RVA: 0x00295328 File Offset: 0x00293528
		private protected ulong UserId { protected get; private set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06007570 RID: 30064 RVA: 0x00295334 File Offset: 0x00293534
		// (set) Token: 0x06007571 RID: 30065 RVA: 0x0029533C File Offset: 0x0029353C
		private protected global::BasePlayer Player { protected get; private set; }

		// Token: 0x06007572 RID: 30066 RVA: 0x00295348 File Offset: 0x00293548
		public override void EnterPool()
		{
			this.UserId = 0UL;
			this.Player = null;
		}

		// Token: 0x06007573 RID: 30067 RVA: 0x0029535C File Offset: 0x0029355C
		public override ValidationResult Validate()
		{
			ValidationResult validationResult = base.Validate();
			if (validationResult != ValidationResult.Success)
			{
				return validationResult;
			}
			bool flag;
			int orGenerateAppToken = SingletonComponent<global::ServerMgr>.Instance.persistance.GetOrGenerateAppToken(base.Request.playerId, out flag);
			if (base.Request.playerId == 0UL || base.Request.playerToken != orGenerateAppToken)
			{
				return ValidationResult.NotFound;
			}
			if (flag)
			{
				return ValidationResult.Banned;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(base.Request.playerId);
			if (((user != null) ? user.group : global::ServerUsers.UserGroup.None) == global::ServerUsers.UserGroup.Banned)
			{
				return ValidationResult.Banned;
			}
			TokenBucketList<ulong> playerBuckets = base.PlayerBuckets;
			TokenBucket tokenBucket = (playerBuckets != null) ? playerBuckets.Get(base.Request.playerId) : null;
			if (tokenBucket != null && tokenBucket.TryTake(this.TokenCost))
			{
				this.UserId = base.Request.playerId;
				this.Player = (global::BasePlayer.FindByID(this.UserId) ?? global::BasePlayer.FindSleeping(this.UserId));
				base.Client.Subscribe(new CompanionServer.PlayerTarget(this.UserId));
				return ValidationResult.Success;
			}
			if (tokenBucket == null || !tokenBucket.IsNaughty)
			{
				return ValidationResult.RateLimit;
			}
			return ValidationResult.Rejected;
		}
	}
}
