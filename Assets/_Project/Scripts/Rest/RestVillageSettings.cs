using System;

namespace HacHo
{
    /// <summary>Stage order of the first release (AGENTS §1, GDD v2 §14.1).</summary>
    [Serializable]
    public class RestVillageSettings
    {
        public int offersPerStage = 2;

        public RestStageEntry[] stages =
        {
            new RestStageEntry { stageId = "man1_ha_de", displayName = "Hạ Đê ngày hội", sceneName = "Man1_HaDe" },
            new RestStageEntry { stageId = "man2_ben_van", displayName = "Bến Vạn và chợ phiên", sceneName = "Man2_BenVan" },
            // TODO(thiết kế): Lam's flashback teaches Trường no move.
            new RestStageEntry { stageId = "hoi_tuong_lam", displayName = "Hồi tưởng của Lam", sceneName = "HoiTuong_Lam", grantsMove = false },
            new RestStageEntry { stageId = "man3_con_muoi", displayName = "Cồn Muối", sceneName = "Man3_ConMuoi" }
        };
    }
}
