using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D29 RID: 3369
public class Jitter
{
	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06005EEF RID: 24303 RVA: 0x00219F8C File Offset: 0x0021818C
	// (set) Token: 0x06005EF0 RID: 24304 RVA: 0x00219F94 File Offset: 0x00218194
	public int SampleIndex { get; private set; }

	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06005EF1 RID: 24305 RVA: 0x00219FA0 File Offset: 0x002181A0
	// (set) Token: 0x06005EF2 RID: 24306 RVA: 0x00219FA8 File Offset: 0x002181A8
	public int SampleCount { get; private set; } = 8;

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06005EF3 RID: 24307 RVA: 0x00219FB4 File Offset: 0x002181B4
	// (set) Token: 0x06005EF4 RID: 24308 RVA: 0x00219FBC File Offset: 0x002181BC
	public Vector2 Offset { get; private set; } = Vector2.zero;

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06005EF5 RID: 24309 RVA: 0x00219FC8 File Offset: 0x002181C8
	// (set) Token: 0x06005EF6 RID: 24310 RVA: 0x00219FD0 File Offset: 0x002181D0
	public Vector2 TexelOffset { get; private set; } = Vector2.zero;

	// Token: 0x06005EF7 RID: 24311 RVA: 0x00219FDC File Offset: 0x002181DC
	public Jitter()
	{
		this.SampleCount = this.haltonSequence.Length;
	}

	// Token: 0x06005EF8 RID: 24312 RVA: 0x0021A190 File Offset: 0x00218390
	private Matrix4x4 GetJitteredProjectionMatrix(Camera camera)
	{
		Vector2[] array = this.haltonSequence;
		int num = this.SampleIndex + 1;
		this.SampleIndex = num;
		this.Offset = array[num % 8] - new Vector2(0.5f, 0.5f);
		this.TexelOffset = new Vector2(this.Offset.x / (float)camera.pixelWidth, this.Offset.y / (float)camera.pixelHeight);
		return UnityEngine.Rendering.PostProcessing.RuntimeUtilities.GetJitteredPerspectiveProjectionMatrix(camera, this.Offset);
	}

	// Token: 0x06005EF9 RID: 24313 RVA: 0x0021A214 File Offset: 0x00218414
	public void ConfigureCameraJitter(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		Camera camera = context.camera;
		camera.nonJitteredProjectionMatrix = camera.projectionMatrix;
		camera.projectionMatrix = this.GetJitteredProjectionMatrix(camera);
		camera.useJitteredProjectionMatrixForTransparentRendering = true;
	}

	// Token: 0x04004DD9 RID: 19929
	private readonly Vector2[] haltonSequence = new Vector2[]
	{
		new Vector2(0.5f, 0.333333f),
		new Vector2(0.25f, 0.666667f),
		new Vector2(0.75f, 0.111111f),
		new Vector2(0.125f, 0.444444f),
		new Vector2(0.625f, 0.777778f),
		new Vector2(0.375f, 0.222222f),
		new Vector2(0.875f, 0.555556f),
		new Vector2(0.0625f, 0.888889f),
		new Vector2(0.5625f, 0.037037f),
		new Vector2(0.3125f, 0.37037f),
		new Vector2(0.8125f, 0.703704f),
		new Vector2(0.1875f, 0.148148f),
		new Vector2(0.6875f, 0.481481f),
		new Vector2(0.4375f, 0.814815f),
		new Vector2(0.9375f, 0.259259f),
		new Vector2(0.03125f, 0.592593f)
	};
}
