using System;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017F1 RID: 6129
	public class RespawnAtBagHandler : BaseNexusRequestHandler<SleepingBagRespawnRequest>
	{
		// Token: 0x06008E84 RID: 36484 RVA: 0x0032A29C File Offset: 0x0032849C
		protected override void Handle()
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(base.Request.userId) ?? global::BasePlayer.FindSleeping(base.Request.userId);
			if (basePlayer != null)
			{
				if (basePlayer.IsConnected)
				{
					basePlayer.Kick("You're apparently respawning from a another zone - contact developers!", true);
				}
				basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			global::BasePlayer basePlayer2 = SingletonComponent<global::ServerMgr>.Instance.SpawnNewPlayer(null);
			basePlayer2.userID = base.Request.userId;
			basePlayer2.UserIDString = base.Request.userId.ToString();
			basePlayer2.displayName = basePlayer2.UserIDString;
			basePlayer2.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, true);
			string message;
			if (!global::SleepingBag.TrySpawnPlayer(basePlayer2, base.Request.sleepingBagId, out message))
			{
				basePlayer2.Kill(global::BaseNetworkable.DestroyMode.None);
				base.SendError(message);
			}
			if (basePlayer2.isMounted)
			{
				basePlayer2.DisableTransferProtection();
			}
			else if (!basePlayer2.isMounted)
			{
				basePlayer2.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, false);
			}
			basePlayer2.LoadSecondaryData(base.Request.secondaryData);
			basePlayer2.LoadClanInfo();
		}
	}
}
