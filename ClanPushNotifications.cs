using System;
using System.Runtime.CompilerServices;

// Token: 0x02000A63 RID: 2659
public static class ClanPushNotifications
{
	// Token: 0x060053E8 RID: 21480 RVA: 0x001E052C File Offset: 0x001DE72C
	public static void SendClanAnnouncement(IClan clan, long previousTimestamp, ulong ignorePlayer)
	{
		global::ClanPushNotifications.<SendClanAnnouncement>d__0 <SendClanAnnouncement>d__;
		<SendClanAnnouncement>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<SendClanAnnouncement>d__.clan = clan;
		<SendClanAnnouncement>d__.previousTimestamp = previousTimestamp;
		<SendClanAnnouncement>d__.ignorePlayer = ignorePlayer;
		<SendClanAnnouncement>d__.<>1__state = -1;
		<SendClanAnnouncement>d__.<>t__builder.Start<global::ClanPushNotifications.<SendClanAnnouncement>d__0>(ref <SendClanAnnouncement>d__);
	}
}
