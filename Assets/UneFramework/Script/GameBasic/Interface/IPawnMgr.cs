using System.Collections.Generic;
using UnityEngine;

public interface IPawnMgr
{
    GameObject CreateDefaultpawn();

    // 获取所有角色
    List<GameObject> GetAllPawn();

    //获取默认角色
    GameObject GetDefaultPawn();
}
