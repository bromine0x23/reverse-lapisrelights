using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Tween
{
    public class TweenWorker : MonoBehaviour
    {
        private static TweenWorker instance;
        private static Action<IMovement, Exception> tweenUpdateExceptionCallback;
        private static bool iteratingOnUpdate;

        private readonly HashSet<IMovement> movements = new HashSet<IMovement>();            // 0x18
        private readonly HashSet<IMovement> movementsToBeAdded = new HashSet<IMovement>();  // 0x20
        private readonly HashSet<IMovement> movementsToBeRemoved = new HashSet<IMovement>(); // 0x28

        // RVA: 0x1ECC0B8
        protected static TweenWorker Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("TweenWorker");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    instance = go.AddComponent<TweenWorker>();
                }
                return instance;
            }
        }

        // RVA: 0x1ECC1FC
        public IEnumerable<IMovement> Movements => movements;

        // RVA: 0x1ECC260
        public int Count => movements.Count;

        // RVA: 0x1ECC2B4 / 0x1ECC304
        public static Action<IMovement, Exception> TweenUpdateExceptionCallback
        {
            get => tweenUpdateExceptionCallback;
            set => tweenUpdateExceptionCallback = value;
        }

        // RVA: 0x1ECC358
        public static void Add(IMovement movement)
        {
            if (movement == null) return;
            var worker = Instance;
            if (iteratingOnUpdate) worker.movementsToBeAdded.Add(movement);
            else worker.movements.Add(movement);
        }

        // RVA: 0x1ECC3DC
        public static void RewindAll()
        {
            if (instance == null) return;
            foreach (var movement in instance.movements)
            {
                if (movement is ITween tween) tween.Rewind();
            }
        }

        // RVA: 0x1ECC6B8
        public static void PauseAll()
        {
            if (instance == null) return;
            foreach (var movement in instance.movements) movement.Pause();
        }

        // RVA: 0x1ECC98C
        public static void ResumeAll()
        {
            if (instance == null) return;
            foreach (var movement in instance.movements) movement.Resume();
        }

        // RVA: 0x1ECCC60
        public static void KillAll()
        {
            if (instance == null) return;
            foreach (var movement in instance.movements) movement.Kill();
        }

        // RVA: 0x1ECCF34
        public static void CompleteAll()
        {
            if (instance == null) return;
            foreach (var movement in instance.movements) movement.Complete();
        }

        // RVA: 0x1ECD208
        public static void Destroy()
        {
            if (instance == null) return;
            UnityEngine.Object.Destroy(instance.gameObject);
            instance = null;
        }

        // RVA: 0x1ECD3A4
        public static void SetDontDestroy()
        {
            if (instance != null) UnityEngine.Object.DontDestroyOnLoad(instance.gameObject);
        }

        // RVA: 0x1ECD314
        private void ClearTweens()
        {
            movements.Clear();
            movementsToBeAdded.Clear();
            movementsToBeRemoved.Clear();
        }

        // RVA: 0x1ECD414
        protected virtual void Update()
        {
            iteratingOnUpdate = true;
            float deltaTime = Time.deltaTime;
            foreach (var movement in movements)
            {
                try
                {
                    movement.Update(deltaTime);
                }
                catch (Exception exception)
                {
                    tweenUpdateExceptionCallback?.Invoke(movement, exception);
                }
                if (movement.State == TweenState.Done) movementsToBeRemoved.Add(movement);
            }
            iteratingOnUpdate = false;

            foreach (var movement in movementsToBeAdded) movements.Add(movement);
            movementsToBeAdded.Clear();
            foreach (var movement in movementsToBeRemoved) movements.Remove(movement);
            movementsToBeRemoved.Clear();
        }

        // RVA: 0x1ECDA84
        protected virtual void OnDestroy()
        {
            instance = null;
            ClearTweens();
        }

        // RVA: 0x1ECDAE4
        public TweenWorker() { }
    }
}
