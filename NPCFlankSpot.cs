using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018FF RID: 6399
	public static class NPCFlankSpot
	{
		// Token: 0x0600932A RID: 37674 RVA: 0x0034562C File Offset: 0x0034382C
		public static bool Find(LimitedTurnNavAgent agent, Vector3 enemyPositionNs, NavMeshPath directPath, NavMeshPath pathToFlank, NavMeshPath pathFromFlankToEnemy, float flankWidth = 15f, float sampleRadius = 3.5f, float minAngle = 30f, float minSimilarity = 0.25f)
		{
			if (UnityEngine.Application.isPlaying || !UnityEngine.Application.isEditor)
			{
				agent.GetBaseEntity();
			}
			bool result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				directPath.GetCornersNonAllocAsList(pooledList);
				if (pooledList.Count < 2)
				{
					result = false;
				}
				else
				{
					Vector3 point = (enemyPositionNs - agent.NavPosition).NormalizeXZ() * flankWidth;
					for (int i = 0; i < NPCFlankSpot.sampleRotations.Count; i++)
					{
						Vector3 position = enemyPositionNs + NPCFlankSpot.sampleRotations[i] * point;
						Vector3 value;
						if (agent.SamplePosition(position, out value, sampleRadius) && agent.CalculatePathCustom(value, enemyPositionNs, pathFromFlankToEnemy) && pathFromFlankToEnemy.status == NavMeshPathStatus.PathComplete)
						{
							using (PooledList<Vector3> pooledList2 = Pool.Get<PooledList<Vector3>>())
							{
								pathFromFlankToEnemy.GetCornersNonAllocAsList(pooledList2);
								if (pooledList2.Count >= 2)
								{
									PooledList<Vector3> pooledList3 = pooledList;
									Vector3 a = pooledList3[pooledList3.Count - 1];
									PooledList<Vector3> pooledList4 = pooledList;
									Vector3 from = (a - pooledList4[pooledList4.Count - 2]).NormalizeXZ();
									PooledList<Vector3> pooledList5 = pooledList2;
									Vector3 a2 = pooledList5[pooledList5.Count - 1];
									PooledList<Vector3> pooledList6 = pooledList2;
									if (Vector3.Angle(from, (a2 - pooledList6[pooledList6.Count - 2]).NormalizeXZ()) >= minAngle)
									{
										if (agent.CalculatePathCustom(value, pathToFlank) && pathToFlank.status == NavMeshPathStatus.PathComplete)
										{
											if (State_Flank.ComputePathsInitialSimilarity(directPath, pathToFlank) <= minSimilarity)
											{
												Vector3? vector = null;
												using (PooledList<Vector3> pooledList7 = Pool.Get<PooledList<Vector3>>())
												{
													pathToFlank.GetCornersNonAllocAsList(pooledList7);
													if (pooledList7.Count >= 2)
													{
														for (int j = 0; j < pooledList7.Count - 1; j++)
														{
															for (int k = pooledList2.Count - 1; k >= 1; k--)
															{
																NavMeshHit navMeshHit;
																if (Vector3.Distance(pooledList7[j], pooledList2[k]) < 2f && !agent.Raycast(pooledList7[j], pooledList2[k], out navMeshHit))
																{
																	vector = new Vector3?(pooledList7[j]);
																	break;
																}
															}
															if (vector != null)
															{
																break;
															}
														}
														if (vector != null)
														{
															value = vector.Value;
															if (!agent.CalculatePathCustom(value, enemyPositionNs, pathFromFlankToEnemy) || pathFromFlankToEnemy.status != NavMeshPathStatus.PathComplete)
															{
																return false;
															}
															pathFromFlankToEnemy.GetCornersNonAllocAsList(pooledList2);
															if (pooledList2.Count < 2)
															{
																return false;
															}
															PooledList<Vector3> pooledList8 = pooledList;
															Vector3 a3 = pooledList8[pooledList8.Count - 1];
															PooledList<Vector3> pooledList9 = pooledList;
															Vector3 from2 = (a3 - pooledList9[pooledList9.Count - 2]).NormalizeXZ();
															PooledList<Vector3> pooledList10 = pooledList2;
															Vector3 a4 = pooledList10[pooledList10.Count - 1];
															PooledList<Vector3> pooledList11 = pooledList2;
															if (Vector3.Angle(from2, (a4 - pooledList11[pooledList11.Count - 2]).NormalizeXZ()) < minAngle)
															{
																return false;
															}
															if (!agent.CalculatePathCustom(value, pathToFlank) || pathToFlank.status != NavMeshPathStatus.PathComplete)
															{
																return false;
															}
														}
														return true;
													}
												}
											}
										}
									}
								}
							}
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x04008CB7 RID: 36023
		private static readonly List<Quaternion> sampleRotations = new List<Quaternion>
		{
			Quaternion.Euler(0f, 90f, 0f),
			Quaternion.Euler(0f, -90f, 0f),
			Quaternion.Euler(0f, 45f, 0f),
			Quaternion.Euler(0f, -45f, 0f)
		};
	}
}
