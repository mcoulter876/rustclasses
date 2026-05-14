using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017A1 RID: 6049
	[ConsoleSystem.Factory("physics")]
	public class Physics : ConsoleSystem
	{
		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06008C11 RID: 35857 RVA: 0x0032096C File Offset: 0x0031EB6C
		// (set) Token: 0x06008C12 RID: 35858 RVA: 0x00320974 File Offset: 0x0031EB74
		[ServerVar]
		public static float bouncethreshold
		{
			get
			{
				return Physics.bounceThreshold;
			}
			set
			{
				Physics.bounceThreshold = value;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06008C13 RID: 35859 RVA: 0x0032097C File Offset: 0x0031EB7C
		// (set) Token: 0x06008C14 RID: 35860 RVA: 0x00320984 File Offset: 0x0031EB84
		[ServerVar]
		public static float sleepthreshold
		{
			get
			{
				return Physics.sleepThreshold;
			}
			set
			{
				Physics.sleepThreshold = value;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06008C15 RID: 35861 RVA: 0x0032098C File Offset: 0x0031EB8C
		// (set) Token: 0x06008C16 RID: 35862 RVA: 0x00320994 File Offset: 0x0031EB94
		[ServerVar(Help = "The default solver iteration count permitted for any rigid bodies (default 7). Must be positive")]
		public static int solveriterationcount
		{
			get
			{
				return Physics.defaultSolverIterations;
			}
			set
			{
				Physics.defaultSolverIterations = value;
			}
		}

		// Token: 0x06008C17 RID: 35863 RVA: 0x0032099C File Offset: 0x0031EB9C
		internal static void ApplyDropped(Rigidbody rigidBody)
		{
			if (Physics.droppedmode <= 0)
			{
				rigidBody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			}
			if (Physics.droppedmode == 1)
			{
				rigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
			}
			if (Physics.droppedmode == 2)
			{
				rigidBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			}
			if (Physics.droppedmode >= 3)
			{
				rigidBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			}
		}

		// Token: 0x06008C18 RID: 35864 RVA: 0x003209DC File Offset: 0x0031EBDC
		[ServerVar]
		public static void print_colliders_per_cell(ConsoleSystem.Arg arg)
		{
			List<Physics.PhysxCell> collidersPerBroadphaseCell = Physics.GetCollidersPerBroadphaseCell();
			if (collidersPerBroadphaseCell.Count == 0)
			{
				arg.ReplyWith("No colliders found");
			}
			int num = collidersPerBroadphaseCell.Sum((Physics.PhysxCell x) => x.Colliders.Count);
			StringBuilder stringBuilder = new StringBuilder();
			Physics.PhysxCell[] array = (from x in collidersPerBroadphaseCell
			orderby x.Colliders.Count descending
			select x).ToArray<Physics.PhysxCell>();
			stringBuilder.AppendLine(string.Format("Found {0} in {1} cells, cell size {2}", num, array.Length, array[0].Bounds.size));
			foreach (Physics.PhysxCell physxCell in array)
			{
				if (physxCell.Colliders.Count != 0)
				{
					stringBuilder.AppendLine(string.Format("Id: {0} Position: {1} Center: {2} Count: {3}", new object[]
					{
						physxCell.Id,
						physxCell.GridPosition,
						physxCell.Bounds.center,
						physxCell.Colliders.Count
					}));
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008C19 RID: 35865 RVA: 0x00320B1C File Offset: 0x0031ED1C
		[ServerVar]
		public static void print_colliders_per_prefab(ConsoleSystem.Arg arg)
		{
			ICollection<Collider> collection = null;
			int cellId = arg.GetInt(0, -1);
			if (cellId >= 0 && cellId < 256)
			{
				Physics.PhysxCell physxCell = Physics.GetCollidersPerBroadphaseCell().FirstOrDefault((Physics.PhysxCell x) => x.Id == cellId);
				if (physxCell == null)
				{
					arg.ReplyWith(string.Format("Cell Id '{0}' not found", cellId));
					return;
				}
				collection = physxCell.Colliders;
			}
			if (collection == null)
			{
				collection = Physics.GetAllColliders();
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (Collider collider in collection)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				string key;
				if (baseEntity == null || baseEntity.IsDestroyed)
				{
					key = collider.name;
				}
				else
				{
					key = baseEntity.ShortPrefabName;
				}
				int num;
				dictionary.TryGetValue(key, out num);
				dictionary[key] = num + 1;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (collection.Count == 0)
			{
				Debug.Log("No colliders found");
			}
			stringBuilder.AppendLine(string.Format("Found {0} colliders in {1} unique prefabs", collection.Count, dictionary.Count));
			foreach (KeyValuePair<string, int> keyValuePair in from x in dictionary
			orderby x.Value descending
			select x)
			{
				stringBuilder.AppendLine(string.Format("Entity: {0} Count: {1}", keyValuePair.Key, keyValuePair.Value));
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008C1A RID: 35866 RVA: 0x00320CF8 File Offset: 0x0031EEF8
		private static ICollection<Collider> GetAllColliders()
		{
			return (from collider in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
			where collider != null && collider.transform != null && collider.enabled
			select collider).ToArray<Collider>();
		}

		// Token: 0x06008C1B RID: 35867 RVA: 0x00320D2C File Offset: 0x0031EF2C
		private static List<Physics.PhysxCell> GetCollidersPerBroadphaseCell()
		{
			IEnumerable<Collider> allColliders = Physics.GetAllColliders();
			int subdivisions = 16;
			Vector3 cellSize = new Vector3(Physics._currentBounds.size.x / (float)subdivisions, Physics._currentBounds.size.y, Physics._currentBounds.size.z / (float)subdivisions);
			int num = 0;
			Dictionary<Vector2i, List<Collider>> dictionary = new Dictionary<Vector2i, List<Collider>>();
			foreach (Collider collider in allColliders)
			{
				if (!(collider == null) && !(collider.transform == null) && collider.enabled)
				{
					Vector2i physxCell = Physics.GetPhysxCell(collider.transform.position, cellSize);
					if (physxCell.x < 0 || physxCell.y < 0 || physxCell.x >= subdivisions || physxCell.y >= subdivisions)
					{
						num++;
					}
					else
					{
						int subdivisions2 = subdivisions;
						List<Collider> list;
						if (!dictionary.TryGetValue(physxCell, out list))
						{
							list = new List<Collider>();
							dictionary[physxCell] = list;
						}
						list.Add(collider);
					}
				}
			}
			return (from x in dictionary
			select new Physics.PhysxCell
			{
				GridPosition = x.Key,
				Bounds = new Bounds(Physics._currentBounds.min + new Vector3((float)x.Key.x * cellSize.x, Physics._currentBounds.size.y / 2f, (float)x.Key.y * cellSize.z), cellSize),
				Id = x.Key.x + x.Key.y * subdivisions,
				Colliders = x.Value
			}).ToList<Physics.PhysxCell>();
		}

		// Token: 0x06008C1C RID: 35868 RVA: 0x00320E94 File Offset: 0x0031F094
		private static Vector2i GetPhysxCell(Vector3 position, Vector3 cellSize)
		{
			int x = Mathf.FloorToInt((position.x - Physics._currentBounds.min.x) / cellSize.x);
			int y = Mathf.FloorToInt((position.z - Physics._currentBounds.min.z) / cellSize.z);
			return new Vector2i(x, y);
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06008C1D RID: 35869 RVA: 0x00320EEC File Offset: 0x0031F0EC
		// (set) Token: 0x06008C1E RID: 35870 RVA: 0x00320F00 File Offset: 0x0031F100
		[ReplicatedVar(Help = "Gravity multiplier", Default = "1.0")]
		public static float gravity
		{
			get
			{
				return Physics.gravity.y / -9.81f;
			}
			set
			{
				Physics.gravity = new Vector3(0f, value * -9.81f, 0f);
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06008C1F RID: 35871 RVA: 0x00320F20 File Offset: 0x0031F120
		// (set) Token: 0x06008C20 RID: 35872 RVA: 0x00320F28 File Offset: 0x0031F128
		[ReplicatedVar(Help = "Do ragdoll physics calculations on the server, or use the old client-side system", Saved = true, ShowInAdminUI = true)]
		public static bool serversideragdolls
		{
			get
			{
				return Physics._serversideragdolls;
			}
			set
			{
				Physics._serversideragdolls = value;
				Physics.IgnoreLayerCollision(9, 13, !Physics._serversideragdolls);
				Physics.IgnoreLayerCollision(9, 11, !Physics._serversideragdolls);
				Physics.IgnoreLayerCollision(9, 28, !Physics._serversideragdolls);
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06008C21 RID: 35873 RVA: 0x00320F64 File Offset: 0x0031F164
		// (set) Token: 0x06008C22 RID: 35874 RVA: 0x00320F6C File Offset: 0x0031F16C
		[ServerVar]
		[ClientVar]
		public static bool autosynctransforms
		{
			get
			{
				return Physics.autoSyncTransforms;
			}
			set
			{
				Physics.autoSyncTransforms = value;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06008C23 RID: 35875 RVA: 0x00320F74 File Offset: 0x0031F174
		// (set) Token: 0x06008C24 RID: 35876 RVA: 0x00320F7C File Offset: 0x0031F17C
		[ReplicatedVar(Help = "Do players and vehicles collide with trees?", Saved = true, ShowInAdminUI = true)]
		public static bool treecollision
		{
			get
			{
				return Physics._treecollision;
			}
			set
			{
				Physics._treecollision = value;
				Physics.IgnoreLayerCollision(15, 30, !Physics._treecollision);
				Physics.IgnoreLayerCollision(12, 30, !Physics._treecollision);
			}
		}

		// Token: 0x06008C25 RID: 35877 RVA: 0x00320FA8 File Offset: 0x0031F1A8
		[ServerVar(Help = "(center vec3) (extents vec3)")]
		public static void setbounds(ConsoleSystem.Arg arg)
		{
			Vector3 vector = arg.GetVector3(0, default(Vector3));
			Vector3 vector2 = arg.GetVector3(1, default(Vector3));
			Bounds bounds = new Bounds
			{
				center = vector,
				extents = vector2
			};
			arg.ReplyWith(string.Format("Setting physics bounds to {0}", bounds));
			try
			{
				Physics.SetBounds(bounds);
			}
			catch (Exception ex)
			{
				arg.ReplyWith("Failed to set physics bounds: " + ex.Message);
			}
		}

		// Token: 0x06008C26 RID: 35878 RVA: 0x0032103C File Offset: 0x0031F23C
		[ServerVar]
		public static void getbounds(ConsoleSystem.Arg arg)
		{
			Bounds bounds = Physics.GetBounds();
			arg.ReplyWith(string.Format("Physics bounds (center={0}, extents={1})", bounds.center, bounds.extents));
		}

		// Token: 0x06008C27 RID: 35879 RVA: 0x00321078 File Offset: 0x0031F278
		public static Bounds GetBounds()
		{
			return Physics._currentBounds;
		}

		// Token: 0x06008C28 RID: 35880 RVA: 0x00321080 File Offset: 0x0031F280
		public static void SetBounds(Bounds bounds)
		{
			if (Physics._currentBounds == bounds)
			{
				return;
			}
			Physics.RebuildBroadphaseRegions(bounds, 16);
			Physics._currentBounds = bounds;
		}

		// Token: 0x0400864D RID: 34381
		[ServerVar(Help = "The collision detection mode that dropped items and corpses should use")]
		public static int droppedmode = 2;

		// Token: 0x0400864E RID: 34382
		[ServerVar(Help = "Send effects to clients when physics objects collide")]
		public static bool sendeffects = true;

		// Token: 0x0400864F RID: 34383
		[ServerVar]
		public static bool groundwatchdebug = false;

		// Token: 0x04008650 RID: 34384
		[ServerVar]
		public static int groundwatchfails = 1;

		// Token: 0x04008651 RID: 34385
		[ServerVar]
		public static float groundwatchdelay = 0.1f;

		// Token: 0x04008652 RID: 34386
		[ServerVar(Help = "The collision detection mode that server-side ragdolls should use")]
		public static int serverragdollmode = 3;

		// Token: 0x04008653 RID: 34387
		private const float baseGravity = -9.81f;

		// Token: 0x04008654 RID: 34388
		private static bool _serversideragdolls = false;

		// Token: 0x04008655 RID: 34389
		[ServerVar]
		public static float towingmaxlinearaccelfromjoint = 40f;

		// Token: 0x04008656 RID: 34390
		[ServerVar]
		public static bool allowplayertempragdoll = true;

		// Token: 0x04008657 RID: 34391
		[ServerVar]
		public static bool allowhorsetempragdoll = true;

		// Token: 0x04008658 RID: 34392
		[ServerVar]
		[ClientVar]
		public static bool batchsynctransforms = true;

		// Token: 0x04008659 RID: 34393
		private static bool _treecollision = true;

		// Token: 0x0400865A RID: 34394
		private static Bounds _currentBounds = new Bounds
		{
			center = new Vector3(-1500f, 0f, 0f),
			extents = new Vector3(6500f, 4000f, 5000f)
		};

		// Token: 0x0400865B RID: 34395
		public static Bounds DeepSeaDisabledBounds = new Bounds
		{
			center = new Vector3(0f, 0f, 0f),
			extents = new Vector3(5000f, 4000f, 5000f)
		};

		// Token: 0x0400865C RID: 34396
		public static Bounds DeepSeaEnabledBounds = new Bounds
		{
			center = new Vector3(-1500f, 0f, 0f),
			extents = new Vector3(6500f, 4000f, 5000f)
		};

		// Token: 0x020017A2 RID: 6050
		private class PhysxCell
		{
			// Token: 0x0400865D RID: 34397
			public Bounds Bounds;

			// Token: 0x0400865E RID: 34398
			public Vector2i GridPosition;

			// Token: 0x0400865F RID: 34399
			public int Id;

			// Token: 0x04008660 RID: 34400
			public List<Collider> Colliders;
		}
	}
}
