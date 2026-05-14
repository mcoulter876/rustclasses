using System;

// Token: 0x02000890 RID: 2192
public interface IReceivePlayerTickListener
{
	// Token: 0x06004A4A RID: 19018
	void OnReceivePlayerTick(global::BasePlayer player, PlayerTick msg);

	// Token: 0x06004A4B RID: 19019
	bool ShouldRemoveOnPlayerDeath();
}
