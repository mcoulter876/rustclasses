using System;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class PatternFireworkShell : global::FireworkShell
{
	// Token: 0x04000174 RID: 372
	public global::GameObjectRef StarPrefab;

	// Token: 0x04000175 RID: 373
	public AnimationCurve StarCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04000176 RID: 374
	public float Duration = 3f;

	// Token: 0x04000177 RID: 375
	public float Scale = 5f;

	// Token: 0x04000178 RID: 376
	[global::MinMax(0f, 1f)]
	[Header("Random Design")]
	public global::MinMax RandomSaturation = new global::MinMax(0f, 0.5f);

	// Token: 0x04000179 RID: 377
	[global::MinMax(0f, 1f)]
	public global::MinMax RandomValue = new global::MinMax(0.5f, 0.75f);
}
