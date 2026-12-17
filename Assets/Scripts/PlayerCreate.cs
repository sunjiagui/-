using Fantasy.Entitas;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ns
{
	///<summary>
	///
	///</summary>
	public class PlayerCreate:MonoBehaviour
	{
        public Transform StartPoint;
        private static PlayerCreate instance;
		public static PlayerCreate Instance
		{
			get
			{
				if (instance == null)
				{
                    instance = new GameObject().AddComponent<PlayerCreate>();
					return instance;
                }
				else return instance;
			}
			set { }
		}
		void Awake()
		{
			if(instance == null) instance = this;
        }
		
		public GameObject CreatePlayer()
		{
            Vector3 spawnPosition = StartPoint != null ? StartPoint.position : Vector3.zero;
            return CreatePlayer(spawnPosition);
        }

        public GameObject CreatePlayer(Vector3 spawnPosition)
        {
            GameObject target = Resources.Load<GameObject>("Sphere");
            if (target == null)
            {
                Debug.LogError("Resources/Sphere 预制体不存在，无法创建玩家。");
                return null;
            }

            Quaternion spawnRotation = StartPoint != null ? StartPoint.rotation : Quaternion.identity;
            return Instantiate(target, spawnPosition, spawnRotation);
        }


	}
}

