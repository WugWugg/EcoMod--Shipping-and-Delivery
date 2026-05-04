using Eco.Core.Items;
using Eco.Gameplay.Components;
using Eco.Gameplay.Items;
using Eco.Gameplay.Items.Recipes;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Skills;
using Eco.Mods.TechTree;
using Eco.Shared.Localization;
using Eco.Shared.Serialization;
using System.Collections.Generic;
using System.Runtime.Versioning;
using System;
using Eco.Core.Controller;
using Eco.Gameplay.Systems.NewTooltip;
using Eco.Shared.Items;
using Eco.Gameplay.Occupancy;
using Eco.Shared.Math;
using Eco.Gameplay.Components.Auth;
using Shipping___Delivery;


namespace ShippingAndDelivery
{
    #region Item
    [Serialized] // Tells the save/load system this object needs to be serialized.
    [SupportedOSPlatform("windows7.0")]
    [LocDisplayName("Depot")] // Defines the localized name of the item.
    [Weight(3000)] // Defines how heavy this is.
    [Ecopedia("Work Stations", "Economy", createAsSubPage: true)]
    [LocDescription("A shipping and delivery depot.")] //The tooltip description for the item.
    public partial class TeamsterDepotItem : WorldObjectItem<TeamsterDepoObject>, IPersistentData
    {
        [Serialized, SyncToView, NewTooltipChildren(CacheAs.Instance, flags: TTFlags.AllowNonControllerTypeForChildren)] public object? PersistentData { get; set; }

        protected override OccupancyContext GetOccupancyContext => new SideAttachedContext(
            DirectionAxisFlags.Down, // Read: every occupied block on the bottom must be supported
            WorldObject.GetOccupancyInfo(this.WorldObjectType)
        );
    }
    #endregion

    #region Recipe
    [RequiresSkill(typeof(CarpentrySkill), 3)]
    [Ecopedia("Work Stations", "Economy", subPageName: "Depot")]
    public partial class TeamsterDepotRecipe: RecipeFamily
    {
        [SupportedOSPlatform("windows7.0")]
        public TeamsterDepotRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MedievalStallItem",
                displayName: Localizer.DoStr("Depot"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 40, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(CottonFabricItem), 30, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(HempMooringRopeItem), 5, true)
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TeamsterDepotItem>(1)
                }
            );
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(800, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(typeof(TeamsterDepotRecipe), 10f, typeof(CarpentrySkill));

            // Perform pre/post initialization for user mods and initialize our recipe instance with the display name "Market Stall"
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Depot"), recipeType: typeof(TeamsterDepotRecipe));
            this.ModsPostInitialize();

            // Register our RecipeFamily instance to a work table (in this case the Carpentry Table) so it can be crafted.
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this); // NOTE: The table must be the object instance!
        }


        /// <summary>Hook for other mods to customize RecipeFamily before initialization.</summary>
        partial void ModsPreInitialize();

        /// <summary>Hook for other mods to customize RecipeFamily after initialization, but before registration. You can change skill requirements here.</summary>
        partial void ModsPostInitialize();
    }
    #endregion

    #region Object
    [Serialized]
    [SupportedOSPlatform("windows7.0")]
    [RequireComponent(typeof(CraftingComponent))]
    [RequireComponent(typeof(MinimapComponent))]
    [RequireComponent(typeof(LinkComponent))]
    [RequireComponent(typeof(OccupancyRequirementComponent))]
    [RequireComponent(typeof(LogisticComponent))]   
    [Tag("Usable")]
    [Ecopedia("Work Stations", "Economy", subPageName: "Depot")]
    public partial class TeamsterDepoObject : WorldObject, IRepresentsItem
    {
        public Type RepresentedItemType => typeof(TeamsterDepotItem);

        static TeamsterDepoObject()
        {
            WorldObject.AddOccupancy<TeamsterDepoObject>(CalculateBoxOccupancy(4, 3, 3));
        }

        protected override void Initialize()
        {
            this.ModsPreInitialize();
            this.GetComponent<LinkComponent>().Initialize(15);
            this.GetComponent<MinimapComponent>().SetCategory(Localizer.DoStr("Economy"));
            this.ModsPostInitialize();
        }

        /// <summary>Hook for mods to customize WorldObject before initialization. You can change housing values here.</summary>
        partial void ModsPreInitialize();
        /// <summary>Hook for mods to customize WorldObject after initialization.</summary>
        partial void ModsPostInitialize();


        /// <summary>
        /// Calculates the blocks that this item will occupy when placed. All coordinates are offsets relative to this 3D model's origin
        /// point. This function can only be used to calculate a box shape; there can be no gaps. All blocks will be of the
        /// BlockOccupancyType.None type.
        /// </summary>
        ///
        /// Examples:
        ///     * Imagine a 1x1x1 cube. The origin point of the 3D model is the middle of the bottom-left cube. The only block the
        ///     cube would occupy would be the same one the origin point is in. In offset coordinates, the only block the cube occupies
        ///     is (0,0,0) from the origin point.
        ///     * Image a 1x5x1 flag pole. Again the origin point of the 3D model is in the middle of the bottom most cube. The only
        ///     blocks the flage pole occupies is the one the origin point is in and the 4 above that one. In offset coordinates, that
        ///     would be (0,0,0) + (0,1,0) + (0,2,0) + (0,3,0) + (0,4,0).
        /// <returns></returns>
        private static List<BlockOccupancy> CalculateBoxOccupancy(int sizeX, int sizeY, int sizeZ)
        {
            var cells = new List<BlockOccupancy>(sizeX * sizeY * sizeZ);
            for (int x = 0; x < sizeX; x++)
                for (int y = 0; y < sizeY; y++)
                    for (int z = 0; z < sizeZ; z++)
                        cells.Add(new BlockOccupancy(new Vector3i(x, y, z)));
            return cells;
        }
    }
    #endregion
}