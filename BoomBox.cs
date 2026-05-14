using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Models;
using Newtonsoft.Json.Linq;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000798 RID: 1944
public class BoomBox : global::EntityComponent<global::BaseEntity>, global::INotifyLOD
{
	// Token: 0x06004557 RID: 17751 RVA: 0x0019C29C File Offset: 0x0019A49C
	[ServerVar]
	public static void ClearRadioByUser(ConsoleSystem.Arg arg)
	{
		ulong @uint = arg.GetUInt64(0, 0UL);
		int num = 0;
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::DeployableBoomBox deployableBoomBox = baseNetworkable as global::DeployableBoomBox;
			if (deployableBoomBox != null)
			{
				if (deployableBoomBox.ClearRadioByUserId(@uint))
				{
					num++;
				}
			}
			else
			{
				global::HeldBoomBox heldBoomBox = baseNetworkable as global::HeldBoomBox;
				if (heldBoomBox != null && heldBoomBox.ClearRadioByUserId(@uint))
				{
					num++;
				}
			}
		}
		arg.ReplyWith(string.Format("Stopped and cleared saved URL of {0} boom boxes", num));
	}

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06004558 RID: 17752 RVA: 0x0019C340 File Offset: 0x0019A540
	public global::BaseEntity BaseEntity
	{
		get
		{
			return base.baseEntity;
		}
	}

	// Token: 0x06004559 RID: 17753 RVA: 0x0019C348 File Offset: 0x0019A548
	public void ServerTogglePlay(global::BaseEntity.RPCMessage msg, bool bypassPower = false)
	{
		if (!this.IsPowered() && !bypassPower)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		bool flag = msg.read.ReadByte() == 1;
		if (Interface.CallHook("OnBoomboxToggle", this, msg.player, flag) != null)
		{
			return;
		}
		if (flag && player != null && player.IsConnected && !player.IsNpc && !player.IsBot)
		{
			global::DeployableBoomBox deployableBoomBox = base.baseEntity as global::DeployableBoomBox;
			if (deployableBoomBox != null)
			{
				global::BaseMission.MissionEventPayload payload = new global::BaseMission.MissionEventPayload
				{
					NetworkIdentifier = deployableBoomBox.net.ID,
					WorldPosition = base.transform.position,
					StringIdentifier = this.CurrentRadioIp
				};
				player.ProcessMissionEvent(global::BaseMission.MissionEventType.PLAY_BOOMBOX, payload, deployableBoomBox.IsStatic ? 1f : 0f);
			}
		}
		this.ServerTogglePlay(flag);
	}

	// Token: 0x0600455A RID: 17754 RVA: 0x0019C42C File Offset: 0x0019A62C
	public void DeductCondition()
	{
		Action<float> hurtCallback = this.HurtCallback;
		if (hurtCallback == null)
		{
			return;
		}
		hurtCallback(this.ConditionLossRate * ConVar.Decay.scale);
	}

	// Token: 0x0600455B RID: 17755 RVA: 0x0019C44C File Offset: 0x0019A64C
	public void ServerTogglePlay(bool play)
	{
		if (base.baseEntity == null)
		{
			return;
		}
		if (this.HasFlag(global::BaseEntity.Flags.On) == play)
		{
			return;
		}
		this.SetFlag(global::BaseEntity.Flags.On, play);
		global::IOEntity ioentity = base.baseEntity as global::IOEntity;
		if (ioentity != null)
		{
			ioentity.MarkDirtyForceUpdateOutputs();
		}
		if (play && !base.IsInvoking(new Action(this.DeductCondition)) && this.ConditionLossRate > 0f)
		{
			base.InvokeRepeating(new Action(this.DeductCondition), 1f, 1f);
			return;
		}
		if (base.IsInvoking(new Action(this.DeductCondition)))
		{
			base.CancelInvoke(new Action(this.DeductCondition));
		}
	}

	// Token: 0x0600455C RID: 17756 RVA: 0x0019C4F8 File Offset: 0x0019A6F8
	public void OnCassetteInserted(global::Cassette c)
	{
		if (base.baseEntity == null)
		{
			return;
		}
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteInserted"), c.net.ID);
		this.ServerTogglePlay(false);
		this.SetFlag(global::BaseEntity.Flags.Reserved1, true);
		base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600455D RID: 17757 RVA: 0x0019C554 File Offset: 0x0019A754
	public void OnCassetteRemoved(global::Cassette c)
	{
		if (base.baseEntity == null)
		{
			return;
		}
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteRemoved"));
		this.ServerTogglePlay(false);
		this.SetFlag(global::BaseEntity.Flags.Reserved1, false);
	}

	// Token: 0x0600455E RID: 17758 RVA: 0x0019C590 File Offset: 0x0019A790
	public bool IsPowered()
	{
		return !(base.baseEntity == null) && (base.baseEntity.HasFlag(global::BaseEntity.Flags.Reserved8) || base.baseEntity is global::HeldBoomBox);
	}

	// Token: 0x0600455F RID: 17759 RVA: 0x0019C5C4 File Offset: 0x0019A7C4
	public bool IsOn()
	{
		return !(base.baseEntity == null) && base.baseEntity.IsOn();
	}

	// Token: 0x06004560 RID: 17760 RVA: 0x0019C5E4 File Offset: 0x0019A7E4
	public bool HasFlag(global::BaseEntity.Flags f)
	{
		return !(base.baseEntity == null) && base.baseEntity.HasFlag(f);
	}

	// Token: 0x06004561 RID: 17761 RVA: 0x0019C604 File Offset: 0x0019A804
	public void SetFlag(global::BaseEntity.Flags f, bool state)
	{
		if (base.baseEntity != null)
		{
			base.baseEntity.SetFlag(f, state, false, true);
		}
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x06004562 RID: 17762 RVA: 0x0019C624 File Offset: 0x0019A824
	private bool isClient
	{
		get
		{
			return base.baseEntity != null && base.baseEntity.isClient;
		}
	}

	// Token: 0x06004563 RID: 17763 RVA: 0x0019C644 File Offset: 0x0019A844
	public static void LoadStations()
	{
		if (global::BoomBox.ValidStations != null)
		{
			return;
		}
		global::BoomBox.ValidStations = (global::BoomBox.GetStationData() ?? new Dictionary<string, string>());
		global::BoomBox.ParseServerUrlList();
	}

	// Token: 0x06004564 RID: 17764 RVA: 0x0019C668 File Offset: 0x0019A868
	public static Dictionary<string, string> GetStationData()
	{
		Facepunch.Models.Manifest manifest = Facepunch.Application.Manifest;
		JObject jobject = (manifest != null) ? manifest.Metadata : null;
		JArray jarray = ((jobject != null) ? jobject["RadioStations"] : null) as JArray;
		if (jarray != null && jarray.Count > 0)
		{
			string[] array = new string[2];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in jarray.Values<string>())
			{
				array = text.Split(',', StringSplitOptions.None);
				if (!dictionary.ContainsKey(array[0]) && !array[1].Contains("facepunch"))
				{
					dictionary.Add(array[0], array[1]);
				}
			}
			return dictionary;
		}
		return null;
	}

	// Token: 0x06004565 RID: 17765 RVA: 0x0019C720 File Offset: 0x0019A920
	public static bool IsStationValid(string url)
	{
		global::BoomBox.ParseServerUrlList();
		object obj = Interface.CallHook("OnBoomboxStationValidate", url);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::ShoutcastStreamer.CheckBuiltInRadios();
		return (global::BoomBox.ValidStations != null && global::BoomBox.ValidStations.ContainsValue(url)) || (global::BoomBox.ServerValidStations != null && global::BoomBox.ServerValidStations.ContainsValue(url)) || (global::ShoutcastStreamer.ParsedLocalRadioList != null && global::ShoutcastStreamer.ParsedLocalRadioList.ContainsValue(url));
	}

	// Token: 0x06004566 RID: 17766 RVA: 0x0019C794 File Offset: 0x0019A994
	public static void ParseServerUrlList()
	{
		if (global::BoomBox.ServerValidStations == null)
		{
			global::BoomBox.ServerValidStations = new Dictionary<string, string>();
		}
		if (global::BoomBox.lastParsedServerList == global::BoomBox.ServerUrlList)
		{
			return;
		}
		global::BoomBox.ServerValidStations.Clear();
		if (!string.IsNullOrEmpty(global::BoomBox.ServerUrlList))
		{
			string[] array = global::BoomBox.ServerUrlList.Split(',', StringSplitOptions.None);
			if (array.Length % 2 != 0)
			{
				Debug.Log("Invalid number of stations in BoomBox.ServerUrlList, ensure you always have a name and a url");
				return;
			}
			for (int i = 0; i < array.Length; i += 2)
			{
				if (global::BoomBox.ServerValidStations.ContainsKey(array[i]))
				{
					Debug.Log("Duplicate station name detected in BoomBox.ServerUrlList, all station names must be unique: " + array[i]);
				}
				else
				{
					global::BoomBox.ServerValidStations.Add(array[i], array[i + 1]);
				}
			}
		}
		global::BoomBox.lastParsedServerList = global::BoomBox.ServerUrlList;
	}

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x06004567 RID: 17767 RVA: 0x0019C848 File Offset: 0x0019AA48
	// (set) Token: 0x06004568 RID: 17768 RVA: 0x0019C850 File Offset: 0x0019AA50
	public string CurrentRadioIp { get; set; } = "rustradio.facepunch.com";

	// Token: 0x06004569 RID: 17769 RVA: 0x0019C85C File Offset: 0x0019AA5C
	public void Server_UpdateRadioIP(global::BaseEntity.RPCMessage msg)
	{
		string text = msg.read.String(256, false);
		if (Interface.CallHook("OnBoomboxStationUpdate", this, text, msg.player) != null)
		{
			return;
		}
		if (global::BoomBox.IsStationValid(text))
		{
			if (msg.player != null)
			{
				ulong assignedRadioBy = msg.player.userID.Get();
				this.AssignedRadioBy = assignedRadioBy;
			}
			this.CurrentRadioIp = text;
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("OnRadioIPChanged"), this.CurrentRadioIp);
			Interface.CallHook("OnBoomboxStationUpdated", this, text, msg.player);
			if (this.IsOn())
			{
				this.ServerTogglePlay(false);
			}
		}
	}

	// Token: 0x0600456A RID: 17770 RVA: 0x0019C904 File Offset: 0x0019AB04
	public void Save(global::BaseNetworkable.SaveInfo info)
	{
		if (info.msg.boomBox == null)
		{
			info.msg.boomBox = Facepunch.Pool.Get<ProtoBuf.BoomBox>();
		}
		info.msg.boomBox.radioIp = this.CurrentRadioIp;
		info.msg.boomBox.assignedRadioBy = this.AssignedRadioBy;
	}

	// Token: 0x0600456B RID: 17771 RVA: 0x0019C95C File Offset: 0x0019AB5C
	public bool ClearRadioByUserId(ulong id)
	{
		if (this.AssignedRadioBy == id)
		{
			this.CurrentRadioIp = string.Empty;
			this.AssignedRadioBy = 0UL;
			if (this.HasFlag(global::BaseEntity.Flags.On))
			{
				this.ServerTogglePlay(false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600456C RID: 17772 RVA: 0x0019C990 File Offset: 0x0019AB90
	public void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.boomBox != null)
		{
			this.CurrentRadioIp = info.msg.boomBox.radioIp;
			this.AssignedRadioBy = info.msg.boomBox.assignedRadioBy;
		}
	}

	// Token: 0x04003279 RID: 12921
	public AudioSource SoundSource;

	// Token: 0x0400327A RID: 12922
	public float ConditionLossRate = 0.25f;

	// Token: 0x0400327B RID: 12923
	public global::ItemDefinition[] ValidCassettes;

	// Token: 0x0400327C RID: 12924
	public global::SoundDefinition PlaySfx;

	// Token: 0x0400327D RID: 12925
	public global::SoundDefinition StopSfx;

	// Token: 0x0400327E RID: 12926
	public const global::BaseEntity.Flags HasCassette = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400327F RID: 12927
	[ServerVar(Saved = true)]
	public static int BacktrackLength = 30;

	// Token: 0x04003280 RID: 12928
	public Action<float> HurtCallback;

	// Token: 0x04003281 RID: 12929
	public static Dictionary<string, string> ValidStations;

	// Token: 0x04003282 RID: 12930
	public static Dictionary<string, string> ServerValidStations;

	// Token: 0x04003283 RID: 12931
	[ReplicatedVar(Saved = true, Help = "A list of radio stations that are valid on this server. Format: NAME,URL,NAME,URL,etc", ShowInAdminUI = true)]
	public static string ServerUrlList = string.Empty;

	// Token: 0x04003284 RID: 12932
	public static string lastParsedServerList;

	// Token: 0x04003285 RID: 12933
	public global::ShoutcastStreamer ShoutcastStreamer;

	// Token: 0x04003286 RID: 12934
	public global::GameObjectRef RadioIpDialog;

	// Token: 0x04003288 RID: 12936
	public ulong AssignedRadioBy;
}
