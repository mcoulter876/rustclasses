using System;
using ProtoBuf;

namespace CompanionServer
{
	// Token: 0x020013DC RID: 5084
	public interface IConnection
	{
		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060074BD RID: 29885
		long ConnectionId { get; }

		// Token: 0x060074BE RID: 29886
		void Send(AppResponse response);

		// Token: 0x060074BF RID: 29887
		void Subscribe(CompanionServer.PlayerTarget target);

		// Token: 0x060074C0 RID: 29888
		void Subscribe(EntityTarget target);

		// Token: 0x060074C1 RID: 29889
		void Subscribe(ClanTarget target);

		// Token: 0x060074C2 RID: 29890
		void Unsubscribe(ClanTarget target);

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060074C3 RID: 29891
		global::IRemoteControllable CurrentCamera { get; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060074C4 RID: 29892
		bool IsControllingCamera { get; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060074C5 RID: 29893
		ulong ControllingSteamId { get; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060074C6 RID: 29894
		// (set) Token: 0x060074C7 RID: 29895
		global::InputState InputState { get; set; }

		// Token: 0x060074C8 RID: 29896
		bool BeginViewing(global::IRemoteControllable camera);

		// Token: 0x060074C9 RID: 29897
		void EndViewing();
	}
}
