using System;
using System.Collections.Generic;
using System.Text;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000F9F RID: 3999
public static class ServerSubscriptions
{
	// Token: 0x060068FD RID: 26877 RVA: 0x00263C8C File Offset: 0x00261E8C
	public static void StartSubscribeFeed()
	{
		InvokeHandler.InvokeRepeating(Rust.Global.Runner, new Action(global::ServerSubscriptions.SendPlayerPositions), 0f, 0.2f);
		InvokeHandler.InvokeRepeating(Rust.Global.Runner, new Action(global::ServerSubscriptions.SendFoundations), 0f, 5f);
	}

	// Token: 0x060068FE RID: 26878 RVA: 0x00263CDC File Offset: 0x00261EDC
	public static void StopSubscribeFeed()
	{
		InvokeHandler.CancelInvoke(Rust.Global.Runner, new Action(global::ServerSubscriptions.SendPlayerPositions));
		InvokeHandler.CancelInvoke(Rust.Global.Runner, new Action(global::ServerSubscriptions.SendFoundations));
	}

	// Token: 0x060068FF RID: 26879 RVA: 0x00263D0C File Offset: 0x00261F0C
	private static void SendFoundations()
	{
		if (!Rust.Application.isServerStarted)
		{
			return;
		}
		if (!Facepunch.RCon.HasSubscribers)
		{
			return;
		}
		ListDictionary<uint, global::BuildingManager.Building> buildingDictionary = global::BuildingManager.server.buildingDictionary;
		StringBuilder stringBuilder = Facepunch.Pool.Get<StringBuilder>();
		foreach (KeyValuePair<uint, global::BuildingManager.Building> keyValuePair in buildingDictionary)
		{
			foreach (global::BuildingBlock buildingBlock in keyValuePair.Value.buildingBlocks)
			{
				if (buildingBlock.name.Contains("foundation") && !buildingBlock.name.Contains("foundation.steps"))
				{
					Vector3 vector;
					Quaternion quaternion;
					buildingBlock.gameObject.transform.GetPositionAndRotation(out vector, out quaternion);
					stringBuilder.AppendJoin(',', new object[]
					{
						global::ServerSubscriptions.FoundationGrade.Get(buildingBlock.grade.ToString()),
						global::ServerSubscriptions.FoundationType.Get(buildingBlock.name),
						vector.x.ToString("0.00"),
						vector.y.ToString("0.00"),
						vector.z.ToString("0.00"),
						quaternion.eulerAngles.y.ToString("0.0"),
						buildingBlock.bounds.size.x
					});
					stringBuilder.Append("\n");
				}
			}
		}
		try
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			Facepunch.RCon.SendMessageToSubscribers(stringBuilder.ToString(), -64002);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		Facepunch.Pool.FreeUnmanaged(ref stringBuilder);
	}

	// Token: 0x06006900 RID: 26880 RVA: 0x00263F28 File Offset: 0x00262128
	private static void SendPlayerPositions()
	{
		if (!Rust.Application.isServerStarted)
		{
			return;
		}
		if (!Facepunch.RCon.HasSubscribers)
		{
			return;
		}
		try
		{
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = false;
				ConVar.Server.GetPlayerListPosTable(textTable);
				Facepunch.RCon.SendMessageToSubscribers(textTable.ToJson(true), -64001);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x040058E4 RID: 22756
	private static readonly Memoized<string, string> FoundationGrade = new Memoized<string, string>((string s) => s.Replace("Block", "").ToLower());

	// Token: 0x040058E5 RID: 22757
	private static readonly Memoized<string, string> FoundationType = new Memoized<string, string>(delegate(string s)
	{
		if (!s.Contains("foundation.triangle"))
		{
			return "s";
		}
		return "t";
	});
}
