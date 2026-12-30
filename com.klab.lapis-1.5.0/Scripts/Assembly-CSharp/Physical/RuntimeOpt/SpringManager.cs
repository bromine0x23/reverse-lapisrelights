// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Jobs;

namespace Physical.RuntimeOpt
{
    public class SpringManager : MonoBehaviour
    {
        public static int SB_TARGET_FR;
        private const string ROOT_BONE = "Bip001";
        public bool DebugEnabled;
        public bool ReadyToDestory;
        public DebugType DebugGizmoType;
        private Transform rootTrs;
        private Action updater;
        private int index;
        public bool enabledJobSys;
        public bool autoPaused;
        public bool SupportZLimit;
        [UnityEngine.SerializeField] private List<SpringBone> originSpringBones;
        [UnityEngine.SerializeField] public List<SpringBone> springBones;
        [UnityEngine.SerializeField] public List<SpringBone> springBonesLod1;
        [UnityEngine.SerializeField] public SpringCollider[] springColliders;
        public Quaternion hipQuaternion;
        public Vector3 hipPos;
        private static float lengthLimitMax;
        private Vector3 prevPos;
        private Vector3 prevRBPos;
        private float parentScale;
        private const float SCALE_CHANGE_SPLIT = 0.05f;
        [UnityEngine.SerializeField] private bool enableLod;
        private bool updateBone;
        private bool preventUpdateBone;
        private bool paused;
        private bool isInitialized;
        private bool hairEnabled;
        private bool useMainThreadTrsSet;
        private int noneSetTime;
        private int maxUnSetFrames;
        private Transform[] transforms;
        private TransformAccessArray transformArray;

        // RVA: 0x152CC78
        public void SetPreventUpdateBone(bool val)
        {
            preventUpdateBone = val;
        }

        // RVA: 0x152CC84
        public void SetBoneAndCollider(ICollection<SpringBone> bones, ICollection<SpringCollider> colliders)
        {
            originSpringBones.AddRange(bones);
            var all = springColliders == null ? new List<SpringCollider>() : new List<SpringCollider>(springColliders);
            all.AddRange(colliders);
            springColliders = all.ToArray();
        }

        // RVA: 0x152CD74
        private void Start()
        {
            rootTrs = transform.Find(ROOT_BONE);
            prevRBPos = rootTrs.position;
            Initialize();
        }

        // RVA: 0x152D2CC
        private void Awake()
        {
            index = GetHashCode();
            parentScale = transform.lossyScale.x;
        }

        // RVA: 0x152D318
        private void OnEnable()
        {
            if (enabledJobSys) SpringJobMgr.AddSpingMgr(index);
        }

        // RVA: 0x152D398
        private void OnDisable()
        {
            if (enabledJobSys) SpringJobMgr.RemoveSpingMgr(index);
        }

        // RVA: 0x152D418
        private void Update()
        {
            updater();
        }

        // RVA: 0x152D434
        private void SortNormally()
        {
            var result = new List<SpringBone>();
            foreach (var bone in springBones)
            {
                if (result.Contains(bone)) continue;
                result.Add(bone);
                SortSibling(bone, result);
            }
            springBones = result;
        }

        // RVA: 0x152D5A8
        private void SortSibling(SpringBone bone, List<SpringBone> result)
        {
            while (bone.sibling != null && !result.Contains(bone.sibling))
            {
                result.Add(bone.sibling);
                bone = bone.sibling;
            }
        }

        // RVA: 0x152CDF8
        private void Initialize()
        {
            // RVA: 0x1530E98（<>c .cctor） / 0x1530EFC（<>c .ctor）
            // RVA: 0x1530F04
            originSpringBones = originSpringBones.Where(b => !b.isDestroyed && b.child != null).ToList();
            // RVA: 0x1530F94
            springBones = hairEnabled ? originSpringBones : originSpringBones.Where(b => !b.IsHair).ToList();
            // RVA: 0x1530FB4
            springColliders = springColliders.Where(c => !c.isDestroyed).ToArray();
            SortNormally();
            foreach (var bone in springBones)
            {
                bone.Initialize();
                bone.SetupColliders(this);
            }
            if (enableLod)
                foreach (var bone in springBonesLod1)
                {
                    bone.Initialize();
                    bone.SetupColliders(this);
                }
            if (enabledJobSys)
            {
                SetSpringBonesIndex();
                SetSpringColliderIndex();
                DisposeNaArray();
                bool retry = SetSpringBones(springBones, springBonesLod1);
                SetSpringColliders(springColliders);
                if (retry)
                {
                    Initialize();
                    return;
                }
                if (!preventUpdateBone) RelevantBoneJob();
                updater = UpdateJobSys;
            }
            else
            {
                RelevantBone();
                updater = UpdateSpring;
            }
            isInitialized = true;
        }

        // RVA: 0x152F1C8
        public void RefreshBones()
        {
            if (isInitialized && !ReadyToDestory) Initialize();
        }

        // RVA: 0x152F1E0
        private void UpdateSpring()
        {
            try
            {
                if (updateBone)
                {
                    updateBone = false;
                    if (!preventUpdateBone) { RelevantBone(); return; }
                }
                if (paused)
                {
                    if (autoPaused && paused) Paused = false;
                    return;
                }
                if (Vector3.Distance(transform.position, prevPos) > lengthLimitMax ||
                    Vector3.Distance(rootTrs.position, prevRBPos) > lengthLimitMax)
                {
                    RelevantBone();
                    prevPos = transform.position;
                    prevRBPos = rootTrs.position;
                    return;
                }
                prevPos = transform.position;
                prevRBPos = rootTrs.position;
                foreach (var bone in springBones) bone.UpdateSpringEx();
                if (enableLod)
                    foreach (var bone in springBonesLod1) bone.UpdateSpringEx();
            }
            catch (Exception)
            {
                RefreshBones();
            }
        }

        // RVA: 0x152F7C0
        private void UpdateJobSys()
        {
            if (paused)
            {
                if (autoPaused) Paused = false;
                return;
            }
            var handle = SpringJobMgr.GetHandlerByIndex(index);
            if (handle.HasValue && !handle.Value.IsCompleted) return;
            if (handle.HasValue) handle.Value.Complete();
            bool reset = Vector3.Distance(transform.position, prevPos) > lengthLimitMax ||
                Vector3.Distance(rootTrs.position, prevRBPos) > lengthLimitMax;
            if (reset) RelevantBoneJob();
            prevPos = transform.position;
            prevRBPos = rootTrs.position;
            ApplyTransformMainThread();
            CheckScaleChange();
            if (updateBone)
            {
                updateBone = false;
                if (!preventUpdateBone)
                {
                    RelevantBoneJob();
                    reset = true;
                }
            }
            ApplyTransform();
            var job = new SpringBoneJob
            {
                IsRevant = reset, SupportZLimit = SupportZLimit,
                ColliderData = ColliderData, ColliderTransforms = ColliderTransforms,
                BoneData = BoneData, BoneTransforms = BoneTransforms,
                td = Time.unscaledDeltaTime * SB_TARGET_FR
            };
            if (useMainThreadTrsSet) SpringJobMgr.AddJobAndSchedule(job, index);
            else SpringJobMgr.AddJobAndSchedule(job, new ApplySpringBoneResultJob { BoneTransforms = BoneTransforms }, transformArray, index);
        }

        // RVA: 0x15302E4
        private void UpdateSpringAttrOnly()
        {
            var buffers = BoneTransforms;
            for (int i = 0; i < springBones.Count; i++)
            {
                var child = springBones[i].child;
                if (!child) continue;
                var buffer = buffers[i];
                buffer.PreviousTipPosition = buffer.CurrentTipPosition = child.position / parentScale;
                buffer.IsSetted = true;
                buffers[i] = buffer;
            }
        }

        // RVA: 0x152EE50
        private void RelevantBone()
        {
            foreach (var bone in springBones) bone.SetUpBone();
            foreach (var bone in springBonesLod1) bone.SetUpBone();
            for (int i = 0; i < 60; i++)
            {
                foreach (var bone in springBones) bone.UpdateSpringEx();
                if (enableLod)
                    foreach (var bone in springBonesLod1) bone.UpdateSpringEx();
            }
        }

        // RVA: 0x152EAD8
        private void RelevantBoneJob()
        {
            foreach (var bone in springBones) bone.Reload();
            foreach (var bone in springBonesLod1) bone.Reload();
            var buffers = BoneTransforms;
            var data = BoneData;
            for (int i = 0; i < springBones.Count; i++)
            {
                var bone = springBones[i];
                var tr = bone.TransformCache;
                var buffer = buffers[i];
                if (bone.child) buffer.PreviousTipPosition = buffer.CurrentTipPosition = bone.child.position / parentScale;
                buffer.Position = tr.position / parentScale;
                buffer.Rotation = tr.rotation;
                buffer.LocalRotation = tr.localRotation;
                buffers[i] = buffer;
                var item = data[i];
                item.LocalPosition = tr.localPosition;
                item.BaseLocalRotation = bone.LocalRotation;
                item.BaseGlobalRotation = bone.GlobalRotation;
                data[i] = item;
            }
        }

        public bool HairEnabled
        {
            // RVA: 0x1530460
            get => hairEnabled;
            // RVA: 0x1530468
            set
            {
                if (hairEnabled == value) return;
                hairEnabled = value;
                RefreshBones();
            }
        }

        public bool Paused
        {
            // RVA: 0x153049C
            get => paused;
            // RVA: 0x152F700
            set
            {
                paused = value;
                if (enabledJobSys)
                {
                    if (paused) SpringJobMgr.RemoveSpingMgr(index);
                    else SpringJobMgr.AddSpingMgr(index);
                }
                if (!paused) updateBone = true;
            }
        }

        public bool EnableLod
        {
            // RVA: 0x15304A4
            get => enableLod;
            // RVA: 0x15304AC
            set => enableLod = value;
        }

        // RVA: 0x15304B8
        public void ChangeJobMode()
        {
            enabledJobSys = !enabledJobSys;
            Initialize();
        }

        // RVA: 0x15304C8
        public List<SpringBone> SpringBones => springBones;

        // RVA: 0x15304D0
        public List<SpringBone> SpringBonesLod1 => springBonesLod1;

        // RVA: 0x15304D8
        public void CheckGizmos(bool flag)
        {
            foreach (var b in springBones) b.debug = flag;
            foreach (var b in springBonesLod1) b.debug = flag;
            foreach (var c in springColliders) c.debug = flag;
        }

        // RVA: 0x15306CC
        public void CheckAngleGizmos(bool flag)
        {
            foreach (var b in springBones) b.enableAngleGizmos = flag;
            foreach (var b in springBonesLod1) b.enableAngleGizmos = flag;
        }

        // RVA: 0x153086C
        private SpringEffectProcess GetEffectProcess()
        {
            var process = GetComponent<SpringEffectProcess>();
            return process == null ? gameObject.AddComponent<SpringEffectProcess>() : process;
        }

        // RVA: 0x153092C
        public void ApplyWind(Vector3 rot, float power)
        {
            var process = GetEffectProcess();
            if (power > 0) process.ApplyWind(rot, power);
            else process.MisApplyWind();
        }

        // RVA: 0x1530994
        public void ApplyWind(SpringWindSetting setting)
        {
            ApplyWind(setting.direction, setting.power);
        }

        // RVA: 0x15309B0
        public void MisApplyWind()
        {
            var process = GetEffectProcess();
            if (process != null) process.MisApplyWind();
        }

        // RVA: 0x1530A40
        public void StartDisorder(float frequent)
        {
            GetEffectProcess().StartDisorder(frequent);
        }

        // RVA: 0x152FD20
        public void CheckScaleChange()
        {
            if (Mathf.Abs(parentScale - transform.lossyScale.x) > SCALE_CHANGE_SPLIT)
            {
                parentScale = transform.lossyScale.x;
                updateBone = true;
            }
        }

        // RVA: 0x1530A6C
        private void OnDestroy()
        {
            if (!enabledJobSys) return;
            SpringJobMgr.RemoveSpingMgr(index);
            DisposeNaArray();
        }

        // RVA: 0x152FC00
        private unsafe void ApplyTransformMainThread()
        {
            int count = springBones.Count;
            int before = noneSetTime;
            var buffers = (SpringBoneTransformBuffer*)NativeArrayUnsafeUtility.GetUnsafePtr(BoneTransforms);
            for (int i = 0; i < count; i++)
            {
                if (buffers[i].IsSetted) continue;
                noneSetTime = before + 1;
                springBones[i].TransformCache.rotation = buffers[i].Rotation;
            }
            if (noneSetTime >= maxUnSetFrames)
            {
                useMainThreadTrsSet = true;
                noneSetTime = maxUnSetFrames;
            }
            else if (noneSetTime == before) noneSetTime = 0;
        }

        // RVA: 0x152FDE4
        private unsafe void ApplyTransform()
        {
            var data = (SpringBoneData*)NativeArrayUnsafeUtility.GetUnsafePtr(BoneData);
            var buffers = (SpringBoneTransformBuffer*)NativeArrayUnsafeUtility.GetUnsafePtr(BoneTransforms);
            int count = springBones.Count;
            for (int i = 0; i < count; i++)
            {
                var bone = springBones[i];
                var tr = bone.TransformCache;
                var parent = tr.parent;
                buffers[i].ParentPosition = parent.position / parentScale;
                buffers[i].ParentRotation = parent.rotation;
                buffers[i].LocalRotation = tr.localRotation;
                buffers[i].Rotation = tr.rotation;
                buffers[i].Position = tr.position / parentScale;
                buffers[i].IsSetted = false;
                data[i].ExternalForce = bone.externalForce;
                data[i].EffectForce = bone.effectForce;
            }
            if (enableLod)
            {
                for (int j = 0; j < springBonesLod1.Count; j++)
                {
                    int i = springBones.Count + j;
                    var bone = springBonesLod1[j];
                    var tr = bone.TransformCache;
                    var parent = tr.parent;
                    buffers[i].ParentPosition = parent.position / parentScale;
                    buffers[i].ParentRotation = parent.rotation;
                    buffers[i].LocalRotation = tr.localRotation;
                    buffers[i].Rotation = tr.rotation;
                    buffers[i].Position = tr.position / parentScale;
                    data[i].ExternalForce = bone.externalForce;
                    data[i].EffectForce = bone.effectForce;
                }
            }
            var colliderBuffers = (SpringColliderTransformBuffer*)NativeArrayUnsafeUtility.GetUnsafePtr(ColliderTransforms);
            int colliderCount = springColliders.Length;
            for (int i = 0; i < colliderCount; i++)
            {
                var tr = springColliders[i].TransformCache;
                if (tr == null) continue;
                float scale = 1f / parentScale;
                colliderBuffers[i].GlobalMatrix = Matrix4x4.Scale(new Vector3(scale, scale, scale)) * tr.localToWorldMatrix;
            }
        }

        // RVA: 0x152D654
        public void SetSpringBonesIndex()
        {
            foreach (var b in springBones)
            {
                b.ParentIndex = b.ChildIndex = b.SiblingIndex = -1;
                for (short i = 0; i < springBones.Count; i++)
                {
                    string candidate = springBones[i].name;
                    if (b.transform.parent && b.transform.parent.name.Equals(candidate)) b.ParentIndex = i;
                    if (b.child && b.child.name.Equals(candidate)) b.ChildIndex = i;
                    if (b.sibling != null && b.sibling.name.Equals(candidate)) b.SiblingIndex = i;
                }
            }
        }

        // RVA: 0x152D9D0
        public void SetSpringColliderIndex()
        {
            foreach (var c in springColliders)
            {
                c.SiblingIndex = -1;
                if (c.sibling == null) continue;
                for (int i = 0; i < springColliders.Length; i++)
                    if (c.sibling.name.Equals(springColliders[i].name)) c.SiblingIndex = i;
            }
        }

        // RVA: 0x152DB04
        private void DisposeNaArray()
        {
            var handle = SpringJobMgr.GetHandlerByIndex(index);
            if (handle.HasValue) handle.Value.Complete();
            if (BoneData.IsCreated) BoneData.Dispose();
            if (BoneTransforms.IsCreated) BoneTransforms.Dispose();
            if (ColliderData.IsCreated) ColliderData.Dispose();
            if (ColliderTransforms.IsCreated) ColliderTransforms.Dispose();
            if (transformArray.isCreated) transformArray.Dispose();
        }

        // RVA: 0x152DCF0
        private unsafe bool SetSpringBones(List<SpringBone> bones, List<SpringBone> lodBones)
        {
            int count = bones.Count;
            if (enableLod)
            {
                if (lodBones == null) enableLod = false;
                else count += lodBones.Count;
            }
            BoneData = new NativeArray<SpringBoneData>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
            BoneTransforms = new NativeArray<SpringBoneTransformBuffer>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
            transforms = new Transform[count];
            // 0x152DDF0 / 0x152DE0C：原始初始化通过 GetUnsafeReadOnlyPtr 返回的地址写入。
            var data = (SpringBoneData*)NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr(BoneData);
            var buffers = (SpringBoneTransformBuffer*)NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr(BoneTransforms);
            bool retry = false;
            for (int i = 0; i < bones.Count; i++)
            {
                var b = bones[i];
                if (b.TransformCache == null || b.TransformCache.parent == null)
                {
                    b.isDestroyed = retry = true;
                    continue;
                }
                if (b.child != null)
                {
                    buffers[i].PreviousTipPosition = b.child.position / parentScale;
                    buffers[i].CurrentTipPosition = b.child.position / parentScale;
                }
                b.SetTransformCache();
                b.SetBoneColliderBits();
                var tr = b.TransformCache;
                buffers[i].ParentPosition = tr.parent.position / parentScale;
                buffers[i].ParentRotation = tr.parent.rotation;
                buffers[i].Position = tr.position / parentScale;
                buffers[i].Rotation = tr.rotation;
                buffers[i].LocalRotation = tr.localRotation;
                buffers[i].ParentIndex = b.ParentIndex;
                data[i].LocalPosition = tr.localPosition;
                data[i].BaseLocalRotation = b.LocalRotation;
                data[i].BaseGlobalRotation = b.GlobalRotation;
                SetSpringBoneData(data + i, b);
                transforms[i] = b.TransformCache;
            }
            if (enableLod)
            {
                for (int j = 0; j < lodBones.Count; j++)
                {
                    int i = bones.Count + j;
                    var b = lodBones[j];
                    if (b.child != null)
                    {
                        buffers[i].PreviousTipPosition = b.child.position / parentScale;
                        buffers[i].CurrentTipPosition = b.child.position / parentScale;
                    }
                    b.SetTransformCache();
                    b.SetBoneColliderBits();
                    var tr = b.TransformCache;
                    buffers[i].ParentPosition = tr.parent.position / parentScale;
                    buffers[i].ParentRotation = tr.parent.rotation;
                    buffers[i].Position = tr.position / parentScale;
                    buffers[i].Rotation = tr.rotation;
                    buffers[i].LocalRotation = tr.localRotation;
                    buffers[i].ParentIndex = b.ParentIndex;
                    data[i].LocalPosition = tr.localPosition;
                    data[i].BaseLocalRotation = b.LocalRotation;
                    data[i].BaseGlobalRotation = b.GlobalRotation;
                    SetSpringBoneData(data + i, b);
                    transforms[bones.Count + j] = b.TransformCache;
                }
            }
            transformArray = new TransformAccessArray(transforms);
            return retry;
        }

        // RVA: 0x1530AF4
        private unsafe void SetSpringBoneData(SpringBoneData* dest, SpringBone src)
        {
            dest->ParentIndex = src.ParentIndex;
            dest->ChildIndex = src.ChildIndex;
            dest->SiblingIndex = src.SiblingIndex;
            dest->BoneLength = Vector3.Distance(src.TransformCache.position, src.child.position);
            dest->BoneAxis = src.boneAxis;
            dest->Radius = src.radius;
            dest->StiffnessForce = src.stiffnessForce;
            dest->DragForce = src.dragForce;
            dest->ExternalForce = src.externalForce;
            dest->EffectForce = src.effectForce;
            dest->LowRotationLimit = src.lowRotationLimit;
            dest->HighRotationLimit = src.highRotationLimit;
            dest->ColliderIndexBit = src.ColliderBits;
            dest->IsHair = src.IsHair;
            dest->IsBreast = src.IsBreast;
            dest->CollisionRes = src.currentResult;
            dest->enableRotationLimit = src.enableRotationLimit;
            dest->SkirtZLimit = src.SkirtZLimit;
            dest->ColliderCount = (ushort)(src.colliderIDs?.Length ?? 0);
        }

        // RVA: 0x152E88C
        private void SetSpringColliders(SpringCollider[] colliders)
        {
            var data = ColliderData = new NativeArray<SpringColliderData>(colliders.Length, Allocator.Persistent);
            var buffers = ColliderTransforms = new NativeArray<SpringColliderTransformBuffer>(colliders.Length, Allocator.Persistent);
            for (int i = 0; i < colliders.Length; i++)
            {
                var c = colliders[i];
                float siblingRadius = c.sibling != null ? c.sibling.radius : 0f;
                c.SetTransformCache();
                buffers[i] = new SpringColliderTransformBuffer
                {
                    GlobalMatrix = Matrix4x4.Scale(Vector3.one / parentScale) * c.TransformCache.localToWorldMatrix
                };
                var item = new SpringColliderData();
                unsafe { SetSpringColliderData(&item, c, siblingRadius); }
                data[i] = item;
            }
        }

        // RVA: 0x1530CAC
        private unsafe void SetSpringColliderData(SpringColliderData* dest, SpringCollider src, float siblingRadius)
        {
            dest->Radius = src.radius;
            dest->Offset = src.offset;
            dest->SiblingIndex = src.SiblingIndex;
            dest->SiblingRadius = siblingRadius;
            dest->CompareBit = src.CompareBit;
        }

        public NativeArray<SpringBoneTransformBuffer> BoneTransforms
        {
            // RVA: 0x1530D04
            get;
            // RVA: 0x1530D10
            set;
        }

        public NativeArray<SpringBoneData> BoneData
        {
            // RVA: 0x1530D18
            get;
            // RVA: 0x1530D24
            private set;
        }

        public NativeArray<SpringColliderTransformBuffer> ColliderTransforms
        {
            // RVA: 0x1530D2C
            get;
            // RVA: 0x1530D38
            set;
        }

        public NativeArray<SpringColliderData> ColliderData
        {
            // RVA: 0x1530D40
            get;
            // RVA: 0x1530D4C
            private set;
        }

        // RVA: 0x1530D54
        public SpringManager()
        {
            DebugEnabled = true;
            DebugGizmoType = DebugType.HairOnly;
            enabledJobSys = true;
            maxUnSetFrames = 5;
            index = -1;
            autoPaused = true;
            originSpringBones = new List<SpringBone>();
            springBones = new List<SpringBone>();
            springBonesLod1 = new List<SpringBone>();
            parentScale = 1f;
            hairEnabled = true;
        }

        // RVA: 0x1530E34
        static SpringManager()
        {
            SB_TARGET_FR = 30;
            lengthLimitMax = 1f;
        }
    }
}
