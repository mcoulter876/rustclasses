using System;
using System.Collections.Generic;
using System.Linq;

namespace ConVar
{
	// Token: 0x0200174E RID: 5966
	public class CopyPasteHistoryManager
	{
		// Token: 0x060089E2 RID: 35298 RVA: 0x00314958 File Offset: 0x00312B58
		public CopyPasteHistoryManager.PlayerHistory GetOrCreateHistory(ulong steamId)
		{
			CopyPasteHistoryManager.PlayerHistory playerHistory = this.playerHistory.FirstOrDefault((CopyPasteHistoryManager.PlayerHistory x) => x.SteamId == steamId);
			if (playerHistory == null)
			{
				playerHistory = new CopyPasteHistoryManager.PlayerHistory(steamId);
				this.playerHistory.Add(playerHistory);
			}
			return playerHistory;
		}

		// Token: 0x060089E3 RID: 35299 RVA: 0x003149A8 File Offset: 0x00312BA8
		public void AddToHistory(ulong steamId, List<global::BaseEntity> entities)
		{
			CopyPasteHistoryManager.PlayerHistory orCreateHistory = this.GetOrCreateHistory(steamId);
			int num = orCreateHistory.History.Count - orCreateHistory.CurrentIndex - 1;
			if (num > 0)
			{
				orCreateHistory.History.RemoveRange(orCreateHistory.CurrentIndex + 1, num);
			}
			orCreateHistory.History.Add(new PasteResult(entities));
			orCreateHistory.CurrentIndex = orCreateHistory.History.Count - 1;
		}

		// Token: 0x060089E4 RID: 35300 RVA: 0x00314A10 File Offset: 0x00312C10
		public PasteResult Undo(ulong steamId)
		{
			CopyPasteHistoryManager.PlayerHistory orCreateHistory = this.GetOrCreateHistory(steamId);
			if (orCreateHistory.CurrentIndex < 0)
			{
				return null;
			}
			orCreateHistory.CurrentIndex--;
			return orCreateHistory.History[orCreateHistory.CurrentIndex + 1];
		}

		// Token: 0x040084FE RID: 34046
		private List<CopyPasteHistoryManager.PlayerHistory> playerHistory = new List<CopyPasteHistoryManager.PlayerHistory>();

		// Token: 0x0200174F RID: 5967
		public class PlayerHistory
		{
			// Token: 0x060089E6 RID: 35302 RVA: 0x00314A68 File Offset: 0x00312C68
			public PlayerHistory(ulong steamId)
			{
				this.SteamId = steamId;
			}

			// Token: 0x040084FF RID: 34047
			public ulong SteamId;

			// Token: 0x04008500 RID: 34048
			public List<PasteResult> History = new List<PasteResult>();

			// Token: 0x04008501 RID: 34049
			public int CurrentIndex = -1;
		}
	}
}
