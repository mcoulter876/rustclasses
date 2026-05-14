using System;
using UnityEngine;

// Token: 0x02001242 RID: 4674
public class InspectorNameAttribute : PropertyAttribute
{
	// Token: 0x06006E2F RID: 28207 RVA: 0x00273B0C File Offset: 0x00271D0C
	public InspectorNameAttribute(string name)
	{
		this.name = name;
	}

	// Token: 0x04006796 RID: 26518
	public string name;
}
