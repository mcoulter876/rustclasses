using System;
using UnityEngine;

// Token: 0x02001276 RID: 4726
public class RigidbodyInfo : global::PrefabAttribute, IClientComponent
{
	// Token: 0x06006ED1 RID: 28369 RVA: 0x002758BC File Offset: 0x00273ABC
	protected override Type GetIndexedType()
	{
		return typeof(global::RigidbodyInfo);
	}

	// Token: 0x06006ED2 RID: 28370 RVA: 0x002758C8 File Offset: 0x00273AC8
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		if (FileSystem.IsBundled)
		{
			return;
		}
		Rigidbody component = rootObj.GetComponent<Rigidbody>();
		if (component == null)
		{
			Debug.LogError(base.GetType().Name + ": RigidbodyInfo couldn't find a rigidbody on " + name + "! If a RealmedRemove is removing it, make sure this script is above the RealmedRemove script so that this gets processed first.");
			return;
		}
		this.mass = component.mass;
		this.drag = component.drag;
		this.angularDrag = component.angularDrag;
	}

	// Token: 0x0400683C RID: 26684
	[ReadOnly]
	public float mass;

	// Token: 0x0400683D RID: 26685
	[ReadOnly]
	public float drag;

	// Token: 0x0400683E RID: 26686
	[ReadOnly]
	public float angularDrag;
}
