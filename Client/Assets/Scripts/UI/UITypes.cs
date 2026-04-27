using UnityEngine;
using UnityEngine.UI;
using GameCore;
using System.Collections.Generic;

public class UITypes
{
    public static Dictionary<string, UIType> UITypesDic = new Dictionary<string, UIType>();
    public static UIType UIRoot { get; } = new UIType("UIRoot");
    public static UIType MessageDialog { get; } = new UIType("MessageDialog");
    public static UIType FishingLoginPanel { get; } = new UIType("FishingLoginPanel", -1);
    public static UIType DebugScreenBlocker { get; } = new UIType("Prefabs/DebugScreenBlocker");
    public static UIType NiceVibrationsView { get; } = new UIType("NiceVibrationsView");
    public static UIType HomePanel { get; } = new UIType("HomePanel", 20);
    public static UIType FishingRewardPanel { get; } = new UIType("FishingRewardPanel", 20);
    public static UIType FishingDuelRewardPanel { get; } = new UIType("FishingDuelRewardPanel", 20);
    public static UIType SupplyDropRewardPanel { get; } = new UIType("SupplydropRewardPanel");
    public static UIType FishingRewardInfoPopupPanel { get; } = new UIType("FishingRewardInfoPopupPanel", 20);
    #region 小游戏
    public static UIType EventBankHeistOpponentPopupPanel { get; } = new UIType("EventBankHeistOpponentPopupPanel", 20);
    public static UIType EventGamePlayPanel { get; } = new UIType("EventGamePlayPanel");
    public static UIType CloudTransitionPanel { get; } = new UIType("CloudTransitionPanel");
    public static UIType DownLoadPopupPanel { get; } = new UIType("DownLoadPopupPanel");
    public static UIType EventIslandBombHeistPanel { get; } = new UIType("EventIslandBombHeistPanel", 20);

    public static UIType EventBankHeistPanel { get; } = new UIType("EventBankHeistPanel", 20);
    public static UIType EventBankHeistRewardPanel { get; } = new UIType("EventBankHeistRewardPanel", 20);

    public static UIType EventShowDownPanel { get; } = new UIType("EventShowDownPanel", 20);
    public static UIType EventShowDownPopupPanel { get; } = new UIType("EventShowDownPopupPanel", 20);
    public static UIType EventShowdownInfoPopupPanel { get; } = new UIType("EventShowdownInfoPopupPanel", 20);
    public static UIType EventShowDownRewardPopupPanel { get; } = new UIType("EventShowDownRewardPopupPanel", 20);
    public static UIType EventConvertedPopupPanel { get; } = new UIType("EventConvertedPopupPanel", 20);
    #endregion
    public static UIType FishingPanel { get; } = new UIType("FishingPanel_Advanced", 20);
    public static UIType EventRewardPanel { get; } = new UIType("EventRewardPanel", 20);
    public static UIType DeBugPanel { get; } = new UIType("DeBugPanel", 20);
    public static UIType FishingMapPanel { get; } = new UIType("FishingMapPanel", 20);

    public static UIType FishCardReviewPopupPanel { get; } = new UIType("FishCardReviewPopupPanel", 20);

    public static UIType FishingRodPanel { get; } = new UIType("FishingRodPanel", 20);
    public static UIType FishingRodBagPanel { get; } = new UIType("FishingRodBagPanel", 20);
    public static UIType FishingRodInfoPanel { get; } = new UIType("FishingRodInfoPanel", 20);

    public static UIType FishingAppearancePanel { get; } = new UIType("FishingAppearancePanel", 20);

    public static UIType FishingRodPeakPanel { get; } = new UIType("FishingRodPeakPanel", 20);
    public static UIType FishingRodRewardPopupPanel { get; } = new UIType("FishingRodRewardPopupPanel_Advanced", 20);
    public static UIType AppearancePanel { get; } = new UIType("AppearancePanel", 20);
    public static UIType FishingDownLoadPopupPanel { get; } = new UIType("FishingDownLoadPopupPanel", 20);
    public static UIType ToastPanel { get; } = new UIType("ToastPanel", 20);

    public static UIType CampPanel { get; } = new UIType("CampPanel", 20);
    public static UIType CampInfoPanel { get; } = new UIType("CampInfoPanel");
    public static UIType CampSkyscraperPanel { get; } = new UIType("CampSkyscraperPanel");
    public static UIType CampSettlementPanel { get; } = new UIType("CampSettlementPanel");
    public static UIType UnlockNewMapPopupPanel { get; } = new UIType("UnlockNewMapPopupPanel", 20);

    #region Album

    public static UIType FishingAlbumPanel { get; } = new UIType("FishingAlbumPanel", 20);
    public static UIType FishingAlbumPopupPanel { get; } = new UIType("FishingAlbumPopupPanel", 20);
    public static UIType AlbumPictureReviewPopupPanel { get; } = new UIType("AlbumPictureReviewPopupPanel", 20);
    public static UIType AlbumExchangePopupPanel { get; } = new UIType("AlbumExchangePopupPanel", 20);
    public static UIType RewardPopupPanel { get; } = new UIType("RewardPopupPanel", 20);

    #endregion

    #region setting
    public static UIType SettingPopupPanel { get; } = new UIType("SettingPopupPanel", 20);
    public static UIType SelectlanguagePopupPanel { get; } = new UIType("SelectlanguagePopupPanel", 20);
    public static UIType NoticePopupPanel { get; } = new UIType("NoticePopupPanel", 20);
    public static UIType BindAccountPopupPanel { get; } = new UIType("BindAccountPopupPanel", 20);
    
    public static UIType AccountSwitchPopupPanel { get; } = new UIType("AccountSwitchPopupPanel", 20);
    public static UIType AccountSwitchConfirmPopupPanel { get; } = new UIType("AccountSwitchConfirmPopupPanel", 20);

    public static UIType FishingShopNoticePopupPanel { get; } = new UIType("FishingShopNoticePopupPanel", 20);
    public static UIType FishingMorePanel { get; } = new UIType("FishingMorePanel", 20);
    public static UIType PlayerHeadPopupPanel { get; } = new UIType("PlayerHeadPopupPanel", 20);
    public static UIType PlayerNamePopupPanel { get; } = new UIType("PlayerNamePopupPanel", 20);
    public static UIType AppraisePopupPanel { get; } = new UIType("AppraisePopupPanel", 20);

    #endregion

    #region Washing
    public static UIType EventWashingPanel { get; } = new UIType("EventWashingPanel");
    public static UIType EventWashingInfoPopupPanel { get; } = new UIType("EventWashingInfoPopupPanel");
    #endregion

    #region Potion
    public static UIType EventPotionRewardTips { get; } = new UIType("EventPotionRewardTips");
    public static UIType EventPotionNeoPackPanel { get; } = new UIType("FestPack_EventExperiment2Panel");
    #endregion

    #region Pinball
    public static UIType EventPinballPanel { get; } = new UIType("EventPinballPanel");
    #endregion
    #region PinataPack
    public static UIType PinataPack_PonyPanel { get; } = new UIType("PinataPack_PonyPanel");
    public static UIType PinataPack_PonySettlementPanel { get; } = new UIType("PinataPack_PonySettlementPanel");
    #endregion
    #region adWheel
    public static UIType EventBonusWheelPopupPanel { get; } = new UIType(nameof(EventBonusWheelPopupPanel));
    #endregion
    #region hookWheel
    public static UIType EventHookWheelPopupPanel { get; } = new UIType(nameof(EventHookWheelPopupPanel));
    #endregion
    #region Capsule
    public static UIType CapsulePackPanel { get; } = new UIType(nameof(CapsulePackPanel));
    public static UIType CapsulePackProbabilityPanel { get; } = new UIType(nameof(CapsulePackProbabilityPanel));
    #endregion
    #region EventCan
    public static UIType EventCanPanel { get; } = new UIType("EventCanPanel");
    public static UIType EventCanInfoPanel { get; } = new UIType("EventCanInfoPopupPanel");
    public static UIType EventCanRewardPopupPanel { get; } = new UIType("EventCanRewardPopupPanel");
    public static UIType EventCanChainPackPanel { get; } = new UIType("FestPack_EventCanPanel");
    public static UIType EventCanNormalPackPanel { get; } = new UIType("FestPack_EventCan2Panel");
    #endregion

    public static UIType FishingNoticePopupPanel { get; } = new UIType("FishingNoticePopupPanel", 20);
    public static UIType AdvertPanel { get; } = new UIType("AdvertPanel", 20);
    public static UIType FishingShopPanel { get; } = new UIType("FishingShopPanel", 20);
    public static UIType FishingTargetPopupPanel { get; } = new UIType("FishingTargetPopupPanel", 20);
    public static UIType LackOfResourcePopupPanel { get; } = new UIType("LackOfResourcePopupPanel", 20);
    public static UIType LackOfResourceConfirmPopupPanel { get; } = new UIType("LackOfResourceConfirmPopupPanel", 20);
    public static UIType LackOfLuresConfirmPopupPanel { get; } = new UIType("LackOfLuresConfirmPopupPanel", 20);
    public static UIType LackOfTicketPopupPanel { get; } = new UIType("LackOfTicketPopupPanel", 20);
    public static UIType LackOfCommonItemPopupPanel { get; } = new UIType("LackOfCommonItemPopupPanel");
    public static UIType EventRankPopupPanel { get; } = new UIType("EventRankPopupPanel", 20);
    public static UIType EventRankInfoPopupPanel { get; } = new UIType("EventRankInfoPopupPanel", 20);
    public static UIType PlayerGradePopupPanel { get; } = new UIType("PlayerGradePopupPanel", 20);
    public static UIType PlayerGradePanel { get; } = new UIType("PlayerGradePanel", 20);
    public static UIType PlayerGradeAquariumPanel { get; } = new UIType("PlayerGradeAquariumPanel", 20);
    public static UIType PlayerGradeAquariumInfoPanel { get; } = new UIType("PlayerGradeAquariumInfoPanel", 20);
    public static UIType PlayerGradeBenefitPopupPanel { get; } = new UIType("PlayerGradeBenefitPopupPanel", 20);
    public static UIType PlayerGradeBenefitInfoPopupPanel { get; } = new UIType("PlayerGradeBenefitInfoPopupPanel", 20);
    public static UIType common_tips { get; } = new UIType("common_tips");
    public static UIType item_tips { get; } = new UIType("item_tips");
    public static UIType item_sanddig_tips { get; } = new UIType("item_sanddig_tips");
    public static UIType VipPopupPanel { get; } = new UIType("VipPopupPanel");
    public static UIType VipInfoPopupPanel { get; } = new UIType("VipInfoPopupPanel");
    public static UIType GiftChainCommon_SubmarinePanel { get; } = new UIType("GiftChainCommon_SubmarinePanel");
    public static UIType GiftPopupPanel_3 { get; } = new UIType("GiftPopupPanel_3");
    public static UIType GiftPopupPanel_4 { get; } = new UIType("GiftPopupPanel_4");
    public static UIType MapPackPanel { get; } = new UIType("MapPackPanel");
    public static UIType GiftPopupPanel_6 { get; } = new UIType("GiftPopupPanel_6");
    public static UIType GiftPopupPanel_8 { get; } = new UIType("GiftPopupPanel_8");
    public static UIType GiftPopupPanel_9 { get; } = new UIType("GiftPopupPanel_9");
    public static UIType GiftPopupPanel_10 { get; } = new UIType("GiftPopupPanel_10", 20);
    public static UIType GiftPopupPanel_11 { get; } = new UIType("GiftPopupPanel_11", 20);

    public static UIType AdsPackPanel { get; } = new UIType("AdsPackPanel");

    public static UIType AquariumGiftPopupPanel { get; } = new UIType("AquariumGiftPopupPanelB");

    public static UIType BlackFridayPopupPanel { get; } = new UIType("GiftPopupPanel_13");
    /// <summary>
    /// Originally thanks giving panel, now chain pack panel, used in ThanksGiving and WinterFest Pack.
    /// </summary>
    public static UIType EventAdvertPopupPanel { get; } = new UIType("EventAdvertPopupPanel", 20);

    #region Old Turntable
    public static UIType FishingTurntablePanel { get; } = new UIType("FishingTurntablePanel", 20);
    public static UIType TurntableRewardInfoPopupPanel { get; } = new UIType("TurntableRewardInfoPopupPanel", 20);
    public static UIType FishingTurntableInfoPopupPanel { get; } = new UIType("FishingTurntableInfoPopupPanel", 20);
    public static UIType TurntableRewardPopupPanel { get; } = new UIType("TurntableRewardPopupPanel");
    public static UIType TurntableAdPopupPanel { get; } = new UIType("EventTurntableAdvertPopupPanel");
    #endregion

    #region LuckMagic
    public static UIType EventLuckMagicPanel { get; } = new UIType("EventLuckMagicPanel");
    public static UIType EventLuckMagicChainPackPanel { get; } = new UIType("FestPack_LuckMagicPopupPanel");
    public static UIType EventLuckMagicTaskRewardPopupPanel { get; } = new UIType("EventLuckMagicRewardPopupPanel");
    public static UIType EventLuckMagicRoadSignPanel { get; } = new UIType("EventLuckMagicBuffPopupPanel");
    public static UIType EventLuckMagicInfoPanel { get; } = new UIType("EventLuckMagicInfoPopupPanel");
    public static UIType EventLuckMagicTriplePackPanel { get; } = new UIType("FestPack_LuckMagic3PopupPanel");
    #endregion


    public static UIType GiftBargainPopupPanel { get; } = new UIType("GiftBargainPopupPanel");
    public static UIType GiftBargainInfoPopupPanel { get; } = new UIType("GiftBargainInfoPopupPanel");
    public static UIType GiftPiggyBankPopupPanel { get; } = new UIType("GiftPiggyBankPopupPanel");
    public static UIType GiftPiggyBankInfoPopupPanel { get; } = new UIType("GiftPiggyBankInfoPopupPanel");
    #region Social
    public static UIType FishingSocialPanel { get; } = new UIType("FishingSocialPanel", 20);
    public static UIType EventReportPopupPanel { get; } = new UIType("EventReportPopupPanel", 20);

    public static UIType FishingLeaderboardPanel { get; } = new UIType("FishingLeaderboardPanel", 20);

    #endregion
    public static UIType FishingMailPopupPanel { get; } = new UIType("FishingMailPopupPanel", 20);
    public static UIType FishingMailInfoPopupPanel { get; } = new UIType("FishingMailInfoPopupPanel", 20);
    public static UIType FishingRankPanel { get; } = new UIType("FishingRankPanel", 20);
    public static UIType EventDailyTaskPopupPanel { get; } = new UIType("EventDailyTaskPopupPanel", 20);
    public static UIType EventSignupPopupPanel_2 { get; } = new UIType("EventSignupPopupPanel_2", 20);
    public static UIType GuidancePanel { get; } = new UIType("GuidancePanel");

    public static UIType GuidancePopupPanel { get; } = new UIType("GuidancePopupPanel");

    public static UIType GiftNoticePanel { get; } = new UIType("GiftNoticePanel");
    public static UIType FishingRodRewardSettlementPopupPanel { get; } = new UIType("FishingRodRewardSettlementPopupPanel_Advanced");
    public static UIType NoticeConfirmPopupPanel { get; } = new UIType("NoticeConfirmPopupPanel");
    public static UIType AccountAbnormalityPopupPanel { get; } = new UIType("AccountAbnormalityPopupPanel");
    
    public static UIType HomeTargetBuffPopupPanel { get; } = new UIType("HomeTargetBuffPopupPanel", -1);
    public static UIType HomeBuffPopupPanel { get; } = new UIType("HomeBuffPopupPanel", -1);
    public static UIType HomeGiftButtonPopupPanel { get; } = new UIType("HomeGiftButtonPopupPanel");

    public static UIType SupplyDropInfoPopupPanel { get; } = new UIType("SupplydropInfoPopupPanel");

    public static UIType EventChallengeCrocodileMatchingPopupPanel { get; } =
        new("EventChallengeCrocodileMatchingPopupPanel", 20);

    public static UIType EventChallengeCrocodileInfoPopupPanel { get; } = new UIType("EventChallengeCrocodileInfoPopupPanel", 20);

    public static UIType EventChallengeCrocodilePanel { get; } = new UIType("EventChallengeCrocodilePanel", 20);

    public static UIType EventChallengeInfoPopupPanel { get; } = new UIType("EventChallengeInfoPopupPanel", 20);
    public static UIType EventChallengeFacePopupPanel { get; } = new("EventChallengeFacePopupPanel", 20);
    public static UIType EventChallengePanel { get; } = new UIType("EventChallengePanel", 20);

    public static UIType EventChallengeRewardPopupPanel { get; } = new("EventChallengeRewardPopupPanel", 20);

    //public static UIType RedemptionCodePopupPanel { get; } = new UIType("RedemptionCodePopupPanel");
    public static UIType CommunityGuidancePanel { get; } = new UIType("CommunityGuidancePanel");

    #region ShootingRange
    public static UIType EventWinterShootingPanel { get; } = new UIType("EventWinterShootingPanel");
    public static UIType ShootingChainPackPanel { get; } = new UIType("FestPack_WinterShootingPanel");
    public static UIType ShootingRangeFinalRewardPopup { get; } = new UIType("EventWinterShootingRewardPopupPanel");
    public static UIType ShootingRangeInfoPanel { get; } = new UIType("EventWinterShootingInfoPopupPanel");
    public static UIType ShootingNormalPackPanel { get; } = new UIType("FestPack_WinterShooting2Panel");
    public static UIType ShootingRangeTransitionPanel { get; } = new UIType("EventWinterShootingTransitionPanel");
    #endregion

    #region EventBreak
    public static UIType EventBreakPanel { get; } = new UIType("EventBreakDrillPanel");
    public static UIType EventBreakTransitionPanel { get; } = new UIType("EventBreakDrillTransitionPanel");
    public static UIType EventBreakChainPackPanel { get; } = new UIType("FestPack_BreakDrillPanel");
    public static UIType EventBreakNormalPackPanel { get; } = new UIType("FestPack_BreakDrill2Panel");
    public static UIType EventBreakInfoPanel { get; } = new UIType("EventBreakDrillInfoPopupPanel");
    public static UIType EventBreakRewardPopupPanel { get; } = new UIType("EventBreakDrillRewardPopupPanel");
    #endregion

    #region Bingo
    public static UIType EventBingoPanel { get; } = new UIType("EventBingoBaseballPanel");
    public static UIType EventBingoChainPackPanel { get; } = new UIType("FestPack_EventBingoBaseballPanel");
    public static UIType EventBingoInfoPanel { get; } = new UIType("EventBingoInfoPopupPanel");
    public static UIType EventBingoRewardPanel { get; } = new UIType("EventBingoBaseballRewardPopupPanel");
    public static UIType EventBingoNeoNormalPackPanel { get; } = new UIType("FestPack_EventBingoBaseball2Panel");
    public static UIType EventBingoBattlePassPanel { get; } = new UIType("MiniBattlePass_EventBingoBaseballPanel");
    #endregion

    #region  OfferStoryChain
    public static UIType OfferStoryChainPanel { get; } = new UIType("OfferStoryChains_SnowmanPanel");
    #endregion

    #region Commercial
    public static UIType CommerceNoviceGiftPopupPanel { get; } = new UIType("CommerceNoviceGiftPopupPanel");
    public static UIType FishingShopSelectMapPopupPanel { get; } = new UIType("FishingShopSelectMapPopupPanel");

    #endregion

    #region BattlePass
    public static UIType BattlePassPanel { get; } = new UIType("BattlePassPanel");
    public static UIType BattlePassActivePopupPanel { get; } = new UIType("BattlePassActivePopupPanel");
    public static UIType BattlePassBuyGradePopupPanel { get; } = new UIType("BattlePassBuyGradePopupPanel");
    public static UIType BattlePassBuyNoticePopupPanel { get; } = new UIType("BattlePassBuyNoticePopupPanel");
    #endregion

    #region Buff
    public static UIType FishingBuffInfoPopupPanel { get; } = new UIType("FishingBuffInfoPopupPanel");
    #endregion

    #region Survey
    public static UIType SurveyPopupPanel { get; } = new UIType("SurveyPopupPanel", 20);

    public static UIType SurveyPanel { get; } = new UIType("SurveyPanel", 20);
    #endregion

    #region FishingDuel
    public static UIType EventFishingDuelArea { get; } = new UIType("EventFishingDuelArea");
    public static UIType EventFishingDuelReportRewardPanel { get; } = new UIType("EventFishingDuelReportRewardPanel");
    public static UIType EventFishingDuelRewardPanel { get; } = new UIType("EventFishingDuelRewardPanel", 20);
    public static UIType EventFishingDuelPanel { get; } = new UIType("EventFishingDuelPanel", 20);
    public static UIType EventFishingDuelRankChangePopupPanel { get; } = new UIType("EventFishingDuelRankChangePopupPanel", 20);
    public static UIType EventFishingDuelRankPopupPanel { get; } = new UIType("EventFishingDuelRankPopupPanel", 20);
    public static UIType EventFishingDuelInfoPopupPanel { get; } = new UIType("EventFishingDuelInfoPopupPanel", 20);
    public static UIType EventFishingDuelSettlementPanel { get; } = new UIType("EventFishingDuelSettlementPanel", 20);
    public static UIType EventFishingDuelRewardPopupPanel { get; } = new UIType("EventFishingDuelRewardPopupPanel", 20);
    public static UIType EventFishingduelShopPopupPanel { get; } = new UIType("EventFishingduelShopPopupPanel", 20);

    //public static UIType EventFishingDuelBuffPopupPanel { get; } = new UIType("EventFishingDuelBuffPopupPanel", 20);

    #endregion FishingDuel

    public static UIType FishingSocialInviteFriendsPopupPanel { get; } = new UIType("FishingSocialInviteFriendsPopupPanel", 20);
    public static UIType FishingSocialFriendSearchPanel { get; } = new UIType("FishingSocialFriendSearchPanel");
    public static UIType FishingSocialInviteFriendsInfoPopupPanel { get; } = new UIType("FishingSocialInviteFriendsInfoPopupPanel", 20);
    public static UIType SocialClubPlayerTips { get; } = new UIType("player_tips");

    #region Aquarium
    public static UIType AquariumDetectPanel { get; } = new UIType("AquariumDetectPanel");
    public static UIType AquariumPanel { get; } = new UIType("AquariumPanel");
    public static UIType FishcardBenefitPopupPanel { get; } = new UIType("FishcardBenefitPopupPanel");
    public static UIType AquariumReportPopupPanel { get; } = new UIType("AquariumReportPopupPanel");
    public static UIType FishSellingPopupPanel { get; } = new UIType("FishSellingPopupPanel");
    public static UIType SpeedupPopupPanel { get; } = new UIType("SpeedupPopupPanel");

    public static UIType AquariumInfoPopupPanel { get; } = new UIType("AquariumInfoPopupPanel");

    public static UIType EventFishHuntingPanel { get; } = new UIType("EventFishHuntingPanel");

    public static UIType AquariumCloudPanel { get; } = new UIType("AquariumCloudPanel");

    #endregion

    public static UIType TravelMapPanel { get; } = new UIType("TravelMapPanel");

    public static UIType TravelMapCampReveiwPanel { get; } = new UIType("TravelMapCampReveiwPanel");

    public static UIType TravelMapCampPhotoPanel { get; } = new UIType("TravelMapCampPhotoPanel");
    
    public static UIType EventBlockVikingCompleteShowPanel { get; } = new UIType("EventBlockVikingCompleteShowPanel");


    #region 空投小游戏

    public static UIType Lucky3choose1Panel { get; } = new UIType("Lucky3choose1Panel");
    public static UIType GrabCashPanel { get; } = new UIType("GrabCashPanel");

    #endregion

    #region 锁链礼包
    // 信息弹窗，命名应该改一改
    public static UIType OfferChainsRewardsPopupPanel { get; } = new UIType("OfferChainsRewardsPopupPanel");
    #endregion



    #region GatherCore
    public static UIType EventGatherCorePanel { get; } = new UIType("EventGatherCoreFootballPanel");
    public static UIType EventGatherCoreInfoPanel { get; } = new UIType("EventGatherCoreFootballInfoPopupPanel");
    public static UIType EventGatherCoreChainPackPanel { get; } = new UIType("FestPack_EventGatherCoreFootballPanel");
    public static UIType EventGatherCoreNormalPackPanel { get; } = new UIType("FestPack_EventGatherCoreFootball2Panel");
    public static UIType EventGatherCoreRewardPopupPanel { get; } = new UIType("EventGatherCoreFootballRewardPopupPanel");
    #endregion

    #region OfferJourney
    public static UIType EventOfferJourneyPanel { get; } = new UIType("OfferJourneyShellPanel");
    public static UIType EventOfferJourneyInfoPanel { get; } = new UIType("OfferJourneyShellInfoPopupPanel");
    #endregion

    #region EventPartnerGather

    #endregion
    #region OfferTreasureAscent
    public static UIType OfferTreasureAscentMainPanel { get; } = new UIType("OfferTreasureAscentSunTemplePanel");
    public static UIType OfferTreasureAscentProbabilityPanel { get; } = new UIType("OfferTreasureAscentRewardsProbabilityPopupPanel");
    public static UIType OfferTreasureAscentBoxPanel {get;} = new UIType("OfferTreasureAscentBoxOpen");
    #endregion

    #region EventPartnerStatue
    #endregion

    #region OfferSweep
    public static UIType OfferSweepPanel { get; } = new UIType("OfferSweepPanel");
    #endregion
    #region jigsawPuzzle
    public static UIType JigsawPuzzlePanel { get; } = new (nameof(JigsawPuzzlePanel));
    public static UIType JigsawPuzzleInfoPanel { get; } = new (nameof(JigsawPuzzleInfoPanel));
    public static UIType JigsawPuzzleFestPackPanel { get; } = new (nameof(JigsawPuzzleFestPackPanel));
    public static UIType EventJigsawPuzzleRewardPopupPanel { get; } = new (nameof(EventJigsawPuzzleRewardPopupPanel));
    public static UIType EventJigsawPuzzleFinalRewardPopupPanel { get; } = new (nameof(EventJigsawPuzzleFinalRewardPopupPanel));
    public static UIType EventJigsawPuzzlePieceChangePopupPanel { get; } = new (nameof(EventJigsawPuzzlePieceChangePopupPanel));

    #endregion
    #region  SocialRush
    public static UIType SocialRushPanel { get; } = new UIType("EventSocialRushVikingPanel");
    #endregion

    #region PinballUncountable
    public static UIType PinballUncountablePanel { get; } = new UIType("EventPinballUncountableCowboyPanel");
    public static UIType PinballUncountableInfoPanel { get; } = new UIType("EventPinballUncountableCowboyInfoPopupPanel");
    public static UIType PinballUncountableNormalPackPanel { get; } = new UIType("FestPack_PinballUncountableCowboy2Panel");
    public static UIType PinballUncountableBoxPanel { get; } = new UIType("EventPinballUnCountableCowboyBoxOpen");
    #endregion

    #region EventMowForTreasure

    public static UIType EventMowForTreasurePanel { get; } = new UIType(nameof(EventMowForTreasurePanel));
    public static UIType EventMowForTreasureInfoPopup { get; } = new UIType(nameof(EventMowForTreasureInfoPopup));
    public static UIType EventMowForTreasureGuidePopup { get; } = new UIType(nameof(EventMowForTreasureGuidePopup));
    public static UIType EventMowForTreasureExchangePanel { get; } = new UIType(nameof(EventMowForTreasureExchangePanel));
    public static UIType EventMowForTreasureFestPackPanle { get; } = new UIType(nameof(EventMowForTreasureFestPackPanle));
    public static UIType EventMowForTreasureFestPackChainPanle { get; } = new UIType(nameof(EventMowForTreasureFestPackChainPanle));
    #endregion
    #region itemClick
    public static UIType ItemClickSettlementPanel { get; } = new (nameof(ItemClickSettlementPanel));
    #endregion

    #region BossFight
    public static UIType EventBossFightPanel { get; } = new (nameof(EventBossFightPanel));
    public static UIType EventBossFightInfoPanel { get; } = new (nameof(EventBossFightInfoPanel));
    public static UIType EventBossFightLoadingPanel { get; } = new (nameof(EventBossFightLoadingPanel));
    public static UIType EventBossFightFestPackPanel { get; } = new (nameof(EventBossFightFestPackPanel));
    public static UIType EventBossFightReviewPopupPanel { get; } = new (nameof(EventBossFightReviewPopupPanel));
    public static UIType EventBossFightEndingPopupPanel { get; } = new (nameof(EventBossFightEndingPopupPanel));
    public static UIType EventBossFightRewardPopupPanel { get; } = new (nameof(EventBossFightRewardPopupPanel));
    #endregion

    #region Event1v1BattleSlap
    #endregion

    public UIType this[string key] => GetUIType(key);
    public static UIType GetUIType(string key)
    {
        if (!UITypesDic.ContainsKey(key))
        {
            Debug.LogError($"UITypes中不存在key={key}的UIType");
            UIType fieldValue = new UIType(key);
            UITypesDic[key] = fieldValue;
        }
        return UITypesDic[key];
        //PropertyInfo propertyInfo = typeof(UITypes).GetProperty(key, BindingFlags.Public | BindingFlags.Static);
        //UIType propertyValue = null;
        //if (propertyInfo != null)
        //{
        //    propertyValue = (UIType)propertyInfo.GetValue(null);
        //}
        //return propertyValue;
    }


    public static int[] SetTopmost(Transform t, bool value, int order = 0, string layerName = "Topmost",
        int[] topmostData = null)
    {
        var c = t.gameObject.GetComponent<Canvas>();
        var obj = new int[2];

        if (value)
        {
            if (c != null)
            {
                obj[0] = c.sortingLayerID;
                obj[1] = c.sortingOrder;
            }
            else
            {
                c = t.gameObject.AddComponent<Canvas>();
                t.gameObject.AddComponent<GraphicRaycaster>();
                obj[0] = -1;
                obj[1] = -1;
            }

            c.overrideSorting = true;
            c.sortingLayerID = SortingLayer.NameToID(layerName);
            c.sortingOrder = order;
        }
        else
        {
            if (c != null)
            {
                if (topmostData != null && topmostData[0] != -1)
                {
                    c.overrideSorting = true;
                    c.sortingLayerID = topmostData[0];
                    c.sortingOrder = topmostData[1];
                }
                else
                {
                    GraphicRaycaster gr = t.gameObject.GetComponent<GraphicRaycaster>();
                    GameObject.Destroy(gr);
                    GameObject.Destroy(c);
                }
            }
        }

        return obj;
    }
}
