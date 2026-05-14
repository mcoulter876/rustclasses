using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf.Nexus;

// Token: 0x02000F5B RID: 3931
public class NexusClanChatCollector
{
	// Token: 0x06006762 RID: 26466 RVA: 0x00256DFC File Offset: 0x00254FFC
	public NexusClanChatCollector(IClanChangeSink external)
	{
		if (external == null)
		{
			throw new ArgumentNullException("external");
		}
		this._external = external;
		this._messagesBuffer = new List<ClanChatBatchRequest.Message>();
	}

	// Token: 0x06006763 RID: 26467 RVA: 0x00256E28 File Offset: 0x00255028
	public void TakeMessages(List<ClanChatBatchRequest.Message> messages)
	{
		foreach (ClanChatBatchRequest.Message item in this._messagesBuffer)
		{
			messages.Add(item);
		}
		this._messagesBuffer.Clear();
	}

	// Token: 0x06006764 RID: 26468 RVA: 0x00256E88 File Offset: 0x00255088
	public void OnClanChatMessage(long clanId, ClanChatEntry entry)
	{
		ClanChatBatchRequest.Message message = Pool.Get<ClanChatBatchRequest.Message>();
		message.clanId = clanId;
		message.userId = entry.SteamId;
		message.name = entry.Name;
		message.text = entry.Message;
		message.timestamp = entry.Time;
		this._messagesBuffer.Add(message);
		this._external.ClanChatMessage(clanId, entry);
	}

	// Token: 0x0400577E RID: 22398
	private readonly IClanChangeSink _external;

	// Token: 0x0400577F RID: 22399
	private readonly List<ClanChatBatchRequest.Message> _messagesBuffer;
}
