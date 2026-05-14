using System;
using Facepunch.Math;
using Network;
using Network.Visibility;
using UnityEngine;

// Token: 0x02000709 RID: 1801
public static class EffectNetwork
{
	// Token: 0x06004365 RID: 17253 RVA: 0x00194F08 File Offset: 0x00193108
	public static void Send(global::Effect effect)
	{
		if (Net.sv == null)
		{
			return;
		}
		if (!Net.sv.IsConnected())
		{
			return;
		}
		using (TimeWarning.New("EffectNetwork.Send", 0))
		{
			if (!string.IsNullOrEmpty(effect.pooledString))
			{
				effect.pooledstringid = global::StringPool.Get(effect.pooledString);
			}
			if (effect.pooledstringid == 0U)
			{
				Debug.Log("String ID is 0 - unknown effect " + effect.pooledString);
			}
			else
			{
				if (effect.broadcast)
				{
					NetWrite netWrite = Net.sv.StartWrite();
					netWrite.PacketID(Message.Type.Effect);
					effect.WriteToStream(netWrite, false, 2097152);
					netWrite.Send(new SendInfo(global::BaseNetworkable.GlobalNetworkGroup.subscribers));
				}
				else if (effect.targets != null)
				{
					NetWrite netWrite2 = Net.sv.StartWrite();
					netWrite2.PacketID(Message.Type.Effect);
					effect.WriteToStream(netWrite2, false, 2097152);
					netWrite2.Send(new SendInfo(effect.targets));
				}
				else
				{
					Group group;
					if (effect.entity.IsValid)
					{
						global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(effect.entity) as global::BaseEntity;
						if (!baseEntity.IsValid())
						{
							return;
						}
						group = baseEntity.net.group;
					}
					else
					{
						group = Net.sv.visibility.GetGroup(effect.worldPos);
					}
					if (group == null)
					{
						return;
					}
					NetWrite netWrite3 = Net.sv.StartWrite();
					netWrite3.PacketID(Message.Type.Effect);
					effect.WriteToStream(netWrite3, false, 2097152);
					netWrite3.Send(new SendInfo(group.subscribers));
				}
				if (PacketProfiler.shouldCaptureDetailedProfiling)
				{
					global::BaseEntity baseEntity2 = global::BaseNetworkable.serverEntities.Find(effect.entity) as global::BaseEntity;
					PacketProfiler.LogDetailedOutbound(Message.Type.Effect, effect.entity, (baseEntity2 != null) ? baseEntity2.PrefabName : null, -1, null, Epoch.Current, true, "");
				}
			}
		}
	}

	// Token: 0x06004366 RID: 17254 RVA: 0x00195100 File Offset: 0x00193300
	public static void Send(global::Effect effect, Connection target)
	{
		effect.pooledstringid = global::StringPool.Get(effect.pooledString);
		if (effect.pooledstringid == 0U)
		{
			Debug.LogWarning("EffectNetwork.Send - unpooled effect name: " + effect.pooledString);
			return;
		}
		NetWrite netWrite = Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.Effect);
		effect.WriteToStream(netWrite, false, 2097152);
		netWrite.Send(new SendInfo(target));
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(effect.entity) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.Effect, effect.entity, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
	}
}
