using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace UneFramework
{
    public class PawnMgr : MonoBehaviour, IPawnMgr
    {
        [FormerlySerializedAs("defaultPawn")] [SerializeField] private GameObject defaultPawnPrefabs;

        [SerializeField] private GameObject defaultPawnEntity;
        [Obsolete("Obsolete")]
        public GameObject CreateDefaultpawn()
        {
            StartPoint[] startPoints = FindObjectsOfType<StartPoint>();
            //这里胡乱写的，以后如果有多pawn情况需要重新思考，现在只有单一起始点
            foreach (var startPoint in startPoints)
            {
                var pawn = Instantiate(defaultPawnPrefabs, startPoint.transform.position, Quaternion.identity);
                pawn.transform.SetParent(startPoint.transform.parent);
                defaultPawnEntity=pawn;
            }
            return defaultPawnEntity; 
        }

        public List<GameObject> GetAllPawn()
        {
            throw new System.NotImplementedException();
        }

        public GameObject GetDefaultPawn()
        {
            if (defaultPawnEntity == null)
            {
                Debug.LogError("defaultPawnPrefabs is null");
            }

            return defaultPawnEntity;
        }


        public float GetPawnDistance()
        {
          if(defaultPawnEntity==null)
          {
            return 0;
          }
          return defaultPawnEntity.transform.position.x;
        }
    }
}