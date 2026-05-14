using System;
using UnityEngine;

// Token: 0x020005F6 RID: 1526
public class Socket_Base : global::PrefabAttribute
{
	// Token: 0x06003FE3 RID: 16355 RVA: 0x00182644 File Offset: 0x00180844
	public Socket_Base()
	{
		this.cachedType = base.GetType();
	}

	// Token: 0x06003FE4 RID: 16356 RVA: 0x001826A0 File Offset: 0x001808A0
	public Vector3 GetSelectPivot(Vector3 position, Quaternion rotation)
	{
		return position + rotation * this.worldPosition;
	}

	// Token: 0x06003FE5 RID: 16357 RVA: 0x001826B4 File Offset: 0x001808B4
	public virtual OBB GetSelectBounds(Vector3 position, Quaternion rotation)
	{
		return new OBB(position + rotation * this.worldPosition, Vector3.one, rotation * this.worldRotation, new Bounds(this.selectCenter, this.selectSize));
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x001826F0 File Offset: 0x001808F0
	protected override Type GetIndexedType()
	{
		return typeof(global::Socket_Base);
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x001826FC File Offset: 0x001808FC
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.position = base.transform.position;
		this.rotation = base.transform.rotation;
		this.socketMods = base.GetComponentsInChildren<global::SocketMod>(true);
		global::SocketMod[] array = this.socketMods;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].baseSocket = this;
		}
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x00182764 File Offset: 0x00180964
	public virtual bool TestTarget(global::Construction.Target target)
	{
		return target.socket != null;
	}

	// Token: 0x06003FE9 RID: 16361 RVA: 0x00182774 File Offset: 0x00180974
	public virtual bool IsCompatible(global::Socket_Base socket)
	{
		return !(socket == null) && (socket.male || this.male) && (socket.female || this.female) && socket.cachedType == this.cachedType;
	}

	// Token: 0x06003FEA RID: 16362 RVA: 0x001827C4 File Offset: 0x001809C4
	public virtual bool CanConnect(Vector3 position, Quaternion rotation, global::Socket_Base socket, Vector3 socketPosition, Quaternion socketRotation)
	{
		return this.IsCompatible(socket);
	}

	// Token: 0x06003FEB RID: 16363 RVA: 0x001827D0 File Offset: 0x001809D0
	public virtual global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		Quaternion quaternion = Quaternion.LookRotation(target.normal, Vector3.up) * Quaternion.Euler(target.rotation);
		Vector3 a = target.position;
		a -= quaternion * this.position;
		return new global::Construction.Placement(target)
		{
			rotation = quaternion,
			position = a
		};
	}

	// Token: 0x06003FEC RID: 16364 RVA: 0x00182834 File Offset: 0x00180A34
	public virtual bool CheckSocketMods(ref global::Construction.Placement placement)
	{
		global::SocketMod[] array = this.socketMods;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ModifyPlacement(ref placement);
		}
		foreach (global::SocketMod socketMod in this.socketMods)
		{
			if (!(socketMod.SocketGrouping != null) && !socketMod.DoCheck(placement))
			{
				global::Construction.lastPlacementError = socketMod.GetTranslatedErrorMessage();
				return false;
			}
		}
		return true;
	}

	// Token: 0x04002C49 RID: 11337
	public bool male = true;

	// Token: 0x04002C4A RID: 11338
	public bool maleDummy;

	// Token: 0x04002C4B RID: 11339
	public bool female;

	// Token: 0x04002C4C RID: 11340
	public bool femaleDummy;

	// Token: 0x04002C4D RID: 11341
	public bool femaleNoStability;

	// Token: 0x04002C4E RID: 11342
	public bool monogamous;

	// Token: 0x04002C4F RID: 11343
	[NonSerialized]
	public Vector3 position;

	// Token: 0x04002C50 RID: 11344
	[NonSerialized]
	public Quaternion rotation;

	// Token: 0x04002C51 RID: 11345
	private Type cachedType;

	// Token: 0x04002C52 RID: 11346
	public Vector3 selectSize = new Vector3(2f, 0.1f, 2f);

	// Token: 0x04002C53 RID: 11347
	public Vector3 selectCenter = new Vector3(0f, 0f, 1f);

	// Token: 0x04002C54 RID: 11348
	[ReadOnly]
	public string socketName;

	// Token: 0x04002C55 RID: 11349
	[NonSerialized]
	public global::SocketMod[] socketMods;

	// Token: 0x04002C56 RID: 11350
	public global::Socket_Base.OccupiedSocketCheck[] checkOccupiedSockets;

	// Token: 0x020005F7 RID: 1527
	[Serializable]
	public class OccupiedSocketCheck
	{
		// Token: 0x04002C57 RID: 11351
		public global::Socket_Base Socket;

		// Token: 0x04002C58 RID: 11352
		public bool FemaleDummy;
	}
}
