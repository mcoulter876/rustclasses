using System;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200088A RID: 2186
public class EnvSync : global::PointEntity
{
	// Token: 0x06004A21 RID: 18977 RVA: 0x001B078C File Offset: 0x001AE98C
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.UpdateNetwork), 5f, 5f);
	}

	// Token: 0x06004A22 RID: 18978 RVA: 0x001B07B0 File Offset: 0x001AE9B0
	private void UpdateNetwork()
	{
		if (global::NexusServer.Started && global::NexusServer.LastReset != null && TOD_Sky.Instance != null)
		{
			TOD_Time time = TOD_Sky.Instance.Components.Time;
			DateTimeOffset right = DateTimeOffset.FromUnixTimeSeconds(global::NexusServer.LastReset.Value);
			double totalMinutes = (DateTimeOffset.UtcNow - right).TotalMinutes;
			double num = (double)(ConVar.Nexus.timeOffset / 24f) + totalMinutes / (double)time.DayLengthInMinutes;
			if (time.UseTimeCurve)
			{
				double num2 = Math.Truncate(num);
				double num3 = (num - num2) * 24.0;
				float num4 = time.EvaulateTimeCurve((float)num3);
				num = num2 + (double)(num4 / 24f);
			}
			double value = num * 24.0;
			DateTime dateTime = right.Date.AddHours(value);
			TOD_Sky.Instance.Cycle.DateTime = dateTime;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06004A23 RID: 18979 RVA: 0x001B08B0 File Offset: 0x001AEAB0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.environment = Facepunch.Pool.Get<ProtoBuf.Environment>();
		if (TOD_Sky.Instance)
		{
			info.msg.environment.dateTime = TOD_Sky.Instance.Cycle.DateTime.ToBinary();
		}
		info.msg.environment.engineTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06004A24 RID: 18980 RVA: 0x001B091C File Offset: 0x001AEB1C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.environment == null)
		{
			return;
		}
		if (!TOD_Sky.Instance)
		{
			return;
		}
		if (base.isServer)
		{
			TOD_Sky.Instance.Cycle.DateTime = DateTime.FromBinary(info.msg.environment.dateTime);
		}
	}

	// Token: 0x0400369F RID: 13983
	private const float syncInterval = 5f;

	// Token: 0x040036A0 RID: 13984
	private const float syncIntervalInv = 0.2f;
}
