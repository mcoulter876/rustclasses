using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006B6 RID: 1718
public class CinematicEntity : global::BaseEntity
{
	// Token: 0x0600421A RID: 16922 RVA: 0x0018E88C File Offset: 0x0018CA8C
	public override void ServerInit()
	{
		base.ServerInit();
		if (!global::CinematicEntity.serverList.Contains(this))
		{
			global::CinematicEntity.serverList.Add(this);
		}
	}

	// Token: 0x0600421B RID: 16923 RVA: 0x0018E8AC File Offset: 0x0018CAAC
	[ServerVar(Help = "Hides cinematic entities by group (0= none, 1= lights, 2= BGs, 3= props, 4= misc)")]
	public static void HideObjects(ConsoleSystem.Arg args)
	{
		global::CinematicEntity.HideObjectShared(args, global::CinematicEntity.serverList);
	}

	// Token: 0x0600421C RID: 16924 RVA: 0x0018E8BC File Offset: 0x0018CABC
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer && global::CinematicEntity.serverList.Contains(this))
		{
			global::CinematicEntity.serverList.Remove(this);
		}
	}

	// Token: 0x0600421D RID: 16925 RVA: 0x0018E8E8 File Offset: 0x0018CAE8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool state = !base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.HasFlag(global::BaseEntity.Flags.Reserved2) && !base.HasFlag(global::BaseEntity.Flags.Reserved3) && !base.HasFlag(global::BaseEntity.Flags.Reserved4);
		this.ToggleObjects(state);
	}

	// Token: 0x0600421E RID: 16926 RVA: 0x0018E940 File Offset: 0x0018CB40
	private void ToggleObjects(bool state)
	{
		for (int i = 0; i < this.DisableObjects.Count; i++)
		{
			ref global::CinematicEntity.DisableGroup ptr = this.DisableObjects[i];
			bool active = state;
			if (!state)
			{
				int f = 1 << 7 + i;
				active = !base.HasFlag((global::BaseEntity.Flags)f);
			}
			GameObject[] gameObjects = ptr.gameObjects;
			for (int j = 0; j < gameObjects.Length; j++)
			{
				gameObjects[j].SetActive(active);
			}
		}
	}

	// Token: 0x0600421F RID: 16927 RVA: 0x0018E9AC File Offset: 0x0018CBAC
	public static void HideObjectShared(ConsoleSystem.Arg args, List<global::CinematicEntity> entList)
	{
		if (args.GetString(0, "") == "")
		{
			return;
		}
		List<int> list = new List<int>();
		if (args.GetInt(0, 0) != 0)
		{
			int num = 0;
			while (num < 4 && !(args.GetString(num, "") == ""))
			{
				int @int = args.GetInt(num, 0);
				if (@int == 0)
				{
					break;
				}
				list.Add(@int - 1);
				num++;
			}
		}
		foreach (global::CinematicEntity cinematicEntity in entList)
		{
			for (int i = 0; i < 4; i++)
			{
				int f = 1 << 7 + i;
				cinematicEntity.SetFlag((global::BaseEntity.Flags)f, list.Contains(i), false, true);
			}
		}
	}

	// Token: 0x04002F2D RID: 12077
	private const global::BaseEntity.Flags HideMesh = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04002F2E RID: 12078
	private const global::BaseEntity.Flags HideMesh2 = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04002F2F RID: 12079
	private const global::BaseEntity.Flags HideMesh3 = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04002F30 RID: 12080
	private const global::BaseEntity.Flags HideMesh4 = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04002F31 RID: 12081
	public List<global::CinematicEntity.DisableGroup> DisableObjects;

	// Token: 0x04002F32 RID: 12082
	private static List<global::CinematicEntity> serverList = new List<global::CinematicEntity>();

	// Token: 0x020006B7 RID: 1719
	[Serializable]
	public struct DisableGroup
	{
		// Token: 0x04002F33 RID: 12083
		public GameObject[] gameObjects;
	}
}
