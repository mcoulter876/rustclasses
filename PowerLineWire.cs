using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D9D RID: 3485
[AddComponentMenu("Procedural/Mega Wire")]
public class PowerLineWire : MonoBehaviour
{
	// Token: 0x060060B9 RID: 24761 RVA: 0x00224CF4 File Offset: 0x00222EF4
	public void Copy(global::PowerLineWire from, global::PowerLineWireConnectionHelper helper)
	{
		this.connections.Clear();
		if (helper)
		{
			for (int i = 0; i < helper.connections.Count; i++)
			{
				this.connections.Add(new global::PowerLineWireConnectionDef(helper.connections[i]));
			}
			return;
		}
		for (int j = 0; j < from.connections.Count; j++)
		{
			this.connections.Add(new global::PowerLineWireConnectionDef(from.connections[j]));
		}
	}

	// Token: 0x060060BA RID: 24762 RVA: 0x00224D7C File Offset: 0x00222F7C
	public static global::PowerLineWire Create(global::PowerLineWire wire, List<GameObject> objs, global::GameObjectRef wirePrefab, string name, global::PowerLineWire copyfrom, float wiresize, float str)
	{
		if (objs != null && objs.Count > 1)
		{
			GameObject gameObject;
			if (wire == null)
			{
				gameObject = new GameObject();
				gameObject.name = name;
				wire = gameObject.AddComponent<global::PowerLineWire>();
			}
			else
			{
				gameObject = wire.gameObject;
			}
			wire.poles.Clear();
			wire.spans.Clear();
			wire.connections.Clear();
			wire.poles.Add(objs[0].transform);
			for (int i = 0; i < objs.Count - 1; i++)
			{
				global::PowerLineWireSpan powerLineWireSpan = new GameObject
				{
					name = name + " Span Mesh " + i.ToString(),
					transform = 
					{
						parent = gameObject.transform
					}
				}.AddComponent<global::PowerLineWireSpan>();
				powerLineWireSpan.wirePrefab = wirePrefab;
				powerLineWireSpan.start = objs[i].transform;
				powerLineWireSpan.end = objs[i + 1].transform;
				wire.spans.Add(powerLineWireSpan);
				wire.poles.Add(objs[i + 1].transform);
			}
			global::PowerLineWireConnectionHelper component = objs[0].GetComponent<global::PowerLineWireConnectionHelper>();
			if (copyfrom)
			{
				wire.Copy(copyfrom, component);
			}
			else if (component)
			{
				wire.Copy(wire, component);
			}
			else
			{
				global::PowerLineWireConnectionDef item = new global::PowerLineWireConnectionDef();
				wire.connections.Add(item);
			}
			if (wiresize != 1f)
			{
				for (int j = 0; j < wire.connections.Count; j++)
				{
					wire.connections[j].radius *= wiresize;
				}
			}
			wire.Init();
		}
		return wire;
	}

	// Token: 0x060060BB RID: 24763 RVA: 0x00224F28 File Offset: 0x00223128
	public void Init()
	{
		for (int i = 0; i < this.spans.Count; i++)
		{
			global::PowerLineWireSpan powerLineWireSpan = this.spans[i];
			powerLineWireSpan.connections.Clear();
			for (int j = 0; j < this.connections.Count; j++)
			{
				global::PowerLineWireConnection powerLineWireConnection = new global::PowerLineWireConnection
				{
					start = powerLineWireSpan.start,
					end = powerLineWireSpan.end,
					inOffset = this.connections[j].inOffset,
					outOffset = this.connections[j].outOffset,
					radius = this.connections[j].radius
				};
				global::PowerLineWireConnectionHelper component = powerLineWireSpan.start.GetComponent<global::PowerLineWireConnectionHelper>();
				global::PowerLineWireConnectionHelper component2 = powerLineWireSpan.end.GetComponent<global::PowerLineWireConnectionHelper>();
				powerLineWireConnection.inOffset = component2.connections[j].inOffset;
				powerLineWireConnection.outOffset = component.connections[j].outOffset;
				if (!component.connections[j].hidden && !component2.connections[j].hidden)
				{
					powerLineWireSpan.connections.Add(powerLineWireConnection);
				}
			}
			powerLineWireSpan.Init(this);
		}
	}

	// Token: 0x04004FEF RID: 20463
	public List<Transform> poles = new List<Transform>();

	// Token: 0x04004FF0 RID: 20464
	public List<global::PowerLineWireConnectionDef> connections = new List<global::PowerLineWireConnectionDef>();

	// Token: 0x04004FF1 RID: 20465
	public List<global::PowerLineWireSpan> spans = new List<global::PowerLineWireSpan>();
}
