using System;
using ProtoBuf.Nexus;
using UnityEngine;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017EA RID: 6122
	public class ClanChatBatchHandler : BaseNexusRequestHandler<ClanChatBatchRequest>
	{
		// Token: 0x06008E76 RID: 36470 RVA: 0x0032A06C File Offset: 0x0032826C
		protected override void Handle()
		{
			global::NexusClanBackend nexusClanBackend = global::ClanManager.ServerInstance.Backend as global::NexusClanBackend;
			if (nexusClanBackend == null)
			{
				Debug.LogError("Received a clan chat batch but this server isn't using the nexus clan backend!");
				return;
			}
			nexusClanBackend.HandleClanChatBatch(base.Request);
		}
	}
}
