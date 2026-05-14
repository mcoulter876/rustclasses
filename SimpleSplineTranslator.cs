using System;
using UnityEngine;

// Token: 0x020009C7 RID: 2503
public class SimpleSplineTranslator
{
	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x060050CC RID: 20684 RVA: 0x001D12B0 File Offset: 0x001CF4B0
	public float Speed
	{
		get
		{
			return this.speed;
		}
	}

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x060050CD RID: 20685 RVA: 0x001D12B8 File Offset: 0x001CF4B8
	public Vector3 Offset
	{
		get
		{
			return this.offset;
		}
	}

	// Token: 0x1700062A RID: 1578
	// (get) Token: 0x060050CE RID: 20686 RVA: 0x001D12C0 File Offset: 0x001CF4C0
	public float CurrentDistance
	{
		get
		{
			return this.currentDistance;
		}
	}

	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x060050CF RID: 20687 RVA: 0x001D12C8 File Offset: 0x001CF4C8
	public bool Loop
	{
		get
		{
			return this.loop;
		}
	}

	// Token: 0x060050D0 RID: 20688 RVA: 0x001D12D0 File Offset: 0x001CF4D0
	public SimpleSplineTranslator(global::WorldSpline spline, float speed, int direction = 1, bool loop = false)
	{
		this.spline = spline;
		this.speed = speed;
		this.loop = loop;
		this.direction = direction;
		this.splineData = spline.GetData();
		this.offset = Vector3.zero;
		this.currentDistance = ((direction == 1) ? 0f : this.splineData.Length);
	}

	// Token: 0x060050D1 RID: 20689 RVA: 0x001D1334 File Offset: 0x001CF534
	public SimpleSplineTranslator()
	{
		this.spline = null;
		this.splineData = null;
		this.speed = 0f;
		this.loop = false;
		this.direction = 1;
		this.offset = Vector3.zero;
		this.currentDistance = 0f;
	}

	// Token: 0x060050D2 RID: 20690 RVA: 0x001D1384 File Offset: 0x001CF584
	public void Update(float deltaTime)
	{
		if (this.spline == null)
		{
			Debug.LogError("Can't traverse over a null spline. Please set the spline data first.");
			return;
		}
		float delta = this.speed * deltaTime;
		this.currentDistance = this.CalculateNextDistance(this.currentDistance, delta, (float)this.direction);
	}

	// Token: 0x060050D3 RID: 20691 RVA: 0x001D13D0 File Offset: 0x001CF5D0
	public Vector3 PeekNextPosition(float delta = 0.1f, int dir = 1, bool getLocal = false)
	{
		if (this.spline == null)
		{
			Debug.LogError("Can't traverse over a null spline. Please set the spline data first.");
			return Vector3.zero;
		}
		float distance = this.CalculateNextDistance(this.currentDistance, delta, (float)dir);
		Vector3 vector2;
		Vector3 vector = this.GetPositionAtDistance(distance, out vector2);
		vector += this.offset;
		if (!getLocal)
		{
			vector = this.spline.transform.TransformPoint(vector);
		}
		return vector;
	}

	// Token: 0x060050D4 RID: 20692 RVA: 0x001D1438 File Offset: 0x001CF638
	public Vector3 PeekNextPositionFollowingDirection(float delta = 0.1f, bool getLocal = false)
	{
		return this.PeekNextPosition(delta, this.direction, getLocal);
	}

	// Token: 0x060050D5 RID: 20693 RVA: 0x001D1448 File Offset: 0x001CF648
	public void GetCurrentPositionAndTangent(out Vector3 position, out Vector3 tangent, bool getLocal = false)
	{
		if (this.spline == null)
		{
			Debug.LogError("Can't traverse over a null spline. Please set the spline data first.");
			position = Vector3.zero;
			tangent = Vector3.zero;
			return;
		}
		position = this.GetPositionAtDistance(this.currentDistance, out tangent);
		position += this.offset;
		if (!getLocal)
		{
			position = this.spline.transform.TransformPoint(position);
		}
	}

	// Token: 0x060050D6 RID: 20694 RVA: 0x001D14D0 File Offset: 0x001CF6D0
	private float CalculateNextDistance(float currentDistance, float delta, float dir)
	{
		float num = currentDistance + delta * dir;
		if (this.loop)
		{
			num %= this.splineData.Length;
		}
		else
		{
			num = Mathf.Clamp(num, 0f, this.splineData.Length);
		}
		return num;
	}

	// Token: 0x060050D7 RID: 20695 RVA: 0x001D1514 File Offset: 0x001CF714
	public float GetEnd()
	{
		if (this.direction == 1)
		{
			return this.splineData.Length;
		}
		return 0f;
	}

	// Token: 0x060050D8 RID: 20696 RVA: 0x001D1530 File Offset: 0x001CF730
	public float GetStart()
	{
		if (this.direction == -1)
		{
			return this.splineData.Length;
		}
		return 0f;
	}

	// Token: 0x060050D9 RID: 20697 RVA: 0x001D154C File Offset: 0x001CF74C
	public Vector3 GetPositionAtDistance(float distance, out Vector3 tangent)
	{
		return this.splineData.GetPointAndTangentCubicHermite(distance, out tangent);
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x001D155C File Offset: 0x001CF75C
	public global::SimpleSplineTranslator SetSpeed(float newSpeed)
	{
		this.speed = newSpeed;
		return this;
	}

	// Token: 0x060050DB RID: 20699 RVA: 0x001D1568 File Offset: 0x001CF768
	public global::SimpleSplineTranslator SetOffset(Vector3 offset)
	{
		this.offset = offset;
		return this;
	}

	// Token: 0x060050DC RID: 20700 RVA: 0x001D1574 File Offset: 0x001CF774
	public global::SimpleSplineTranslator SetCurrentDistance(float distance)
	{
		this.currentDistance = Mathf.Clamp(distance, 0f, this.splineData.Length);
		return this;
	}

	// Token: 0x060050DD RID: 20701 RVA: 0x001D1594 File Offset: 0x001CF794
	public global::SimpleSplineTranslator CalculateStartingDistance()
	{
		this.currentDistance = this.GetStart();
		return this;
	}

	// Token: 0x060050DE RID: 20702 RVA: 0x001D15A4 File Offset: 0x001CF7A4
	public global::SimpleSplineTranslator Reset()
	{
		this.currentDistance = 0f;
		return this;
	}

	// Token: 0x060050DF RID: 20703 RVA: 0x001D15B4 File Offset: 0x001CF7B4
	public global::SimpleSplineTranslator SetSpline(global::WorldSpline spline)
	{
		this.spline = spline;
		this.splineData = spline.GetData();
		return this;
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x001D15CC File Offset: 0x001CF7CC
	public global::SimpleSplineTranslator SetDirection(int direction)
	{
		this.direction = direction;
		return this;
	}

	// Token: 0x060050E1 RID: 20705 RVA: 0x001D15D8 File Offset: 0x001CF7D8
	public float GetCurrentDistance()
	{
		return this.currentDistance;
	}

	// Token: 0x04003EB7 RID: 16055
	private global::WorldSpline spline;

	// Token: 0x04003EB8 RID: 16056
	private global::WorldSplineData splineData;

	// Token: 0x04003EB9 RID: 16057
	private float currentDistance;

	// Token: 0x04003EBA RID: 16058
	private float speed;

	// Token: 0x04003EBB RID: 16059
	private bool loop;

	// Token: 0x04003EBC RID: 16060
	private Vector3 offset;

	// Token: 0x04003EBD RID: 16061
	private int direction;

	// Token: 0x04003EBE RID: 16062
	public int Direction;
}
