using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ConVar;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001B0 RID: 432
public class CopyPasteEntity : global::PointEntity
{
	// Token: 0x06001E7B RID: 7803 RVA: 0x000BD7E4 File Offset: 0x000BB9E4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CopyPasteEntity.OnRpcMessage", 0))
		{
			if (rpc == 2913956655U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Paste ");
				}
				using (TimeWarning.New("Paste", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Paste(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Paste", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E7C RID: 7804 RVA: 0x000BD918 File Offset: 0x000BBB18
	public static string MakeFilenameSafe(string input)
	{
		return Regex.Replace(input, "[^a-zA-Z0-9_\\-]", "");
	}

	// Token: 0x06001E7D RID: 7805 RVA: 0x000BD92C File Offset: 0x000BBB2C
	public static string GetClientPath(string fileName)
	{
		return Path.Combine("copypaste", global::CopyPasteEntity.MakeFilenameSafe(fileName) + ".data");
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x000BD948 File Offset: 0x000BBB48
	[global::BaseEntity.RPC_Server]
	public void Paste(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.IsAdmin)
		{
			return;
		}
		PasteRequest pasteRequest = rpc.read.Proto<PasteRequest>(null);
		CopyPasteEntityInfo pasteData = pasteRequest.pasteData;
		ConVar.CopyPaste.PasteOptions pasteOptions = new ConVar.CopyPaste.PasteOptions(pasteRequest);
		if (pasteOptions.HeightOffset.x == 0f)
		{
			pasteOptions.HeightOffset = pasteOptions.HeightOffset.WithZ(0f);
			List<global::BaseEntity> list = ConVar.CopyPaste.PasteEntities(pasteData, pasteOptions, rpc.player.userID);
			if (pasteOptions.Players)
			{
				foreach (global::BaseEntity baseEntity in list)
				{
					if (baseEntity is global::BasePlayer)
					{
						baseEntity.ForceUpdateTriggers(true, false, false);
					}
				}
			}
			rpc.player.ConsoleMessage(string.Format("Pasted {0} entities", list.Count));
			return;
		}
		int num = (int)pasteOptions.HeightOffset.x;
		int num2 = (int)pasteOptions.HeightOffset.z;
		Vector3 a = pasteOptions.PlayerRotation * Vector3.forward;
		Vector3 a2 = pasteOptions.HeightOffset.WithXZ(0f, 0f);
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			pasteOptions.HeightOffset = a2 + a * (float)num2 * (float)i;
			List<global::BaseEntity> list2 = ConVar.CopyPaste.PasteEntities(pasteData, pasteOptions, rpc.player.userID);
			if (pasteOptions.Players)
			{
				foreach (global::BaseEntity baseEntity2 in list2)
				{
					if (baseEntity2 is global::BasePlayer)
					{
						baseEntity2.ForceUpdateTriggers(true, false, false);
					}
				}
			}
			num3 += list2.Count;
		}
		rpc.player.ConsoleMessage(string.Format("Pasted {0} groups({1} entities)", num, num3));
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x000BDB50 File Offset: 0x000BBD50
	public void OnEnable()
	{
		if (base.isServer)
		{
			if (global::CopyPasteEntity.ServerInstance != null)
			{
				Debug.LogError("Major fuckup! CopyPasteEntity spawned twice, Contact Developers!");
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::CopyPasteEntity.ServerInstance = this;
		}
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x000BDB84 File Offset: 0x000BBD84
	public void OnDestroy()
	{
		if (base.isServer)
		{
			global::CopyPasteEntity.ServerInstance = null;
		}
	}

	// Token: 0x04000EDE RID: 3806
	public static global::CopyPasteEntity ServerInstance;

	// Token: 0x04000EDF RID: 3807
	public const string ClientDirectory = "copypaste";

	// Token: 0x04000EE0 RID: 3808
	public const string FileExtension = ".data";
}
