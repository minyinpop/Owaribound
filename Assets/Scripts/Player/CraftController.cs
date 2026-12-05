using System;
using System.Collections.Generic;
using Craft;
using Craft.Configs.Recipes;
using Craft.Configs.Stations;
using UnityEngine;
using World.Object;

namespace Player
{
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(InventoryController))]
    public sealed class CraftController : MonoBehaviour
    {
        [field: Header("配方設定")]
        [field: SerializeField] private List<RecipeConfig> recipes = new();
        
        // ================================
        
        [field: Header("工作站偵測")]
        [field: Tooltip("偵測附近工作站的範圍（格）")]
        [field: SerializeField] private Vector2 stationRange = new Vector2(16, 10);
        [field: Tooltip("工作站所在圖層")]
        [field: SerializeField] private LayerMask objectLayer;
        [field: Tooltip("每隔幾秒偵測一次附近工作站")]
        [field: SerializeField] private float detectInterval = .2f;
        
        // ================================

        private PlayerController playerController;
        private InventoryController inventoryController;
        private CraftSystem craftSystem;
        
        // ================================

        private readonly List<RecipeConfig> craftable = new();
        public IReadOnlyList<RecipeConfig> Craftable => craftable;

        public event Action OnCraftableChanged;
        
        // ================================

        private bool isDirty = true;
        
        // ================================
        
        private readonly HashSet<StationConfig> nearbyStations = new();
        private readonly HashSet<StationConfig> detectedStations = new();
        private readonly List<Collider2D> hits = new();
        private ContactFilter2D filter;
        private float nextDetectTime;

        private void Awake()
        {
            playerController = GetComponent<PlayerController>();
            inventoryController = GetComponent<InventoryController>();
            
            filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = objectLayer,
                useTriggers = true
            };
        }

        private void Start()
        {
            craftSystem = new CraftSystem(inventoryController.InventorySystem, recipes, nearbyStations);
        }

        private void OnEnable()
        {
            inventoryController.InventorySystem.OnSlotChanged += MakeDirty;
        }

        private void Update()
        {
            if (Time.time < nextDetectTime) return;
            nextDetectTime = Time.time + detectInterval;
            
            DetectStations();
        }

        private void LateUpdate()
        {
            if (!isDirty) return;
            isDirty = false;
            
            craftSystem.GetCraftable(craftable);
            OnCraftableChanged?.Invoke();
        }

        private void OnDisable()
        {
            inventoryController.InventorySystem.OnSlotChanged -= MakeDirty;
        }

        private void MakeDirty(int _)
        {
            isDirty = true;
        }

        /// <summary>
        /// 用於合成物品
        /// </summary>
        /// <param name="recipe"> 物品的配方資料 </param>
        public void Craft(RecipeConfig recipe)
        {
            if (!craftSystem.TryCraft(recipe)) return;
            inventoryController.GiveToHeld(recipe.ResultItem, recipe.ResultCount);
        }

        /// <summary>
        /// 用於偵測玩家的周圍有哪些工作站
        /// </summary>
        private void DetectStations()
        {
            detectedStations.Clear();
            Physics2D.OverlapBox(playerController.BodyCenter, stationRange, 0, filter, hits);

            foreach (var hit in hits)
            {
                if (!hit.TryGetComponent(out WorldObjectView view)) continue;
                AddStation(view.Config.Station);
            }

            if (detectedStations.SetEquals(nearbyStations)) return;

            nearbyStations.Clear();
            nearbyStations.UnionWith(detectedStations);
            isDirty = true;
        }

        /// <summary>
        /// 用於添加玩家周圍的工作站到列表裡
        /// </summary>
        /// <param name="station"> 被偵測到的工作站 </param>
        private void AddStation(StationConfig station)
        {
            if (!station) return;
            if (!detectedStations.Add(station)) return;

            foreach (var included in station.Includes)
                AddStation(included);
        }
    }
}