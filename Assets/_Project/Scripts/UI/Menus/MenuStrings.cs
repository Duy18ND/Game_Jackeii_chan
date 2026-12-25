using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>
    /// Default Vietnamese text of the menus. M3UiBuilder copies missing rows into the StringTable asset;
    /// edited rows there win.
    /// </summary>
    public static class MenuStrings
    {
        public static readonly IReadOnlyDictionary<string, string> Defaults =
            new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "ui.title", "Hậu Duệ Hắc Hổ" },
            { "ui.menu.continue", "Chơi tiếp" },
            { "ui.menu.new", "Chơi mới" },
            { "ui.menu.load", "Ô lưu" },
            { "ui.menu.settings", "Cài đặt" },
            { "ui.menu.quit", "Thoát game" },
            { "ui.common.back", "Quay lại" },
            { "ui.common.yes", "Đồng ý" },
            { "ui.common.no", "Không" },
            { "ui.hint.nav", "Lên/Xuống chọn · Trái/Phải chỉnh · J / A đồng ý · Esc / B quay lại" },
            { "ui.slot.pick_new", "Chọn ô cho lượt chơi mới" },
            { "ui.slot.name", "Ô {0}" },
            { "ui.slot.empty", "Trống" },
            { "ui.slot.corrupt", "Tệp lưu hỏng" },
            { "ui.slot.too_new", "Tệp lưu của bản mới hơn" },
            { "ui.slot.io_error", "Không đọc được" },
            { "ui.slot.details", "{0} · {1} · {2} tiền · {3} · {4}" },
            { "ui.slot.overwrite", "Ghi đè ô {0}?" },
            { "ui.slot.overwrite_warn", "Lượt chơi đang lưu ở ô này sẽ mất." },
            { "ui.stage.man1_ha_de", "Màn 1: Hạ Đê" },
            { "ui.stage.man2_ben_van", "Màn 2: Bến Vạn" },
            { "ui.stage.hoi_tuong_lam", "Hồi tưởng của Lam" },
            { "ui.stage.man3_con_muoi", "Màn 3: Cồn Muối" },
            { "ui.stage.unavailable", "Màn này chưa có trong bản hiện tại." },
            { "ui.pause.title", "Tạm dừng" },
            { "ui.pause.resume", "Tiếp tục" },
            { "ui.pause.moves", "Chiêu thức" },
            { "ui.pause.notebook", "Sổ tay" },
            { "ui.pause.to_menu", "Về màn hình chính" },
            { "ui.pause.to_menu_warn", "Phần chơi từ lần lưu gần nhất sẽ mất." },
            { "ui.settings.title", "Cài đặt" },
            { "ui.settings.master", "Âm lượng chung: {0}%" },
            { "ui.settings.music", "Nhạc: {0}%" },
            { "ui.settings.sfx", "Hiệu ứng: {0}%" },
            { "ui.settings.difficulty", "Độ khó: {0}" },
            { "ui.settings.drum_icons", "Biểu tượng trống: {0}" },
            { "ui.settings.reduced_flashing", "Giảm nháy sáng: {0}" },
            { "ui.settings.subtitles", "Phụ đề: {0}" },
            { "ui.settings.keyboard", "Đổi phím bàn phím" },
            { "ui.settings.gamepad", "Đổi nút tay cầm" },
            { "ui.on", "Bật" },
            { "ui.off", "Tắt" },
            { "ui.key.title_keyboard", "Phím bàn phím" },
            { "ui.key.title_gamepad", "Nút tay cầm" },
            { "ui.key.left", "Đi trái" },
            { "ui.key.right", "Đi phải" },
            { "ui.key.jump", "Nhảy" },
            { "ui.key.crouch", "Ngồi" },
            { "ui.key.attack", "Đánh" },
            { "ui.key.grab", "Vật / Ném" },
            { "ui.key.guard", "Đỡ" },
            { "ui.key.special", "Chiêu" },
            { "ui.key.weapon", "Rút, cất binh khí" },
            { "ui.key.row", "{0}: {1}" },
            { "ui.key.listening_keyboard", "Bấm phím mới (Esc: hủy)" },
            { "ui.key.listening_gamepad", "Bấm nút mới (Start: hủy)" },
            { "ui.key.reserved", "Phím đó dành cho menu hoặc đã gắn cố định." },
            { "ui.key.reset", "Đặt lại mặc định" },
            { "ui.moves.title", "Hắc Hổ quyền" },
            { "ui.moves.ready", "{0} — {1}" },
            { "ui.moves.locked", "{0} — {1} (chưa nhặt trang {2})" },
            { "ui.moves.later", "{0} — {1} (chưa có trong bản này)" },
            { "ui.move.ho_xuat_son", "Hổ Xuất Sơn" },
            { "ui.move.ho_vi_tao", "Hổ Vĩ Tảo" },
            { "ui.move.ho_trao", "Hổ Trảo" },
            { "ui.move.ho_khieu", "Hổ Khiếu" },
            { "ui.move.ho_phuc", "Hổ Phục" },
            { "ui.move.ho_duoc_gian", "Hổ Dược Giản" },
            { "ui.move.ho_bao_son", "Hổ Bão Sơn" },
            { "ui.move.hac_ho_lien_hoan", "Hắc Hổ Liên Hoàn" },
            { "ui.move.ho_quy_son", "Hổ Quy Sơn" },
            { "ui.howto.ho_xuat_son", "[{0}]" },
            { "ui.howto.ho_vi_tao", "[{1}] + [{0}]" },
            { "ui.howto.ho_trao", "Tiến + [{0}]" },
            { "ui.howto.ho_khieu", "Lùi + [{0}]" },
            { "ui.howto.ho_phuc", "Né hoặc hóa giải đòn cao rồi bấm [{0}]" },
            { "ui.howto.ho_duoc_gian", "Trên không + [{0}]" },
            { "ui.howto.ho_bao_son", "Khi trống dồn trong thế vật, bấm [{0}]" },
            { "ui.howto.hac_ho_lien_hoan", "Giữ [{0}]" },
            { "ui.howto.ho_quy_son", "Pha ẩn trận cuối: chỉ [{2}]" },
            { "ui.note.pages", "Trang quyền phổ" },
            { "ui.note.grapples", "Miếng vật" },
            { "ui.note.characters", "Người đã gặp" },
            { "ui.note.stories", "Chuyện làng" },
            { "ui.note.page_found", "Trang {0}: {1}" },
            { "ui.note.page_missing", "Trang {0}: chưa tìm thấy" },
            { "ui.note.grapple_learned", "{0}: {1}" },
            { "ui.note.grapple_missing", "{0}: chưa học" },
            { "ui.note.empty", "Chưa ghi được gì." },
            { "ui.grapple.ngang_chan", "Ngáng chân" },
            { "ui.grapple.ghi_vai", "Ghì vai" },
            { "ui.grapple.gong_thoat", "Gồng thoát" },
            { "ui.grapple.dung_tan_vung", "Đứng tấn vững" },
            { "ui.grapple_desc.ngang_chan", "thêm một hướng quật, trống dồn lâu hơn" },
            { "ui.grapple_desc.ghi_vai", "giằng co lợi thế hơn" },
            { "ui.grapple_desc.gong_thoat", "dễ thoát khi bị nắm" },
            { "ui.grapple_desc.dung_tan_vung", "thêm sức đỡ" },
            { "ui.char.truong", "Trường — đô vật trẻ làng Hạ Đê (tạm)" },
            { "ui.char.lam", "Lam — em gái Trường (tạm)" },
            { "ui.char.ong_hac_ho", "Ông Hắc Hổ — giữ quyền phổ (tạm)" },
            { "ui.char.chu_kep_trong", "Chú Kép Trống — tay trống phường chèo (tạm)" },
            { "ui.char.ba_lang", "Bà Lang — thầy thuốc nam ở chợ phiên (tạm)" },
            { "ui.char.dan_chai_ca_kheo", "Dân chài đi cà kheo (tạm)" },
            { "ui.char.ga_dau_linh", "Gã Đầu Lĩnh — cầm đầu toán phá hội (tạm)" },
            { "ui.char.thuy_xa", "Thủy Xà — giữ bến sông (tạm)" },
            { "ui.char.lao_ca_kheo", "Lão Cà Kheo — giữ bãi muối (tạm)" },
            { "ui.char.linh_bong", "Lính Bóng (tạm)" },
            { "ui.summary.title", "Xong {0}" },
            { "ui.summary.time", "Thời gian: {0}" },
            { "ui.summary.spared", "Số người đã tha: {0}" },
            { "ui.summary.pages", "Trang quyền phổ: {0}/{1}" },
            { "ui.summary.quests", "Nhiệm vụ đã làm: {0}" },
            { "ui.summary.close", "Tiếp tục" },
        };

        /// <summary>Table text, else the default, else [key].</summary>
        public static string Get(StringTable table, string key)
        {
            if (table != null && table.TryGet(key, out string text) && !string.IsNullOrEmpty(text)) return text;
            return Defaults.TryGetValue(key, out string fallback) ? fallback : "[" + key + "]";
        }

        public static string Format(StringTable table, string key, params object[] args)
        {
            string format = Get(table, key);
            try
            {
                return string.Format(format, args);
            }
            catch (FormatException)
            {
                return format; // a broken placeholder in an edited table must not break the menu
            }
        }

        /// <summary>Existing rows unchanged and in order, then the defaults whose key is not there yet.</summary>
        public static List<StringTableEntry> MergeMissing(IReadOnlyList<StringTableEntry> existing)
        {
            var merged = new List<StringTableEntry>(existing);
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (StringTableEntry entry in existing)
            {
                if (entry != null && entry.key != null) keys.Add(entry.key);
            }

            foreach (KeyValuePair<string, string> pair in Defaults)
            {
                if (!keys.Contains(pair.Key)) merged.Add(new StringTableEntry(pair.Key, pair.Value));
            }

            return merged;
        }
    }
}
