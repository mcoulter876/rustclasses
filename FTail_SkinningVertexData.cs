using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FTail
{
	// Token: 0x020016FB RID: 5883
	[Serializable]
	public class FTail_SkinningVertexData
	{
		// Token: 0x06008770 RID: 34672 RVA: 0x002FF8BC File Offset: 0x002FDABC
		public FTail_SkinningVertexData(Vector3 pos)
		{
			this.position = pos;
		}

		// Token: 0x06008771 RID: 34673 RVA: 0x002FF8CC File Offset: 0x002FDACC
		public float DistanceToLine(Vector3 pos, Vector3 lineStart, Vector3 lineEnd)
		{
			Vector3 rhs = pos - lineStart;
			Vector3 normalized = (lineEnd - lineStart).normalized;
			float num = Vector3.Distance(lineStart, lineEnd);
			float num2 = Vector3.Dot(normalized, rhs);
			if (num2 <= 0f)
			{
				return Vector3.Distance(pos, lineStart);
			}
			if (num2 >= num)
			{
				return Vector3.Distance(pos, lineEnd);
			}
			Vector3 b = normalized * num2;
			Vector3 b2 = lineStart + b;
			return Vector3.Distance(pos, b2);
		}

		// Token: 0x06008772 RID: 34674 RVA: 0x002FF93C File Offset: 0x002FDB3C
		public void CalculateVertexParameters(Vector3[] bonesPos, Quaternion[] bonesRot, Vector3[] boneAreas, int maxWeightedBones, float spread, Vector3 spreadOffset, float spreadPower = 1f)
		{
			this.allMeshBonesCount = bonesPos.Length;
			List<Vector2> list = new List<Vector2>();
			for (int i = 0; i < bonesPos.Length; i++)
			{
				Vector3 vector;
				if (i != bonesPos.Length - 1)
				{
					vector = Vector3.Lerp(bonesPos[i], bonesPos[i + 1], 0.9f);
				}
				else
				{
					vector = Vector3.Lerp(bonesPos[i], bonesPos[i] + (bonesPos[i] - bonesPos[i - 1]), 0.9f);
				}
				vector += bonesRot[i] * spreadOffset;
				float y = this.DistanceToLine(this.position, bonesPos[i], vector);
				list.Add(new Vector2((float)i, y));
			}
			list.Sort((Vector2 a, Vector2 b) => a.y.CompareTo(b.y));
			int num = Mathf.Min(maxWeightedBones, bonesPos.Length);
			this.bonesIndexes = new int[num];
			float[] array = new float[num];
			for (int j = 0; j < num; j++)
			{
				this.bonesIndexes[j] = (int)list[j].x;
				array[j] = list[j].y;
			}
			float[] array2 = new float[num];
			this.AutoSetBoneWeights(array2, array, spread, spreadPower, boneAreas);
			float num2 = 1f;
			this.weights = new float[num];
			int num3 = 0;
			while (num3 < num && (spread != 0f || num3 <= 0))
			{
				if (num2 <= 0f)
				{
					this.weights[num3] = 0f;
				}
				else
				{
					float num4 = array2[num3];
					num2 -= num4;
					if (num2 <= 0f)
					{
						num4 += num2;
					}
					else if (num3 == num - 1)
					{
						num4 += num2;
					}
					this.weights[num3] = num4;
				}
				num3++;
			}
		}

		// Token: 0x06008773 RID: 34675 RVA: 0x002FFB24 File Offset: 0x002FDD24
		public void AutoSetBoneWeights(float[] weightForBone, float[] distToBone, float spread, float spreadPower, Vector3[] boneAreas)
		{
			int num = weightForBone.Length;
			float[] array = new float[num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = boneAreas[i].magnitude;
			}
			float[] array2 = new float[num];
			for (int j = 0; j < weightForBone.Length; j++)
			{
				weightForBone[j] = 0f;
			}
			float num2 = 0f;
			for (int k = 0; k < num; k++)
			{
				num2 += distToBone[k];
			}
			for (int l = 0; l < num; l++)
			{
				array2[l] = 1f - distToBone[l] / num2;
			}
			this.debugDists = distToBone;
			if (num == 1 || spread == 0f)
			{
				weightForBone[0] = 1f;
				return;
			}
			if (num == 2)
			{
				float num3 = 1f;
				weightForBone[0] = 1f;
				float num4 = Mathf.InverseLerp(distToBone[0] + array[0] / 1.25f * spread, distToBone[0], distToBone[1]);
				this.debugDists[0] = num4;
				float num5 = FTail_SkinningVertexData.DistributionIn(Mathf.Lerp(0f, 1f, num4), Mathf.Lerp(1.5f, 16f, spreadPower));
				weightForBone[1] = num5;
				num3 += num5;
				this.debugDistWeights = new float[weightForBone.Length];
				weightForBone.CopyTo(this.debugDistWeights, 0);
				for (int m = 0; m < num; m++)
				{
					weightForBone[m] /= num3;
				}
				this.debugWeights = weightForBone;
				return;
			}
			float num6 = array[0] / 10f;
			float num7 = array[0] / 2f;
			float num8 = 0f;
			for (int n = 0; n < num; n++)
			{
				float t = Mathf.InverseLerp(0f, num6 + num7 * spread, distToBone[n]);
				float num9 = Mathf.Lerp(1f, 0f, t);
				if (n == 0 && num9 == 0f)
				{
					num9 = 1f;
				}
				weightForBone[n] = num9;
				num8 += num9;
			}
			this.debugDistWeights = new float[weightForBone.Length];
			weightForBone.CopyTo(this.debugDistWeights, 0);
			for (int num10 = 0; num10 < num; num10++)
			{
				weightForBone[num10] /= num8;
			}
			this.debugWeights = weightForBone;
		}

		// Token: 0x06008774 RID: 34676 RVA: 0x002FFD48 File Offset: 0x002FDF48
		public static float DistributionIn(float k, float power)
		{
			return Mathf.Pow(k, power + 1f);
		}

		// Token: 0x06008775 RID: 34677 RVA: 0x002FFD58 File Offset: 0x002FDF58
		public static Color GetBoneIndicatorColor(int boneIndex, int bonesCount, float s = 0.9f, float v = 0.9f)
		{
			return Color.HSVToRGB(((float)boneIndex * 1.125f / (float)bonesCount + 0.125f * (float)boneIndex + 0.3f) % 1f, s, v);
		}

		// Token: 0x06008776 RID: 34678 RVA: 0x002FFD84 File Offset: 0x002FDF84
		public Color GetWeightColor()
		{
			Color color = FTail_SkinningVertexData.GetBoneIndicatorColor(this.bonesIndexes[0], this.allMeshBonesCount, 1f, 1f);
			for (int i = 1; i < this.bonesIndexes.Length; i++)
			{
				color = Color.Lerp(color, FTail_SkinningVertexData.GetBoneIndicatorColor(this.bonesIndexes[i], this.allMeshBonesCount, 1f, 1f), this.weights[i]);
			}
			return color;
		}

		// Token: 0x0400813E RID: 33086
		public Vector3 position;

		// Token: 0x0400813F RID: 33087
		public int[] bonesIndexes;

		// Token: 0x04008140 RID: 33088
		public int allMeshBonesCount;

		// Token: 0x04008141 RID: 33089
		public float[] weights;

		// Token: 0x04008142 RID: 33090
		public float[] debugDists;

		// Token: 0x04008143 RID: 33091
		public float[] debugDistWeights;

		// Token: 0x04008144 RID: 33092
		public float[] debugWeights;
	}
}
