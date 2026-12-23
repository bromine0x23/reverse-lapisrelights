using System;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jigbox.Components
{
    // Attribute generator RVA: 0x1152764
    [RequireComponent(typeof(RaycastArea))]
    [DisallowMultipleComponent]
    public class Carousel : DragBehaviour
    {
        public enum CarouselLoopType
        {
            None = 0,
            Loop = 1
        }

        public class CarouselChangeIndexDelegate : EventDelegate<int>
        {
            // RVA: 0x1E11474
            public CarouselChangeIndexDelegate(EventDelegate<int>.Callback eventDelegate)
                : base(eventDelegate) { }
        }

        protected static readonly float DefaultAutoScrollIntervalValue;
        protected static readonly int InitShowIndexValue;
        protected static readonly int MinimumUnitOfLoopCellCount;

        [SerializeField] protected GridLayoutGroup cellLayoutGroup; // 0x20
        [SerializeField] protected CarouselTransitionBase transitionComponent; // 0x28
        [SerializeField] protected BulletControllerBase bulletController; // 0x30
        [SerializeField] protected CarouselLoopType loopType = CarouselLoopType.Loop; // 0x38
        [SerializeField] protected float autoScrollInterval = DefaultAutoScrollIntervalValue; // 0x3C
        protected bool isSelectCell; // 0x40
        protected int showIndex = InitShowIndexValue; // 0x44
        protected int currentIndex; // 0x48
        protected int cellCount; // 0x4C
        protected CarouselViewBase view; // 0x50
        protected CarouselModel model; // 0x58
        protected float autoScrollWaitTime; // 0x60
        protected int prevInputCount; // 0x64
        [SerializeField] private DelegatableList onChangeIndexDelegates = new DelegatableList(); // 0x68
        [SerializeField] private DelegatableList onCompleteTransitionDelegates = new DelegatableList(); // 0x70
        protected IInstanceProvider<GameObject> cellProvider; // 0x78
        protected IInstanceDisposer<GameObject> cellDisposer = new CarouselInstanceDisposer(); // 0x80

        // RVA: 0x1E0FDC4
        public GridLayoutGroup CellLayoutGroup => cellLayoutGroup;
        // RVA: 0x1E0FDCC
        public Transform ContentTransform => cellLayoutGroup.transform;
        // RVA: 0x1E0FDE8
        public CarouselTransitionBase TransitionBase => transitionComponent;
        // RVA: 0x1E0FDF0
        public BulletControllerBase BulletController => bulletController;
        // RVA: 0x1E0FDF8
        public CarouselLoopType LoopType => loopType;
        // RVA: 0x1E0FE00
        public virtual bool IsLoop => loopType == CarouselLoopType.Loop;
        // RVA: 0x1E0FE10
        public virtual bool CanLoop => ContentTransform.childCount >= MinimumUnitOfLoopCellCount;
        // RVA: 0x1E0FEAC
        public virtual bool IsAutoScroll => autoScrollInterval > 0f;
        // RVA: 0x1E0FEBC
        public virtual int ShowIndex => IsTransition ? showIndex : CurrentIndex;

        public virtual int CurrentIndex
        {
            // RVA: 0x1E0FF0C
            get => currentIndex;
            // RVA: 0x1E0FF14
            protected set
            {
                if (CellCount <= 0)
                {
                    currentIndex = 0;
                    return;
                }
                int index = model.ValidateIndex(value);
                if (currentIndex == index) return;
                currentIndex = index;
                OnChangeIndex();
            }
        }

        // RVA: 0x1E0FFF0
        public virtual int CellCount => cellCount;
        // RVA: 0x1E0FFF8
        public DelegatableList OnChangeIndexDelegates => onChangeIndexDelegates;
        // RVA: 0x1E10000
        public DelegatableList OnCompleteTransitionDelegates => onCompleteTransitionDelegates;

        public virtual IInstanceProvider<GameObject> CellProvider
        {
            // RVA: 0x1E10008
            get => cellProvider;
            // RVA: 0x1E10010
            set => cellProvider = value;
        }

        public virtual IInstanceDisposer<GameObject> CellDisposer
        {
            // RVA: 0x1E10018
            get => cellDisposer;
            // RVA: 0x1E10020
            set => cellDisposer = value;
        }

        public virtual bool DisableScroll
        {
            // RVA: 0x1E10028
            get;
            // RVA: 0x1E10030
            set;
        }

        // RVA: 0x1E1003C
        public virtual bool IsTransition => showIndex != InitShowIndexValue;

        // RVA: 0x1E100B4
        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (DisableScroll) return;
            isSelectCell = true;
            StopTransition();
        }

        // RVA: 0x1E10108
        public override void OnBeginDrag(PointerEventData eventData)
        {
            // 尾调用 get_DisableScroll，只读取虚属性。
            _ = DisableScroll;
        }

        // RVA: 0x1E10118
        public override void OnDrag(PointerEventData eventData)
        {
            if (DisableScroll) return;
            isSelectCell = true;
            Vector2 delta = eventData.delta;
            if (!IsLoop)
            {
                if (view.CheckDeltaPrevVector(delta))
                    delta = view.GetValidDeltaPrev(delta);
                else if (view.CheckDeltaNextVector(delta))
                    delta = view.GetValidDeltaNext(delta);
            }
            CurrentIndex += view.MoveContentByDelta(delta);
        }

        // RVA: 0x1E10368
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (!DisableScroll) ResetAutoScrollWaitTime();
        }

        // RVA: 0x1E103B4
        public virtual void Relayout()
        {
            cellCount = ContentTransform.childCount;
            currentIndex = 0;
            ContentTransform.localPosition = Vector3.zero;
            if (cellCount < MinimumUnitOfLoopCellCount && IsLoop)
            {
                Debug.LogError("Can't to set 'LoopType.Loop' because not enough cell count!");
                loopType = CarouselLoopType.None;
            }

            model.CreateView(ref view);
            view.Initialize(new CarouselViewProperty(this));
            if (transitionComponent != null)
            {
                transitionComponent.StopTransition();
                transitionComponent.Initialize(this, view);
            }
            if (bulletController != null) bulletController.Relayout();

            currentIndex = model.GetStartCellIndex();
            Vector3 amount = view.GetAmountOfMovement(currentIndex);
            CurrentIndex += view.MoveContentByDelta(amount);
            if (!IsLoop) view.InitNoLoopViewData();
            ResetAutoScrollWaitTime();
        }

        // RVA: 0x1E10924
        public virtual void Relayout(bool isLoop)
        {
            if (view != null && IsLoop)
                ShowCellAt(model.GetStartCellIndex(), false);
            view = null;
            loopType = isLoop ? CarouselLoopType.Loop : CarouselLoopType.None;
            Relayout();
        }

        // RVA: 0x1E109AC
        public virtual void ShowCellAt(int index, bool isAnimation = true)
        {
            if (isAnimation && (DisableScroll || isSelectCell)) return;
            if (CellCount < 1) return;
            if (!IsLoop) index = model.ValidateIndex(index);
            if (index == CurrentIndex) return;

            ResetAutoScrollWaitTime();
            Vector3 amount = view.GetContentMoveAmountByOffsetIndex(GetNearOffsetIndex(index));
            if (isAnimation)
            {
                if (!IsTransition) showIndex = CurrentIndex;
                CurrentIndex = index;
                transitionComponent.MoveContent(amount);
            }
            else
            {
                CurrentIndex += view.MoveContentByDelta(amount);
            }
        }

        // RVA: 0x1E10BB4
        public virtual void ChangeNextCell() => ShowCellAt(CurrentIndex + 1, true);
        // RVA: 0x1E10BF8
        public virtual void ChangePrevCell() => ShowCellAt(CurrentIndex - 1, true);

        // RVA: 0x1E10C3C
        public virtual void OnCompleteTransition()
        {
            showIndex = InitShowIndexValue;
            ResetAutoScrollWaitTime();
            isSelectCell = false;
            if (onCompleteTransitionDelegates.Count > 0)
                onCompleteTransitionDelegates.Execute();
        }

        // RVA: 0x1E10CF8
        public virtual bool AddCell(GameObject obj)
        {
            if (obj == null || view != null) return false;
            obj.transform.SetParent(ContentTransform, false);
            return true;
        }

        // RVA: 0x1E10DD0
        public virtual bool AddCell(Func<GameObject> generator)
        {
            if (generator == null || view != null) return false;
            generator().transform.SetParent(ContentTransform, false);
            return true;
        }

        // RVA: 0x1E10E88
        public virtual bool AddCell()
        {
            if (cellProvider == null || view != null) return false;
            cellProvider.Generate().transform.SetParent(ContentTransform, false);
            return true;
        }

        // RVA: 0x1E10F8C
        public virtual void RemoveAllCell()
        {
            for (int i = ContentTransform.childCount - 1; i >= 0; i--)
                cellDisposer.Dispose(ContentTransform.GetChild(i).gameObject);
            cellCount = 0;
            view = null;
        }

        // RVA: 0x1E110B8
        public virtual int GetNearOffsetIndex(int index) => model.GetNearOffsetIndex(index);

        // RVA: 0x1E111D4
        public virtual void StopTransition()
        {
            if (transitionComponent != null) transitionComponent.StopTransition();
            if (showIndex == InitShowIndexValue) return;
            CurrentIndex = showIndex;
            showIndex = InitShowIndexValue;
        }

        // RVA: 0x1E112E4
        public virtual void OnMoveFromTransition(Vector3 to)
        {
            showIndex += view.MoveContentByDelta(to);
        }

        // RVA: 0x1E11328
        public bool AddCompleteTransitionEvent(DelegatableObject.Callback callback)
        {
            var item = new DelegatableObject();
            item.SetEvent(callback);
            onCompleteTransitionDelegates.Add(item);
            return true;
        }

        // RVA: 0x1E113C0
        public bool AddChangeIndexEvent(EventDelegate<int>.Callback callback)
        {
            var item = new DelegatableObject();
            item.SetEvent(new CarouselChangeIndexDelegate(callback));
            onChangeIndexDelegates.Add(item);
            return true;
        }

        // RVA: 0x1E114D4
        protected virtual void Initialize()
        {
            model = new CarouselModel(new CarouselModelProperty(this));
            transitionComponent = transitionComponent ?? gameObject.AddComponent<BasicCarouselTransition>();
            if (bulletController != null) bulletController.Initialize(this);
        }

        // RVA: 0x1E11644
        protected virtual void CenteringContent()
        {
            if (CellCount < 1) return;
            Vector3 amount = view.DistanceToCenteringPosition();
            transitionComponent.MoveContent(amount);
        }

        // RVA: 0x1E116B0
        protected virtual void OnChangeIndex()
        {
            if (bulletController != null) bulletController.ChangeBulletAt(CurrentIndex);
            if (onChangeIndexDelegates.Count > 0) onChangeIndexDelegates.Execute(CurrentIndex);
        }

        // RVA: 0x1E117B0
        protected virtual void ResetAutoScrollWaitTime() => autoScrollWaitTime = 0f;

        // RVA: 0x1E117B8
        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        // RVA: 0x1E11878
        protected virtual void Update()
        {
            if (view == null) return;
            int count = Input.touchCount;
            if (count == 0 && prevInputCount != 0 && isSelectCell)
            {
                if (!IsTransition)
                {
                    CenteringContent();
                    ResetAutoScrollWaitTime();
                }
                isSelectCell = false;
            }
            prevInputCount = count;
            if (view == null || !IsAutoScroll || isSelectCell || DisableScroll) return;
            autoScrollWaitTime += Time.deltaTime;
            if (autoScrollWaitTime >= autoScrollInterval)
            {
                ChangeNextCell();
                ResetAutoScrollWaitTime();
            }
        }

        // RVA: 0x1E119A4
        public Carousel() { }

        // RVA: 0x1E11AA0
        static Carousel()
        {
            DefaultAutoScrollIntervalValue = 5f;
            InitShowIndexValue = int.MaxValue;
            MinimumUnitOfLoopCellCount = 3;
        }
    }
}
