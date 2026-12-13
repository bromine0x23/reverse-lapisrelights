using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.ARFoundation;

namespace AR
{
    public class ARUI : ModuleManager
    {
        public enum ARStep { none = 0, Detected = 1, Put = 2 }

        public PlaceOnPlane placeOnPlane;
        public ARStep step;
        public UnityEvent OnPut;
        public UnityEvent OnSet;
        public UnityEvent OnStart;
        private ARStep _step;

        // RVA: 0x162ACB8
        private void Update()
        {
            if (placeOnPlane)
            {
                switch (step)
                {
                    case ARStep.none:
                        if (placeOnPlane && placeOnPlane.planeDetected) step = ARStep.Detected;
                        break;
                    case ARStep.Detected:
                        if (placeOnPlane && placeOnPlane.spawnedObject && placeOnPlane.spawnedObject.activeSelf)
                        {
                            step = ARStep.Put;
                            OnPut.Invoke();
                        }
                        break;
                    case ARStep.Put:
                        if (!placeOnPlane.spawnedObject.activeSelf)
                        {
                            step = ARStep.Detected;
                            OnSet.Invoke();
                        }
                        break;
                }
            }

            if (_step == step) return;
            AREvents.OnARStepChanged.Dispatch((int)step);
            _step = step;
        }

        // RVA: 0x162AEB0
        private void Start() => OnStart.Invoke();

        // RVA: 0x162AECC
        public void SetState(int step) => this.step = (ARStep)step;

        // RVA: 0x162AED4
        public void ShowVisualARPlane() => SetPlaneVisuals(true);

        // RVA: 0x162B234
        public void HideVisualARPlane() => SetPlaneVisuals(false);

        // [推断] 两段循环仅 enabled 的常量不同，合并为私有辅助方法。
        private static void SetPlaneVisuals(bool visible)
        {
            foreach (var plane in FindObjectsOfType<ARPlane>())
            {
                var renderer = plane.GetComponent<Renderer>();
                if (renderer) renderer.enabled = visible;
                plane.enabled = visible;
            }
            foreach (var manager in FindObjectsOfType<ARPlaneManager>()) manager.enabled = visible;
            foreach (var mesh in FindObjectsOfType<ARPlaneMeshVisualizer>()) mesh.enabled = visible;
            foreach (var line in FindObjectsOfType<LineRenderer>()) line.enabled = visible;
            foreach (var cloud in FindObjectsOfType<ARPointCloudParticleVisualizer>()) cloud.enabled = visible;
            foreach (var manager in FindObjectsOfType<ARPointCloudManager>()) manager.enabled = visible;
        }

        // RVA: 0x162B594
        public void MockPut()
        {
            placeOnPlane.DoPut(Vector2.zero);
            if (placeOnPlane.spawnedObject == null)
                placeOnPlane.spawnedObject = placeOnPlane.placedPrefab;
            placeOnPlane.spawnedObject.SetActive(true);
            placeOnPlane.spawnedObject.transform.position = Vector3.zero;
            Vector3 direction = placeOnPlane.WorldCamera.transform.position - placeOnPlane.spawnedObject.transform.position;
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            placeOnPlane.spawnedObject.transform.rotation = Quaternion.Euler(new Vector3(0f, facing.eulerAngles.y, 0f));
        }

        // RVA: 0x162B83C
        public ARUI() : base() { }
    }
}
