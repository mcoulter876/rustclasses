using System;
using UnityEngine;

// Token: 0x020005E0 RID: 1504
public abstract class SocketMod : global::PrefabAttribute
{
	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x06003F8B RID: 16267 RVA: 0x00180A18 File Offset: 0x0017EC18
	// (set) Token: 0x06003F8C RID: 16268 RVA: 0x00180A20 File Offset: 0x0017EC20
	public global::SocketMod_Grouping SocketGrouping { get; private set; }

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x06003F8D RID: 16269 RVA: 0x00180A2C File Offset: 0x0017EC2C
	protected virtual Translate.Phrase ErrorPhrase
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x00180A38 File Offset: 0x0017EC38
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		Transform parent = base.transform.parent;
		this.SocketGrouping = ((parent != null) ? parent.GetComponent<global::SocketMod_Grouping>() : null);
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x00180A64 File Offset: 0x0017EC64
	public virtual Translate.Phrase GetTranslatedErrorMessage()
	{
		if (!string.IsNullOrEmpty(this.FailedPhrase.token))
		{
			return this.FailedPhrase;
		}
		return this.ErrorPhrase;
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x00180A88 File Offset: 0x0017EC88
	public virtual string GetDebugErrorMessage()
	{
		return this.hierachyName ?? "";
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x00180A9C File Offset: 0x0017EC9C
	public virtual bool DoCheck(global::Construction.Placement place)
	{
		return false;
	}

	// Token: 0x06003F92 RID: 16274 RVA: 0x00180AA0 File Offset: 0x0017ECA0
	public virtual void ModifyPlacement(ref global::Construction.Placement place)
	{
	}

	// Token: 0x06003F93 RID: 16275 RVA: 0x00180AA4 File Offset: 0x0017ECA4
	protected override Type GetIndexedType()
	{
		return typeof(global::SocketMod);
	}

	// Token: 0x04002BFF RID: 11263
	[NonSerialized]
	public global::Socket_Base baseSocket;

	// Token: 0x04002C01 RID: 11265
	public Translate.Phrase FailedPhrase;
}
