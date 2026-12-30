// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  VirtualCameraFollowAndLookAtSkill
//  按目标类型（玩家/怪物）在角色根节点下查找 Follow/LookAt 目标并应用到虚拟相机。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using Cinemachine;
using Oz.GameFramework.Runtime;
using UnityEngine;

public class VirtualCameraFollowAndLookAtSkill : MonoBehaviour
{
    public enum TargetType
    {
        Player = 0,
        Monster = 1,
    }

    public TargetType targetType;
    public string followName;
    public string lookAtName;
    private static Transform _playerActorRoot;
    private static Transform _monsterActorRoot;
    private CinemachineVirtualCamera _virtualCamera;

    // RVA: 0x2C717C0
    public static void Register(Transform playerActorRoot, Transform monsterActorRoot = null)
    {
        _playerActorRoot = playerActorRoot;
        _monsterActorRoot = monsterActorRoot;
    }

    public CinemachineVirtualCamera VirtualCamera
    {
        // RVA: 0x2C7182C
        get
        {
            if (_virtualCamera == null)
            {
                _virtualCamera = GetComponent<CinemachineVirtualCamera>();
            }
            return _virtualCamera;
        }
    }

    // RVA: 0x2C718C4
    private void Start()
    {
        ApplyLookAt(VirtualCamera);
    }

    // RVA: 0x2C718EC
    public void ApplyLookAt(ICinemachineCamera cinemachineCamera)
    {
        if (targetType == TargetType.Player)
        {
            if (_playerActorRoot != null)
            {
                // RVA: 0x2C71CAC (compiler-generated <ApplyLookAt>b__11_0)
                cinemachineCamera.Follow = TransformExtentions.RecursiveFind(
                    _playerActorRoot, t => t.name.Equals(followName));
                // RVA: 0x2C71CE8 (compiler-generated <ApplyLookAt>b__11_1)
                cinemachineCamera.LookAt = TransformExtentions.RecursiveFind(
                    _playerActorRoot, t => t.name.Equals(lookAtName));
            }
        }
        else if (_monsterActorRoot != null)
        {
            // RVA: 0x2C71D24 (compiler-generated <ApplyLookAt>b__11_2)
            cinemachineCamera.Follow = TransformExtentions.RecursiveFind(
                _monsterActorRoot, t => t.name.Equals(followName));
            // RVA: 0x2C71D60 (compiler-generated <ApplyLookAt>b__11_3)
            cinemachineCamera.LookAt = TransformExtentions.RecursiveFind(
                _monsterActorRoot, t => t.name.Equals(lookAtName));
        }
    }

    // RVA: 0x2C71CA4
    public VirtualCameraFollowAndLookAtSkill()
    {
    }
}
