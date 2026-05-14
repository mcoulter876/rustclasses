using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200186A RID: 6250
	public class NpcGrenade : global::BaseEntity
	{
		// Token: 0x06009085 RID: 36997 RVA: 0x00334F2C File Offset: 0x0033312C
		public override void ServerInit()
		{
			base.ServerInit();
			this.spawnTime = Time.realtimeSinceStartupAsDouble;
		}

		// Token: 0x06009086 RID: 36998 RVA: 0x00334F40 File Offset: 0x00333140
		private void Update()
		{
			if (!base.isServer)
			{
				return;
			}
			if (base.IsDestroyed)
			{
				return;
			}
			Vector3 vector = this.grenadeHint.transform.position + 1.8f * Vector3.up;
			Vector3 position = this.grenadeHint.landingPoint.position;
			Vector3 vector2 = ((vector + position) * 0.5f).WithY(Mathf.Max(vector.y, position.y) + this.grenadeHint.apexHeight);
			float num = (position - vector).MagnitudeXZ() / this.speed;
			float num2 = (float)(Time.realtimeSinceStartupAsDouble - this.spawnTime) / num;
			num2 = Mathf.Clamp01(num2);
			base.transform.position = Vector3.Lerp(Vector3.Lerp(vector, vector2, num2), Vector3.Lerp(vector2, position, num2), num2);
			if (num2 >= 1f)
			{
				this.FlameExplode(5);
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x06009087 RID: 36999 RVA: 0x00335034 File Offset: 0x00333234
		public void FlameExplode(int numToCreate = 5)
		{
			Vector3 vector = base.transform.position + Vector3.up * 0.3f;
			global::Effect.server.Run(this.explosionEffect.resourcePath, vector, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
			Collider component = base.GetComponent<Collider>();
			if (component)
			{
				component.enabled = false;
			}
			this.SpawnFireball(vector);
			for (int i = 0; i < numToCreate; i++)
			{
				Vector3 vector2 = Quaternion.Euler(0f, (float)i / (float)numToCreate * 360f, 0f) * Vector3.forward * 1.8f * UnityEngine.Random.Range(0.8f, 1.2f);
				Vector3 spawnPos = vector + vector2;
				RaycastHit raycastHit;
				if (global::GamePhysics.Trace(new Ray(vector, vector2), 0f, out raycastHit, vector2.magnitude, 1237003025, QueryTriggerInteraction.UseGlobal, null))
				{
					spawnPos = raycastHit.point - vector2.normalized * 0.5f;
				}
				this.SpawnFireball(spawnPos);
			}
		}

		// Token: 0x06009088 RID: 37000 RVA: 0x00335144 File Offset: 0x00333344
		private void SpawnFireball(Vector3 spawnPos)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireballPrefab.resourcePath, spawnPos, default(Quaternion), true);
			if (!baseEntity)
			{
				return;
			}
			float y = UnityEngine.Random.Range(0f, 360f);
			Quaternion rotation = Quaternion.Euler(0f, y, 0f);
			baseEntity.transform.SetPositionAndRotation(spawnPos, rotation);
			baseEntity.creatorEntity = ((this.creatorEntity == null) ? baseEntity : this.creatorEntity);
			baseEntity.Spawn();
		}

		// Token: 0x06009089 RID: 37001 RVA: 0x003351CC File Offset: 0x003333CC
		public static bool SimulatePositionAtTime(Vector3 startPos, Vector3 endPos, float speed, float elapsedTime, out Vector3 pos, float gravity = -9.81f)
		{
			Vector3 vector = endPos - startPos;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			float magnitude = vector2.magnitude;
			float num;
			Vector3 a;
			if (magnitude < 0.001f)
			{
				num = 0.25f;
				a = Vector3.zero;
			}
			else
			{
				a = new Vector3(vector.x, 0f, vector.z).normalized;
				num = Mathf.Max(0.0001f, magnitude / speed);
			}
			float num2 = Mathf.Min(elapsedTime, num);
			pos = startPos;
			pos += a * (speed * num2);
			float num3 = (endPos.y - startPos.y - 0.5f * gravity * num * num) / num;
			pos.y = startPos.y + num3 * num2 + 0.5f * gravity * num2 * num2;
			return elapsedTime >= num;
		}

		// Token: 0x04008A82 RID: 35458
		public global::GameObjectRef explosionEffect;

		// Token: 0x04008A83 RID: 35459
		public global::GameObjectRef fireballPrefab;

		// Token: 0x04008A84 RID: 35460
		public float speed = 10f;

		// Token: 0x04008A85 RID: 35461
		[NonSerialized]
		public NpcGrenadePositionHint grenadeHint;

		// Token: 0x04008A86 RID: 35462
		private double spawnTime;
	}
}
