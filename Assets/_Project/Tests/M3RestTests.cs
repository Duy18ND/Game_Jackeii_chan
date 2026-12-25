using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>M3-07 wrestling moves and rest village, M5-02 shop rules.</summary>
    public class M3RestTests
    {
        private static readonly GrappleMoveSettings Moves = new GrappleMoveSettings();
        private static readonly RestVillageSettings Village = new RestVillageSettings();
        private static readonly ShopSettings Shop = new ShopSettings();

        private static ShopItemDef Item(string id) => System.Array.Find(Shop.items, i => i.id == id);

        [Test]
        public void NoMoves_NoBonuses()
        {
            Assert.AreEqual(default(GrappleMoveBonuses), GrappleMoveRules.Aggregate(Moves, new string[0]));
            Assert.AreEqual(3, GrappleCalculator.PromptCount(true, false));
        }

        [Test]
        public void Moves_MatchSpec()
        {
            GrappleMoveBonuses b = GrappleMoveRules.Aggregate(Moves,
                new[] { "ngang_chan", "ghi_vai", "gong_thoat", "dung_tan_vung", "ghi_vai" });
            Assert.IsTrue(b.extraThrowDirection);
            Assert.AreEqual(0.1f, b.sapNgaBonusSeconds, 1e-5f);
            Assert.AreEqual(0.3f, b.struggleAdvantageBonus, 1e-5f);
            Assert.AreEqual(0.15f, b.escapeBonusSeconds, 1e-5f);
            Assert.AreEqual(20f, b.guardStaminaBonus, 1e-5f);
            Assert.AreEqual(4, GrappleCalculator.PromptCount(true, true));
            Assert.AreEqual(3, GrappleCalculator.PromptCount(false, true));
            Assert.AreEqual(GrappleDirection.Up, GrappleCalculator.PromptFromRoll(3));
        }

        [Test]
        public void MoveChoice_OncePerStage_NeverTwice()
        {
            var data = new SaveData();
            Assert.IsEmpty(RestVillageRules.CurrentOffers(data, Village, Moves));

            RestVillageRules.MarkCompleted(data, "man1_ha_de");
            var offers = RestVillageRules.CurrentOffers(data, Village, Moves);
            Assert.AreEqual(2, offers.Count);
            Assert.IsFalse(RestVillageRules.TryLearn(data, Village, Moves, "dung_tan_vung"), "not offered");
            Assert.IsTrue(RestVillageRules.TryLearn(data, Village, Moves, offers[0].id));
            Assert.IsFalse(RestVillageRules.TryLearn(data, Village, Moves, offers[1].id), "stage used up");

            RestVillageRules.MarkCompleted(data, "man1_ha_de"); // replay
            Assert.AreEqual(1, data.completedStageIds.Length);
            Assert.IsNull(RestVillageRules.PendingMoveStage(data, Village));

            RestVillageRules.MarkCompleted(data, "man2_ben_van");
            foreach (var move in RestVillageRules.CurrentOffers(data, Village, Moves))
            {
                Assert.AreNotEqual(offers[0].id, move.id);
            }
        }

        [Test]
        public void Flashback_GrantsNoMove_AndStageOrder()
        {
            var data = new SaveData();
            Assert.AreEqual("man1_ha_de", RestVillageRules.NextStage(data, Village).stageId);
            RestVillageRules.MarkCompleted(data, "hoi_tuong_lam");
            Assert.IsNull(RestVillageRules.PendingMoveStage(data, Village));
            foreach (var stage in Village.stages) RestVillageRules.MarkCompleted(data, stage.stageId);
            Assert.IsNull(RestVillageRules.NextStage(data, Village));
            Assert.AreEqual(4, RestVillageRules.ReplayableStages(data, Village).Count);
        }

        [Test]
        public void Shop_OpensFromStageTwo()
        {
            var data = new SaveData();
            RestVillageRules.MarkCompleted(data, "man1_ha_de");
            Assert.IsFalse(ShopRules.IsOpen(data, Shop));
            data.stageId = "man2_ben_van";
            Assert.IsTrue(ShopRules.IsOpen(data, Shop));
            data.stageId = "man1_ha_de"; // replaying man1 later
            RestVillageRules.MarkCompleted(data, "man2_ben_van");
            Assert.IsTrue(ShopRules.IsOpen(data, Shop));
        }

        [Test]
        public void Shop_PricesByDifficulty()
        {
            ShopItemDef heal = Item("thuoc_hoi_mau"), qi = Item("thuoc_khi"), revive = Item("thuoc_cuu");
            Assert.AreEqual(21, ShopRules.Price(heal, 0.7f));
            Assert.AreEqual(39, ShopRules.Price(heal, 1.3f));
            Assert.AreEqual(40, ShopRules.Price(qi, 1f));
            Assert.AreEqual(56, ShopRules.Price(revive, 0.7f));
            Assert.AreEqual(104, ShopRules.Price(revive, 1.3f));
        }

        [Test]
        public void Shop_BuyRespectsCoinsAndCarryLimit()
        {
            var data = new SaveData();
            var purse = new CoinPurse();
            purse.Set(100);
            ShopItemDef heal = Item("thuoc_hoi_mau");

            Assert.AreEqual(ShopResult.Ok, ShopRules.TryBuy(heal, data, 1f, purse.TrySpend));
            Assert.AreEqual(ShopResult.Ok, ShopRules.TryBuy(heal, data, 1f, purse.TrySpend));
            Assert.AreEqual(ShopResult.Full, ShopRules.TryBuy(heal, data, 1f, purse.TrySpend));
            Assert.AreEqual(ShopResult.NotEnoughCoins, ShopRules.TryBuy(Item("thuoc_cuu"), data, 1f, purse.TrySpend));
            Assert.AreEqual(ShopResult.NotSold, ShopRules.TryBuy(Item("goi_xoi"), data, 1f, purse.TrySpend));
            Assert.AreEqual(2, data.potionCount);
            Assert.AreEqual(40, purse.Amount);
        }

        [Test]
        public void Revive_WorksOnceAtHalfHealth()
        {
            var data = new SaveData { reviveCount = 1 };
            Assert.AreEqual(50, ItemInventory.TryRevive(data, Shop, 100));
            Assert.AreEqual(0, ItemInventory.TryRevive(data, Shop, 100));
        }

        [Test]
        public void Inventory_ClampsAndMoves()
        {
            var data = new SaveData { potionCount = 3 };
            ItemInventory.ClampToLimits(data, Shop);
            Assert.AreEqual(2, data.potionCount);

            var local = new SaveData { qiPotionCount = 1 };
            ItemInventory.MoveAll(local, data);
            Assert.AreEqual(1, data.qiPotionCount);
            Assert.AreEqual(0, local.qiPotionCount);
        }

        [Test]
        public void OldSave_LoadsWithPotionsAsHealPotion()
        {
            var backend = new MemorySaveBackend();
            var system = new SaveSystem(backend);
            backend.Write(system.KeyFor(0), "{\"version\":1,\"potionCount\":2}");
            SaveResult result = system.Load(0, out SaveData data);
            Assert.AreEqual(SaveResult.Ok, result);
            Assert.AreEqual(2, ItemInventory.Count(data, "thuoc_hoi_mau"));
            Assert.AreEqual(0, data.reviveCount);
            Assert.IsEmpty(data.moveChoiceStageIds);
        }
    }
}
