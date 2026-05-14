using System;
using UnityEngine;

// Token: 0x020006B5 RID: 1717
public class DDrawCommand
{
	// Token: 0x06004215 RID: 16917 RVA: 0x0018E6FC File Offset: 0x0018C8FC
	public static string Sphere(Vector3 position, float duration, Color color, float radius, bool distanceFade = true, bool zTest = true)
	{
		return ConsoleSystem.BuildCommand("ddraw.sphere", new object[]
		{
			duration,
			color,
			position,
			radius,
			distanceFade,
			zTest
		});
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x0018E754 File Offset: 0x0018C954
	public static string Box(Vector3 position, float duration, Color color, Vector3 size, Quaternion rotation = default(Quaternion), bool distanceFade = true, bool zTest = true)
	{
		return ConsoleSystem.BuildCommand("ddraw.box", new object[]
		{
			duration,
			color,
			position,
			size.ToString(),
			((rotation != default(Quaternion)) ? rotation : Quaternion.identity).eulerAngles,
			distanceFade,
			zTest
		});
	}

	// Token: 0x06004217 RID: 16919 RVA: 0x0018E7DC File Offset: 0x0018C9DC
	public static string Text(Vector3 position, float duration, Color color, string text, bool distanceFade = true, bool zTest = false)
	{
		return ConsoleSystem.BuildCommand("ddraw.text", new object[]
		{
			duration,
			color,
			position,
			text,
			distanceFade,
			zTest
		});
	}

	// Token: 0x06004218 RID: 16920 RVA: 0x0018E82C File Offset: 0x0018CA2C
	public static string Line(Vector3 pos1, Vector3 pos2, float duration, Color color, bool distanceFade = true, bool zTest = false)
	{
		return ConsoleSystem.BuildCommand("ddraw.line", new object[]
		{
			duration,
			color,
			pos1,
			pos2,
			distanceFade,
			zTest
		});
	}
}
