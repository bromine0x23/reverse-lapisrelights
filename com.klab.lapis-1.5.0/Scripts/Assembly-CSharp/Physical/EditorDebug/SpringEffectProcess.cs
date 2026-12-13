// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;

namespace Physical.EditorDebug
{
    public class SpringEffectProcess : MonoBehaviour
    {
        private enum EftStatus { NORMAL = 0, STOPING = 1 }

        private const float DEFAULT_DISPOWER = 0.05f;
        private SpringManager mgr;
        private Vector3 windRot;
        private float windPower;
        private bool enabledWind;
        private float currTime;
        private float timeToStop;
        private float stopDur;
        private bool enabledDisorder;
        private int direction;
        private float timeToDisOrder;
        private float timeDetalTotal;
        private Vector3 lastDisForce;
        private Vector3 lastForce;
        private float transFrame;
        private const float WAIT_FRAME = 30;
        private SpringEffectProcess.EftStatus state;

        // RVA: 0x19BCA14
        private void Start()
        {
            mgr = GetComponent<SpringManager>();
            if (mgr == null) throw new Exception("SpringManager cannot be founded");
        }

        // RVA: 0x19BCAE0
        public float disPower => windPower <= 0 ? DEFAULT_DISPOWER : windPower;

        // RVA: 0x19BCAF8
        private void Update()
        {
            try
            {
                Vector3 force = Vector3.zero;
                if (enabledWind || windPower > 0)
                {
                    if (!enabledWind) windPower -= 0.01f;
                    force = windRot * (Mathf.PerlinNoise(Time.time, 0) * windPower);
                }
                else CheckDisabled();

                if (enabledDisorder)
                {
                    if (isChangedForce())
                    {
                        timeDetalTotal += Time.deltaTime * direction;
                        float phase = timeDetalTotal * timeToDisOrder;
                        lastDisForce = new Vector3(Mathf.Sin(phase), Mathf.Sin(phase) * 0.5f, Mathf.Cos(phase));
                    }
                    force += lastDisForce * (Mathf.PerlinNoise(Time.time, 0) * disPower);
                }
                else CheckDisabled();

                if (transFrame > 0)
                    force = Vector3.Lerp(lastForce, force, (WAIT_FRAME - transFrame--) / WAIT_FRAME);
                int count = mgr.springBones.Count;
                for (int i = 0; i < count; i++)
                    if (!mgr.springBones[i].IsBreast) mgr.springBones[i].effectForce = force;
                lastForce = force;
            }
            catch (Exception)
            {
                try
                {
                    int count = mgr.springBones.Count;
                    for (int i = 0; i < count; i++)
                        if (!mgr.springBones[i].IsBreast) mgr.springBones[i].effectForce = Vector3.zero;
                }
                catch (Exception) { /* [推断] 清理中断后仍销毁组件。 */ }
                DestroyImmediate(this);
            }
        }

        // RVA: 0x19BD288
        public void ApplyWind(Vector3 rot, float power)
        {
            windRot = rot;
            if (transFrame <= 0) transFrame = WAIT_FRAME;
            windPower = Mathf.Max(0f, Mathf.Min(power / 10f, 0.1f));
            enabledWind = true;
        }

        // RVA: 0x19BD360
        public void MisApplyWind()
        {
            enabledWind = false;
        }

        // RVA: 0x19BD210
        private bool isChangedForce()
        {
            float elapsed = Time.time - currTime;
            if (state == EftStatus.NORMAL)
            {
                if (elapsed <= timeToStop) return true;
                SetRand();
                state = EftStatus.STOPING;
                return false;
            }
            if (elapsed <= stopDur) return false;
            SetRand();
            state = EftStatus.NORMAL;
            return true;
        }

        // RVA: 0x19BD368
        private void SetRand()
        {
            currTime = Time.time;
            timeToStop = Mathf.Lerp(1f, 3f, UnityEngine.Random.Range(0f, 1f)) / timeToDisOrder;
            stopDur = Mathf.Lerp(0f, 1f, UnityEngine.Random.Range(0f, 1f)) / timeToDisOrder;
            direction = UnityEngine.Random.Range(0f, 1f) <= 0.5f ? -1 : 1;
        }

        // RVA: 0x19BD468
        public void StartDisorder(float frequent)
        {
            if (frequent != 0)
            {
                timeToDisOrder = frequent;
                if (transFrame <= 0) transFrame = WAIT_FRAME;
                SetRand();
            }
            enabledDisorder = frequent != 0;
        }

        // RVA: 0x19BD180
        private void CheckDisabled()
        {
            if (!enabledDisorder && !enabledWind && windPower <= 0) DestroyImmediate(this);
        }

        // RVA: 0x19BD4C4
        public void StopDisorder()
        {
            enabledDisorder = false;
        }

        // RVA: 0x19BD4CC
        public SpringEffectProcess()
        {
            stopDur = 1f;
            direction = 1;
            timeToDisOrder = 1f;
        }
    }
}
