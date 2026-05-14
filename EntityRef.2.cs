using System;

// Token: 0x0200084C RID: 2124
public struct EntityRef<T> where T : global::BaseEntity
{
	// Token: 0x06004946 RID: 18758 RVA: 0x001ACE98 File Offset: 0x001AB098
	public EntityRef(NetworkableId uid)
	{
		this.entityRef = new global::EntityRef
		{
			uid = uid
		};
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06004947 RID: 18759 RVA: 0x001ACEBC File Offset: 0x001AB0BC
	public bool IsSet
	{
		get
		{
			return this.entityRef.IsSet();
		}
	}

	// Token: 0x06004948 RID: 18760 RVA: 0x001ACECC File Offset: 0x001AB0CC
	public bool IsValid(bool serverside)
	{
		return this.Get(serverside).IsValid();
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x001ACEE0 File Offset: 0x001AB0E0
	public void Set(T entity)
	{
		this.entityRef.Set(entity);
	}

	// Token: 0x0600494A RID: 18762 RVA: 0x001ACEF4 File Offset: 0x001AB0F4
	public T Get(bool serverside)
	{
		global::BaseEntity baseEntity = this.entityRef.Get(serverside);
		if (baseEntity == null)
		{
			return default(T);
		}
		T t = baseEntity as T;
		if (t == null)
		{
			this.Set(default(T));
			return default(T);
		}
		return t;
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x001ACF4C File Offset: 0x001AB14C
	public bool TryGet(bool serverside, out T entity)
	{
		entity = this.Get(serverside);
		return entity != null;
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x0600494C RID: 18764 RVA: 0x001ACF6C File Offset: 0x001AB16C
	// (set) Token: 0x0600494D RID: 18765 RVA: 0x001ACF7C File Offset: 0x001AB17C
	public NetworkableId uid
	{
		get
		{
			return this.entityRef.uid;
		}
		set
		{
			this.entityRef.uid = value;
		}
	}

	// Token: 0x04003568 RID: 13672
	private global::EntityRef entityRef;
}
