// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine.Jobs;

namespace Physical.EditorDebug
{
    public class SpringManager : MonoBehaviour
    {
        public static int SB_TARGET_FR;
        private const string ROOT_BONE = "Bip001";
        private Transform rootTrs;
        private Vector3 prevRBPos;
        private Action updater;
        private int index;
        public bool enabledJobSys;
        public bool autoPaused;
        public bool SupportZLimit;
        public List<SpringBone> originSpringBones;
        public List<SpringBone> springBones;
        public List<SpringBone> springBonesLod1;
        public SpringCollider[] springColliders;
        public Quaternion hipQuaternion;
        public Vector3 hipPos;
        private static float lengthLimitMax;
        private Vector3 prevPos;
        public float parentScale;
        private const float SCALE_CHANGE_SPLIT = 0.05f;
        private bool enableLod;
        private bool updateBone;
        private bool paused;
        private bool isInitialized;
        private bool hairEnabled;
        private Transform[] transforms;
        private TransformAccessArray transformArray;

        // RVA: 0x19BD4E8
        private void Start()
        {
            if (springColliders == null || springColliders.Length == 0)
                springColliders = gameObject.GetComponentsInChildren<SpringCollider>();
            rootTrs = transform.Find(ROOT_BONE);
            prevRBPos = rootTrs.position;
            Initialize();
        }

        // RVA: 0x19BD9AC
        private void Awake()
        {
            index = GetHashCode();
        }

        // RVA: 0x19BD9D8
        private void OnEnable()
        {
            if (enabledJobSys) SpringJobMgr.AddSpingMgr(index);
        }

        // RVA: 0x19BDA58
        private void OnDisable()
        {
            if (enabledJobSys) SpringJobMgr.RemoveSpingMgr(index);
        }

        // RVA: 0x19BDAD8
        private void Update()
        {
            updater();
        }

        // RVA: 0x19BDAF4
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

        // RVA: 0x19BDC68
        private void SortSibling(SpringBone bone, List<SpringBone> result)
        {
            while (bone.sibling != null && !result.Contains(bone.sibling))
            {
                result.Add(bone.sibling);
                bone = bone.sibling;
            }
        }

        // RVA: 0x19BD5A0
        private void Initialize()
        {
            GetComponentsInChildren(true, originSpringBones);
            // RVA: 0x19C1800
            originSpringBones = originSpringBones.Where(b => !b.isDestroyed && b.child != null).ToList();
            // RVA: 0x19C1890
            springBones = hairEnabled ? originSpringBones : originSpringBones.Where(b => !b.IsHair).ToList();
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
                SetSpringBones(springBones, springBonesLod1);
                SetSpringColliders(springColliders);
                RelevantBoneJob();
                updater = UpdateJobSys;
            }
            else
            {
                RelevantBone();
                updater = UpdateSpring;
            }
            isInitialized = true;
        }

        // RVA: 0x19BFB80
        public void RefreshBones()
        {
            if (!isInitialized) return;
            // RVA: 0x19C18B0
            springColliders = gameObject.GetComponentsInChildren<SpringCollider>().Where(c => !c.isDestroyed).ToArray();
            Initialize();
        }

        // RVA: 0x19BFCDC
        private void UpdateSpring()
        {
            // [推断] 合并重置与位移检查的分支。
            if (updateBone)
            {
                updateBone = false;
                RelevantBone();
                return;
            }
            if (paused)
            {
                if (autoPaused) Paused = false;
                return;
            }
            bool reset = Vector3.Distance(transform.position, prevPos) > lengthLimitMax ||
                Vector3.Distance(rootTrs.position, prevRBPos) > lengthLimitMax;
            if (reset) RelevantBone();
            prevPos = transform.position;
            prevRBPos = rootTrs.position;
            if (reset) return;
            try
            {
                foreach (var bone in springBones) bone.UpdateSpringEx();
                if (enableLod)
                    foreach (var bone in springBonesLod1) bone.UpdateSpringEx();
            }
            catch (Exception)
            {
                RefreshBones();
            }
        }

        // RVA: 0x19C029C
        private void UpdateJobSys()
        {
            // [推断] 按完成句柄、重置标志及调度重载重组。
            if (paused)
            {
                if (autoPaused) Paused = false;
                return;
            }
            var handle = SpringJobMgr.GetHandlerByIndex(index);
            if (handle.HasValue)
            {
                if (!handle.Value.IsCompleted) return;
                handle.Value.Complete();
            }
            bool reset = Vector3.Distance(transform.position, prevPos) > lengthLimitMax ||
                Vector3.Distance(rootTrs.position, prevRBPos) > lengthLimitMax;
            if (reset) RelevantBoneJob();
            prevPos = transform.position;
            prevRBPos = rootTrs.position;
            CheckScaleChange();
            if (updateBone)
            {
                updateBone = false;
                RelevantBoneJob();
                reset = true;
            }
            ApplyTransform();
            var job = new SpringBoneJob
            {
                ColliderData = ColliderData, ColliderTransforms = ColliderTransforms,
                BoneData = BoneData, BoneTransforms = BoneTransforms,
                td = Time.unscaledDeltaTime * SB_TARGET_FR, IsRevant = reset
            };
            SpringJobMgr.AddJobAndSchedule(job, new ApplySpringBoneEditorJob { BoneTransforms = BoneTransforms }, transformArray, index);
        }

        // RVA: 0x19C0BF8
        private void UpdateSpringAttrOnly()
        {
            var buffers = BoneTransforms;
            for (int i = 0; i < springBones.Count; i++)
            {
                var child = springBones[i].child;
                if (!child) continue;
                var buffer = buffers[i];
                buffer.PreviousTipPosition = buffer.CurrentTipPosition = child.position / parentScale;
                buffers[i] = buffer;
            }
        }

        // RVA: 0x19BF818
        private void RelevantBone()
        {
            foreach (var bone in springBones) bone.SetUpBone();
            foreach (var bone in springBonesLod1) bone.SetUpBone();
            for (int i = 0; i < 20; i++)
            {
                foreach (var bone in springBones) bone.UpdateSpringEx();
                if (enableLod)
                    foreach (var bone in springBonesLod1) bone.UpdateSpringEx();
            }
        }

        // RVA: 0x19BF4A8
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
            // RVA: 0x19C0D88
            get => hairEnabled;
            // RVA: 0x19C0D90
            set
            {
                if (hairEnabled == value) return;
                hairEnabled = value;
                RefreshBones();
            }
        }

        public bool Paused
        {
            // RVA: 0x19C0DB4
            get => paused;
            // RVA: 0x19C01DC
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
            // RVA: 0x19C0DBC
            get => enableLod;
            // RVA: 0x19C0DC4
            set => enableLod = value;
        }

        // RVA: 0x19C0DD0
        public List<SpringBone> SpringBones => springBones;

        // RVA: 0x19C0DD8
        public List<SpringBone> SpringBonesLod1 => springBonesLod1;

        // RVA: 0x19C0DE0
        public void CheckGizmos(bool flag)
        {
            foreach (var b in springBones) b.debug = flag;
            foreach (var b in springBonesLod1) b.debug = flag;
            foreach (var c in springColliders) c.debug = flag;
        }

        // RVA: 0x19C0FD4
        public void CheckAngleGizmos(bool flag)
        {
            foreach (var b in springBones) b.enableAngleGizmos = flag;
            foreach (var b in springBonesLod1) b.enableAngleGizmos = flag;
        }

        // RVA: 0x19C1174
        private SpringEffectProcess GetEffectProcess()
        {
            var process = GetComponent<SpringEffectProcess>();
            return process == null ? gameObject.AddComponent<SpringEffectProcess>() : process;
        }

        // RVA: 0x19C1234
        public void ApplyWind(Vector3 rot, float power)
        {
            var process = GetEffectProcess();
            if (power > 0) process.ApplyWind(rot, power);
            else process.MisApplyWind();
        }

        // RVA: 0x19C129C
        public void ApplyWind(SpringWindSetting setting)
        {
            ApplyWind(setting.direction, setting.power);
        }

        // RVA: 0x19C12B8
        public void MisApplyWind()
        {
            var process = GetEffectProcess();
            if (process != null) process.MisApplyWind();
        }

        // RVA: 0x19C1348
        public void StartDisorder(float frequent)
        {
            GetEffectProcess().StartDisorder(frequent);
        }

        // RVA: 0x19C0678
        public void CheckScaleChange()
        {
            if (Mathf.Abs(parentScale - transform.lossyScale.x) > SCALE_CHANGE_SPLIT)
            {
                parentScale = transform.lossyScale.x;
                updateBone = true;
            }
        }

        // RVA: 0x19C1374
        private void OnDestroy()
        {
            if (!enabledJobSys) return;
            SpringJobMgr.RemoveSpingMgr(index);
            DisposeNaArray();
        }

        // RVA: 0x19C073C
        private void ApplyTransform()
        {
            // [推断] 两段 LOD 循环合并；通过局部副本回写 NativeArray。
            var data = BoneData;
            var buffers = BoneTransforms;
            int count = springBones.Count + (enableLod ? springBonesLod1.Count : 0);
            for (int i = 0; i < count; i++)
            {
                var bone = i < springBones.Count ? springBones[i] : springBonesLod1[i - springBones.Count];
                var tr = bone.TransformCache;
                var parent = tr.parent;
                var buffer = buffers[i];
                buffer.ParentPosition = parent.position / parentScale;
                buffer.ParentRotation = parent.rotation;
                buffer.LocalRotation = tr.localRotation;
                buffer.Rotation = tr.rotation;
                buffer.Position = tr.position / parentScale;
                buffers[i] = buffer;
                var item = data[i];
                item.ExternalForce = bone.externalForce;
                item.EffectForce = bone.effectForce;
                data[i] = item;
            }
            var colliderBuffers = ColliderTransforms;
            for (int i = 0; i < springColliders.Length; i++)
            {
                var tr = springColliders[i].TransformCache;
                if (tr == null) continue;
                colliderBuffers[i] = new SpringColliderTransformBuffer
                {
                    GlobalMatrix = Matrix4x4.Scale(Vector3.one / parentScale) * tr.localToWorldMatrix
                };
            }
        }

        // RVA: 0x19BDD50
        public void SetSpringBonesIndex()
        {
            // [推断] 编辑版按主列表和 LOD 列表顺序建立候选集合。
            foreach (var b in springBones.Concat(springBonesLod1))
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

        // RVA: 0x19BE130
        public void SetSpringColliderIndex()
        {
            foreach (var b in springBones)
                b.colliderIDs = new HashSet<SpringColliderID>(b.colliderIDs).ToArray();
            foreach (var c in springColliders)
            {
                foreach (SpringColliderID id in Enum.GetValues(typeof(SpringColliderID)))
                    if (c.name.Equals(id.ToString())) break;
                c.SiblingIndex = -1;
                if (c.sibling == null) continue;
                for (int i = 0; i < springColliders.Length; i++)
                    if (c.sibling.name.Equals(springColliders[i].name)) c.SiblingIndex = i;
            }
        }

        // RVA: 0x19BE7AC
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

        // RVA: 0x19BE998
        private void SetSpringBones(List<SpringBone> bones, List<SpringBone> lodBones)
        {
            // [推断] 用局部结构体代替直接写入 NativeArray 的指针。
            if (lodBones == null) enableLod = false;
            int count = bones.Count + (enableLod ? lodBones.Count : 0);
            var data = BoneData = new NativeArray<SpringBoneData>(count, Allocator.Persistent);
            var buffers = BoneTransforms = new NativeArray<SpringBoneTransformBuffer>(count, Allocator.Persistent);
            transforms = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                var b = i < bones.Count ? bones[i] : lodBones[i - bones.Count];
                var buffer = new SpringBoneTransformBuffer();
                if (b.child != null)
                {
                    buffer.PreviousTipPosition = b.child.position;
                    buffer.CurrentTipPosition = b.child.position;
                }
                b.SetTransformCache();
                b.SetBoneColliderBits();
                var tr = b.TransformCache;
                buffer.ParentPosition = tr.parent.position;
                buffer.ParentRotation = tr.parent.rotation;
                buffer.Position = tr.position;
                buffer.Rotation = tr.rotation;
                buffer.LocalRotation = tr.localRotation;
                buffers[i] = buffer;
                var item = new SpringBoneData
                {
                    LocalPosition = tr.localPosition, BaseLocalRotation = b.LocalRotation, BaseGlobalRotation = b.GlobalRotation
                };
                unsafe { SetSpringBoneData(&item, b); }
                data[i] = item;
                transforms[i] = tr;
            }
            transformArray = new TransformAccessArray(transforms);
        }

        // RVA: 0x19C13FC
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
            dest->IsSkirt = src.IsSkirt;
            dest->IsBreast = src.IsBreast;
            dest->CollisionRes = src.currentResult;
            if (src.colliderIDs != null) dest->ColliderCount = (ushort)src.colliderIDs.Length;
        }

        // RVA: 0x19BF28C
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
                    GlobalMatrix = c.TransformCache.localToWorldMatrix
                };
                var item = new SpringColliderData();
                unsafe { SetSpringColliderData(&item, c, siblingRadius); }
                data[i] = item;
            }
        }

        // RVA: 0x19C15BC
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
            // RVA: 0x19C1614
            get;
            // RVA: 0x19C1620
            set;
        }

        public NativeArray<SpringBoneData> BoneData
        {
            // RVA: 0x19C1628
            get;
            // RVA: 0x19C1634
            private set;
        }

        public NativeArray<SpringColliderTransformBuffer> ColliderTransforms
        {
            // RVA: 0x19C163C
            get;
            // RVA: 0x19C1648
            set;
        }

        public NativeArray<SpringColliderData> ColliderData
        {
            // RVA: 0x19C1650
            get;
            // RVA: 0x19C165C
            private set;
        }

        // RVA: 0x19C1664
        public SpringManager()
        {
            index = -1;
            autoPaused = true;
            originSpringBones = new List<SpringBone>();
            springBones = new List<SpringBone>();
            springBonesLod1 = new List<SpringBone>();
            parentScale = 1f;
            hairEnabled = true;
        }

        // RVA: 0x19C1730
        static SpringManager()
        {
            SB_TARGET_FR = 30;
            lengthLimitMax = 1f;
        }
    }
}
