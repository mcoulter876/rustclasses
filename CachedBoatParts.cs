using System;
using System.Collections.Generic;

// Token: 0x020007D6 RID: 2006
public class CachedBoatParts<T>
{
	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x0600470C RID: 18188 RVA: 0x001A368C File Offset: 0x001A188C
	public List<T> Cached
	{
		get
		{
			return this.Get();
		}
	}

	// Token: 0x0600470D RID: 18189 RVA: 0x001A3694 File Offset: 0x001A1894
	public List<T> RecacheAndGet(global::PlayerBoat boat)
	{
		this.Recache(boat);
		return this.Get();
	}

	// Token: 0x0600470E RID: 18190 RVA: 0x001A36A4 File Offset: 0x001A18A4
	public void Recache(global::PlayerBoat boat)
	{
		this.cached.Clear();
		foreach (global::BaseEntity baseEntity in boat.children)
		{
			if (baseEntity is T)
			{
				T item = baseEntity as T;
				this.cached.Add(item);
			}
		}
	}

	// Token: 0x0600470F RID: 18191 RVA: 0x001A371C File Offset: 0x001A191C
	private List<T> Get()
	{
		return this.cached;
	}

	// Token: 0x040033B6 RID: 13238
	private List<T> cached = new List<T>();
}
