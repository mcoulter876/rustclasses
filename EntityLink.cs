using System;
using System.Collections.Generic;
using Facepunch;

// Token: 0x02000849 RID: 2121
public class EntityLink : Pool.IPooled
{
	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x0600492F RID: 18735 RVA: 0x001ACB10 File Offset: 0x001AAD10
	public string name
	{
		get
		{
			return this.socket.socketName;
		}
	}

	// Token: 0x06004930 RID: 18736 RVA: 0x001ACB20 File Offset: 0x001AAD20
	public void Setup(global::BaseEntity owner, global::Socket_Base socket)
	{
		this.owner = owner;
		this.socket = socket;
		if (socket.monogamous)
		{
			this.capacity = 1;
		}
	}

	// Token: 0x06004931 RID: 18737 RVA: 0x001ACB40 File Offset: 0x001AAD40
	public void EnterPool()
	{
		this.owner = null;
		this.socket = null;
		this.capacity = int.MaxValue;
	}

	// Token: 0x06004932 RID: 18738 RVA: 0x001ACB5C File Offset: 0x001AAD5C
	public void LeavePool()
	{
	}

	// Token: 0x06004933 RID: 18739 RVA: 0x001ACB60 File Offset: 0x001AAD60
	public bool Contains(global::EntityLink entity)
	{
		return this.connections.Contains(entity);
	}

	// Token: 0x06004934 RID: 18740 RVA: 0x001ACB70 File Offset: 0x001AAD70
	public void Add(global::EntityLink entity)
	{
		this.connections.Add(entity);
	}

	// Token: 0x06004935 RID: 18741 RVA: 0x001ACB80 File Offset: 0x001AAD80
	public void Remove(global::EntityLink entity)
	{
		this.connections.Remove(entity);
	}

	// Token: 0x06004936 RID: 18742 RVA: 0x001ACB90 File Offset: 0x001AAD90
	public void Clear()
	{
		for (int i = 0; i < this.connections.Count; i++)
		{
			this.connections[i].Remove(this);
		}
		this.connections.Clear();
	}

	// Token: 0x06004937 RID: 18743 RVA: 0x001ACBD0 File Offset: 0x001AADD0
	public bool IsEmpty()
	{
		return this.connections.Count == 0;
	}

	// Token: 0x06004938 RID: 18744 RVA: 0x001ACBE0 File Offset: 0x001AADE0
	public bool IsOccupied()
	{
		return this.connections.Count >= this.capacity;
	}

	// Token: 0x06004939 RID: 18745 RVA: 0x001ACBF8 File Offset: 0x001AADF8
	public bool IsMale()
	{
		return this.socket.male;
	}

	// Token: 0x0600493A RID: 18746 RVA: 0x001ACC08 File Offset: 0x001AAE08
	public bool IsFemale()
	{
		return this.socket.female;
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x001ACC18 File Offset: 0x001AAE18
	public bool CanConnect(global::EntityLink link)
	{
		return !this.IsOccupied() && link != null && !link.IsOccupied() && this.socket.CanConnect(this.owner.transform.position, this.owner.transform.rotation, link.socket, link.owner.transform.position, link.owner.transform.rotation);
	}

	// Token: 0x04003562 RID: 13666
	public global::BaseEntity owner;

	// Token: 0x04003563 RID: 13667
	public global::Socket_Base socket;

	// Token: 0x04003564 RID: 13668
	public List<global::EntityLink> connections = new List<global::EntityLink>(8);

	// Token: 0x04003565 RID: 13669
	public int capacity = int.MaxValue;
}
