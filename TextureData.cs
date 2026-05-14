using System;
using UnityEngine;

// Token: 0x02000D65 RID: 3429
public struct TextureData
{
	// Token: 0x06005FE2 RID: 24546 RVA: 0x00221890 File Offset: 0x0021FA90
	public TextureData(Texture2D tex)
	{
		if (tex != null)
		{
			this.width = tex.width;
			this.height = tex.height;
			this.colors = tex.GetPixels32();
			return;
		}
		this.width = 0;
		this.height = 0;
		this.colors = null;
	}

	// Token: 0x06005FE3 RID: 24547 RVA: 0x002218E0 File Offset: 0x0021FAE0
	public Color32 GetColor(int x, int y)
	{
		return this.colors[y * this.width + x];
	}

	// Token: 0x06005FE4 RID: 24548 RVA: 0x002218F8 File Offset: 0x0021FAF8
	public int GetShort(int x, int y)
	{
		return (int)BitUtility.DecodeShort(this.GetColor(x, y));
	}

	// Token: 0x06005FE5 RID: 24549 RVA: 0x00221908 File Offset: 0x0021FB08
	public int GetInt(int x, int y)
	{
		return BitUtility.DecodeInt(this.GetColor(x, y));
	}

	// Token: 0x06005FE6 RID: 24550 RVA: 0x00221918 File Offset: 0x0021FB18
	public float GetFloat(int x, int y)
	{
		return BitUtility.DecodeFloat(this.GetColor(x, y));
	}

	// Token: 0x06005FE7 RID: 24551 RVA: 0x00221928 File Offset: 0x0021FB28
	public float GetHalf(int x, int y)
	{
		return BitUtility.Short2Float(this.GetShort(x, y));
	}

	// Token: 0x06005FE8 RID: 24552 RVA: 0x00221938 File Offset: 0x0021FB38
	public Vector4 GetVector(int x, int y)
	{
		return BitUtility.DecodeVector(this.GetColor(x, y));
	}

	// Token: 0x06005FE9 RID: 24553 RVA: 0x00221948 File Offset: 0x0021FB48
	public Vector3 GetNormal(int x, int y)
	{
		return BitUtility.DecodeNormal(this.GetColor(x, y));
	}

	// Token: 0x06005FEA RID: 24554 RVA: 0x0022195C File Offset: 0x0021FB5C
	public Color32 GetInterpolatedColor(float x, float y)
	{
		float num = x * (float)(this.width - 1);
		float num2 = y * (float)(this.height - 1);
		int num3 = Mathf.Clamp((int)num, 1, this.width - 2);
		int num4 = Mathf.Clamp((int)num2, 1, this.height - 2);
		int x2 = Mathf.Min(num3 + 1, this.width - 2);
		int y2 = Mathf.Min(num4 + 1, this.height - 2);
		Color a = this.GetColor(num3, num4);
		Color b = this.GetColor(x2, num4);
		Color a2 = this.GetColor(num3, y2);
		Color b2 = this.GetColor(x2, y2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		Color a3 = Color.Lerp(a, b, t);
		Color b3 = Color.Lerp(a2, b2, t);
		return Color.Lerp(a3, b3, t2);
	}

	// Token: 0x06005FEB RID: 24555 RVA: 0x00221A38 File Offset: 0x0021FC38
	public int GetInterpolatedInt(float x, float y)
	{
		float f = x * (float)(this.width - 1);
		float f2 = y * (float)(this.height - 1);
		int x2 = Mathf.Clamp(Mathf.RoundToInt(f), 1, this.width - 2);
		int y2 = Mathf.Clamp(Mathf.RoundToInt(f2), 1, this.height - 2);
		return this.GetInt(x2, y2);
	}

	// Token: 0x06005FEC RID: 24556 RVA: 0x00221A90 File Offset: 0x0021FC90
	public int GetInterpolatedShort(float x, float y)
	{
		float f = x * (float)(this.width - 1);
		float f2 = y * (float)(this.height - 1);
		int x2 = Mathf.Clamp(Mathf.RoundToInt(f), 1, this.width - 2);
		int y2 = Mathf.Clamp(Mathf.RoundToInt(f2), 1, this.height - 2);
		return this.GetShort(x2, y2);
	}

	// Token: 0x06005FED RID: 24557 RVA: 0x00221AE8 File Offset: 0x0021FCE8
	public float GetInterpolatedFloat(float x, float y)
	{
		float num = x * (float)(this.width - 1);
		float num2 = y * (float)(this.height - 1);
		int num3 = Mathf.Clamp((int)num, 1, this.width - 2);
		int num4 = Mathf.Clamp((int)num2, 1, this.height - 2);
		int x2 = Mathf.Min(num3 + 1, this.width - 2);
		int y2 = Mathf.Min(num4 + 1, this.height - 2);
		float @float = this.GetFloat(num3, num4);
		float float2 = this.GetFloat(x2, num4);
		float float3 = this.GetFloat(num3, y2);
		float float4 = this.GetFloat(x2, y2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		float a = Mathf.Lerp(@float, float2, t);
		float b = Mathf.Lerp(float3, float4, t);
		return Mathf.Lerp(a, b, t2);
	}

	// Token: 0x06005FEE RID: 24558 RVA: 0x00221BA8 File Offset: 0x0021FDA8
	public float GetInterpolatedHalf(float x, float y)
	{
		float num = x * (float)(this.width - 1);
		float num2 = y * (float)(this.height - 1);
		int num3 = Mathf.Clamp((int)num, 1, this.width - 2);
		int num4 = Mathf.Clamp((int)num2, 1, this.height - 2);
		int x2 = Mathf.Min(num3 + 1, this.width - 2);
		int y2 = Mathf.Min(num4 + 1, this.height - 2);
		float half = this.GetHalf(num3, num4);
		float half2 = this.GetHalf(x2, num4);
		float half3 = this.GetHalf(num3, y2);
		float half4 = this.GetHalf(x2, y2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		float a = Mathf.Lerp(half, half2, t);
		float b = Mathf.Lerp(half3, half4, t);
		return Mathf.Lerp(a, b, t2);
	}

	// Token: 0x06005FEF RID: 24559 RVA: 0x00221C68 File Offset: 0x0021FE68
	public Vector4 GetInterpolatedVector(float x, float y)
	{
		float num = x * (float)(this.width - 1);
		float num2 = y * (float)(this.height - 1);
		int num3 = Mathf.Clamp((int)num, 1, this.width - 2);
		int num4 = Mathf.Clamp((int)num2, 1, this.height - 2);
		int x2 = Mathf.Min(num3 + 1, this.width - 2);
		int y2 = Mathf.Min(num4 + 1, this.height - 2);
		Vector4 vector = this.GetVector(num3, num4);
		Vector4 vector2 = this.GetVector(x2, num4);
		Vector4 vector3 = this.GetVector(num3, y2);
		Vector4 vector4 = this.GetVector(x2, y2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		Vector4 a = Vector4.Lerp(vector, vector2, t);
		Vector4 b = Vector4.Lerp(vector3, vector4, t);
		return Vector4.Lerp(a, b, t2);
	}

	// Token: 0x06005FF0 RID: 24560 RVA: 0x00221D28 File Offset: 0x0021FF28
	public Vector3 GetInterpolatedNormal(float x, float y)
	{
		float num = x * (float)(this.width - 1);
		float num2 = y * (float)(this.height - 1);
		int num3 = Mathf.Clamp((int)num, 1, this.width - 2);
		int num4 = Mathf.Clamp((int)num2, 1, this.height - 2);
		int x2 = Mathf.Min(num3 + 1, this.width - 2);
		int y2 = Mathf.Min(num4 + 1, this.height - 2);
		Vector3 normal = this.GetNormal(num3, num4);
		Vector3 normal2 = this.GetNormal(x2, num4);
		Vector3 normal3 = this.GetNormal(num3, y2);
		Vector3 normal4 = this.GetNormal(x2, y2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		Vector3 a = Vector3.Lerp(normal, normal2, t);
		Vector3 b = Vector3.Lerp(normal3, normal4, t);
		return Vector3.Lerp(a, b, t2);
	}

	// Token: 0x04004F1A RID: 20250
	public int width;

	// Token: 0x04004F1B RID: 20251
	public int height;

	// Token: 0x04004F1C RID: 20252
	public Color32[] colors;
}
