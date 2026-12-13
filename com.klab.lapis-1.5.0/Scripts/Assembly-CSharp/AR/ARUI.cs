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
        public void ShowVisualARPlane()
        {
            foreach (var plane in FindObjectsOfType<ARPlane>())
            {
                var renderer = plane.GetComponent<Renderer>();
                if (renderer) renderer.enabled = true;
                plane.enabled = true;
            }
            foreach (var manager in FindObjectsOfType<ARPlaneManager>()) manager.enabled = true;
            foreach (var mesh in FindObjectsOfType<ARPlaneMeshVisualizer>()) mesh.enabled = true;
            foreach (var line in FindObjectsOfType<LineRenderer>()) line.enabled = true;
            foreach (var cloud in FindObjectsOfType<ARPointCloudParticleVisualizer>()) cloud.enabled = true;
            foreach (var manager in FindObjectsOfType<ARPointCloudManager>()) manager.enabled = true;
        }

        // RVA: 0x162B234
        public void HideVisualARPlane()
        {
            foreach (var plane in FindObjectsOfType<ARPlane>())
            {
                var renderer = plane.GetComponent<Renderer>();
                if (renderer) renderer.enabled = false;
                plane.enabled = false;
            }
            foreach (var manager in FindObjectsOfType<ARPlaneManager>()) manager.enabled = false;
            foreach (var mesh in FindObjectsOfType<ARPlaneMeshVisualizer>()) mesh.enabled = false;
            foreach (var line in FindObjectsOfType<LineRenderer>()) line.enabled = false;
            foreach (var cloud in FindObjectsOfType<ARPointCloudParticleVisualizer>()) cloud.enabled = false;
            foreach (var manager in FindObjectsOfType<ARPointCloudManager>()) manager.enabled = false;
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
