using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Nexus.Models;
using ProtoBuf;
using ProtoBuf.Nexus;
using Rust.UI;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class NexusDockTerminal : global::BaseEntity
{
	// Token: 0x060000FD RID: 253 RVA: 0x00005864 File Offset: 0x00003A64
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			base.InvokeRandomized(new Action(this.UpdateFerrySchedule), 0f, 10f, 5f);
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00005898 File Offset: 0x00003A98
	public override void AdminKill()
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Debugging))
		{
			Debug.LogWarning("Prevented killing NexusDock, set debugging flag to override");
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x000058B0 File Offset: 0x00003AB0
	private void UpdateFerrySchedule()
	{
		if (this._scheduleEntries == null)
		{
			this._scheduleEntries = Pool.Get<List<ProtoBuf.NexusDockTerminal.ScheduleEntry>>();
		}
		foreach (ProtoBuf.NexusDockTerminal.ScheduleEntry scheduleEntry in this._scheduleEntries)
		{
			Pool.Free<ProtoBuf.NexusDockTerminal.ScheduleEntry>(ref scheduleEntry);
		}
		this._scheduleEntries.Clear();
		List<ValueTuple<string, float?>> list = Pool.Get<List<ValueTuple<string, float?>>>();
		this.CalculateFerryEstimates(list);
		foreach (ValueTuple<string, float?> valueTuple in list)
		{
			NexusZoneDetails nexusZoneDetails = global::NexusServer.FindZone(valueTuple.Item1);
			if (nexusZoneDetails != null)
			{
				ProtoBuf.NexusDockTerminal.ScheduleEntry scheduleEntry2 = Pool.Get<ProtoBuf.NexusDockTerminal.ScheduleEntry>();
				scheduleEntry2.nextZoneId = nexusZoneDetails.Id;
				scheduleEntry2.estimate = (int)Mathf.Round(valueTuple.Item2 ?? -1f);
				this._scheduleEntries.Add(scheduleEntry2);
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000059D0 File Offset: 0x00003BD0
	private void CalculateFerryEstimates([TupleElementNames(new string[]
	{
		"NextZone",
		"Estimate"
	})] List<ValueTuple<string, float?>> estimates)
	{
		if (estimates == null)
		{
			throw new ArgumentNullException("estimates");
		}
		estimates.Clear();
		global::NexusDockTerminal.SeenFerries.Clear();
		global::NexusDock instance = SingletonComponent<global::NexusDock>.Instance;
		if (instance == null || !global::NexusServer.Started || global::NexusServer.Zones == null)
		{
			return;
		}
		instance.CleanupQueuedFerries();
		float num = 0f;
		if (instance.CurrentFerry != null && !instance.CurrentFerry.IsRetiring)
		{
			estimates.Add(new ValueTuple<string, float?>(instance.CurrentFerry.NextZone, new float?(num)));
			global::NexusDockTerminal.SeenFerries.Add(instance.CurrentFerry.OwnerZone);
		}
		foreach (global::NexusFerry nexusFerry in instance.QueuedFerries)
		{
			if (!(nexusFerry == null) && !nexusFerry.IsRetiring)
			{
				estimates.Add(new ValueTuple<string, float?>(nexusFerry.NextZone, new float?(num)));
				num += instance.WaitTime;
				global::NexusDockTerminal.SeenFerries.Add(nexusFerry.OwnerZone);
			}
		}
		string zoneKey = global::NexusServer.ZoneKey;
		foreach (NexusZoneDetails nexusZoneDetails in global::NexusServer.Zones)
		{
			VariableData variableData;
			global::NexusDockTerminal.<>c__DisplayClass10_0 CS$<>8__locals1;
			if (!global::NexusDockTerminal.SeenFerries.Contains(nexusZoneDetails.Key) && nexusZoneDetails.Variables.TryGetValue("ferry", out variableData) && variableData.Type == VariableType.String && !string.IsNullOrWhiteSpace(variableData.Value) && variableData.Value.Contains(zoneKey, StringComparison.InvariantCultureIgnoreCase) && global::NexusUtil.TryParseFerrySchedule(nexusZoneDetails.Key, variableData.Value, out CS$<>8__locals1.schedule))
			{
				int num2 = CS$<>8__locals1.schedule.FindIndex(zoneKey, StringComparer.InvariantCultureIgnoreCase);
				if (num2 >= 0)
				{
					string item = (num2 < CS$<>8__locals1.schedule.Length - 1) ? CS$<>8__locals1.schedule[num2 + 1] : CS$<>8__locals1.schedule[0];
					string search;
					FerryStatus ferryStatus;
					if (!global::NexusServer.TryGetFerryStatus(nexusZoneDetails.Key, out search, out ferryStatus))
					{
						estimates.Add(new ValueTuple<string, float?>(item, null));
						global::NexusDockTerminal.SeenFerries.Add(nexusZoneDetails.Key);
					}
					else
					{
						int num3 = CS$<>8__locals1.schedule.FindIndex(search, StringComparer.InvariantCultureIgnoreCase);
						if (num3 < 0)
						{
							estimates.Add(new ValueTuple<string, float?>(item, null));
							global::NexusDockTerminal.SeenFerries.Add(nexusZoneDetails.Key);
						}
						else
						{
							float num4 = 0f;
							CS$<>8__locals1.idx = num3;
							global::NexusFerry.State state = (global::NexusFerry.State)ferryStatus.state;
							if (CS$<>8__locals1.idx == num3)
							{
								if (state == global::NexusFerry.State.SailingIn)
								{
									num4 += num + this.TravelTime;
								}
								else if (state <= global::NexusFerry.State.Waiting)
								{
									num4 += num;
								}
								else
								{
									num4 += instance.WaitTime + this.TravelTime;
									global::NexusDockTerminal.<CalculateFerryEstimates>g__NextIdx|10_1(ref CS$<>8__locals1);
								}
							}
							else
							{
								if (state <= global::NexusFerry.State.Stopping)
								{
									num4 += this.TravelTime;
								}
								if (state <= global::NexusFerry.State.Waiting)
								{
									num4 += instance.WaitTime;
								}
								if (state <= global::NexusFerry.State.SailingOut)
								{
									num4 += this.TravelTime;
								}
							}
							while (CS$<>8__locals1.idx != num2)
							{
								num4 += this.TravelTime + instance.WaitTime + this.TravelTime;
								global::NexusDockTerminal.<CalculateFerryEstimates>g__NextIdx|10_1(ref CS$<>8__locals1);
							}
							estimates.Add(new ValueTuple<string, float?>(item, new float?(num4)));
							global::NexusDockTerminal.SeenFerries.Add(nexusZoneDetails.Key);
						}
					}
				}
			}
		}
		global::NexusDockTerminal.SeenFerries.Clear();
		estimates.Sort(delegate([TupleElementNames(new string[]
		{
			"NextZone",
			"Estimate"
		})] ValueTuple<string, float?> a, [TupleElementNames(new string[]
		{
			"NextZone",
			"Estimate"
		})] ValueTuple<string, float?> b)
		{
			int num5 = StringComparer.InvariantCultureIgnoreCase.Compare(a.Item1, b.Item1);
			if (num5 != 0)
			{
				return num5;
			}
			if (a.Item2 == null && b.Item2 == null)
			{
				return 0;
			}
			if (a.Item2 == null)
			{
				return 1;
			}
			if (b.Item2 == null)
			{
				return -1;
			}
			return a.Item2.Value.CompareTo(b.Item2.Value);
		});
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00005D8C File Offset: 0x00003F8C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.nexusDockTerminal = Pool.Get<ProtoBuf.NexusDockTerminal>();
		info.msg.nexusDockTerminal.schedule = Pool.Get<List<ProtoBuf.NexusDockTerminal.ScheduleEntry>>();
		if (this._scheduleEntries != null)
		{
			foreach (ProtoBuf.NexusDockTerminal.ScheduleEntry scheduleEntry in this._scheduleEntries)
			{
				info.msg.nexusDockTerminal.schedule.Add(scheduleEntry.Copy());
			}
		}
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00005E28 File Offset: 0x00004028
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		ProtoBuf.NexusDockTerminal nexusDockTerminal = info.msg.nexusDockTerminal;
		if (((nexusDockTerminal != null) ? nexusDockTerminal.schedule : null) != null)
		{
			if (this._scheduleEntries != null)
			{
				foreach (ProtoBuf.NexusDockTerminal.ScheduleEntry scheduleEntry in this._scheduleEntries)
				{
					Pool.Free<ProtoBuf.NexusDockTerminal.ScheduleEntry>(ref scheduleEntry);
				}
				Pool.Free<ProtoBuf.NexusDockTerminal.ScheduleEntry>(ref this._scheduleEntries, false);
			}
			this._scheduleEntries = info.msg.nexusDockTerminal.schedule;
			info.msg.nexusDockTerminal.schedule = null;
		}
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00005F44 File Offset: 0x00004144
	[CompilerGenerated]
	internal static void <CalculateFerryEstimates>g__NextIdx|10_1(ref global::NexusDockTerminal.<>c__DisplayClass10_0 A_0)
	{
		int idx = A_0.idx;
		A_0.idx = idx + 1;
		if (A_0.idx >= A_0.schedule.Length)
		{
			A_0.idx = 0;
		}
	}

	// Token: 0x040000CB RID: 203
	public static readonly Translate.Phrase ScheduleSoonPhrase = new Translate.Phrase("nexus.dock.schedule.soon", "{0} - Now");

	// Token: 0x040000CC RID: 204
	public static readonly Translate.Phrase ScheduleMinutesPhrase = new Translate.Phrase("nexus.dock.schedule.minutes", "{0} - {1} min");

	// Token: 0x040000CD RID: 205
	public static readonly Translate.Phrase ScheduleUnknownPhrase = new Translate.Phrase("nexus.dock.schedule.unknown", "{0} - Unknown");

	// Token: 0x040000CE RID: 206
	public float TravelTime = 90f;

	// Token: 0x040000CF RID: 207
	public RustText[] ScheduleLabels;

	// Token: 0x040000D0 RID: 208
	private List<ProtoBuf.NexusDockTerminal.ScheduleEntry> _scheduleEntries;

	// Token: 0x040000D1 RID: 209
	private static readonly HashSet<string> SeenFerries = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);
}
