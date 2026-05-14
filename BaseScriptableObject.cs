using System;
using UnityEngine;

// Token: 0x0200123F RID: 4671
public class BaseScriptableObject : ScriptableObject
{
	// Token: 0x06006E26 RID: 28198 RVA: 0x00273A70 File Offset: 0x00271C70
	public string LookupFileName()
	{
		return global::StringPool.Get(this.FilenameStringId);
	}

	// Token: 0x06006E27 RID: 28199 RVA: 0x00273A80 File Offset: 0x00271C80
	public static bool operator ==(global::BaseScriptableObject a, global::BaseScriptableObject b)
	{
		return a == b || (a != null && b != null && a.FilenameStringId == b.FilenameStringId);
	}

	// Token: 0x06006E28 RID: 28200 RVA: 0x00273AA0 File Offset: 0x00271CA0
	public static bool operator !=(global::BaseScriptableObject a, global::BaseScriptableObject b)
	{
		return !(a == b);
	}

	// Token: 0x06006E29 RID: 28201 RVA: 0x00273AAC File Offset: 0x00271CAC
	public override int GetHashCode()
	{
		return (int)this.FilenameStringId;
	}

	// Token: 0x06006E2A RID: 28202 RVA: 0x00273AB4 File Offset: 0x00271CB4
	public override bool Equals(object o)
	{
		return o != null && o is global::BaseScriptableObject && o as global::BaseScriptableObject == this;
	}

	// Token: 0x04006795 RID: 26517
	[ReadOnly]
	public uint FilenameStringId;
}
