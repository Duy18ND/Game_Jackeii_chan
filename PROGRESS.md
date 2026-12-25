# PROGRESS — Hậu Duệ Hắc Hổ
- **Mode / Stack:** `UNITY` · `Unity 6000.6.3f1 (URP 2D 17.6.0), Input System 1.20.0, Test Framework 1.8.0, C# (namespace HacHo), Legacy 2D Physics, camera 24x13,5 đv KHÔNG Pixel Perfect, ảnh map HD PPU 56` · **Nền tảng:** PC, WebGL (itch.io), PS5, Switch OLED (port M8, ngân sách theo Switch)
- **Updated:** `2026-12-25` · **Nhánh:** `claude/nifty-ride-qlqeja` (nối tiếp `claude/fix-m2-review`, chưa gộp vào `main`)
- **Last Agent:** `Claude Code trên cloud` *(Đợt 6: toàn bộ code bản đầu, chưa chạy trong Unity)*
- **Handoff Mode:** `parallel` · **Next Agent:** `User (Unity Editor, W8)`, sau đó Claude Code sửa theo Console, Test Runner và góp ý chơi thử.
- **Lịch sử đầy đủ** (lý do sửa, file backup, số liệu cũ, Đợt 1–3): `PROGRESS_ARCHIVE.md`. Chỉ mở khi cần tra, không đọc mặc định.

## Active Workers & File Locks
| Agent / Model | Branch / Worktree | Owned Scope (Files/Dirs) | Task | Status |
| :--- | :--- | :--- | :--- | :--- |
| Claude Code (Opus 5.5) | (no git) | `Tools/pixel/`, `Assets/_Project/Art/`, `Scripts/Editor/Art/`, `Scripts/Stage/{WindController,PendulumSway,SpriteFlipbook,AreaCrossfade,ParallaxLayer,GroundStripTile,ArtPreviewPan}.cs`, `Scenes/Art_*.unity`, `Prefabs/Art/Man1/`, `Design_v2/art_ref/` | — | **rảnh** (Đợt 4 + 5 xong, đã trả khóa) |
| Gemini Antigravity (IDE) | — | rảnh, được nhận việc | — | Gemini CLI (PAL clink) từ chối thư mục chưa "trusted": user tự trust nếu muốn dùng |
| **Unity Editor (1 bản)** | — | Play / Test Runner / Build / nhập asset | ghi tên + giờ khi dùng, xong thì xóa | rảnh · Unity MCP ECONNREFUSED: Unity chỉ biên dịch khi cửa sổ được focus |

## Tasks & Progress
- [x] M0-01 → M0-11 (Gemini + Claude; test 13/13 qua). M0-12: PC build `Builds/PC/HauDueHacHo.exe` + WebGL `Builds/WebGL/` (bản 18:xx, chưa có hình HD → cần build lại).
- [x] M1-01 → M1-09 (Gemini, Test Runner 21/21). [~] M1-10 review chéo: 8 lỗi sửa + `Tests/M1ReviewTests.cs` 6 ca, Roslyn 0/0. **Chờ:** Test Runner 27/27 + user chơi thử M1.
- [x] Đồ họa map HD (D14): 92 ảnh `Art/MapHD/Man1/`, `Art_SoiVat` + `Man1_HaDe` dựng bằng HD, gốc cây cỏ cắm vào đất, xóa logo sao Flow. **Chờ:** user xem lại trong Unity.
- [x] Nền tảng PS5/Switch (GDD §18, M8-01 → M8-08 trong Excel). [x] Bậc nhảy hạ (mặt trên ≤ 1,85 đv trên chỗ nhảy).
- [x] **Đợt 4** (code xong, Roslyn 0/0, **chưa chạy trong Unity**): W1 M4-04 HD · W2 M2-01/02/03/08 · W3 số liệu vào SO · W4 Excel + prompt. [~] W5 kiểm chéo (Sonnet thay Gemini). W6 chưa giao (chờ "kèm spec M2").
- [x] **Đợt 4** W5 kiểm chéo (Sonnet): 7 lỗi, Opus sửa cả 7.
- [x] **Đợt 5** (code xong, Roslyn 0/0, **chưa chạy trong Unity**): W8 M3-06 + M8-02 PC · W9 M3-05 · W10 M3-08 · W11 gắn vào `Man1_HaDe` (`M3_pickups_v1`). Excel: M3-05/06/08, M8-02 → "Đang làm".
- [x] **Đợt 6** (code xong, biên dịch qua bản mô phỏng Unity, **chưa chạy trong Unity**): M2-04 → M2-07, M3-01 → M3-09, M4-05 → M4-07 (hình và tiếng tạm), M5-01 → M5-04, M6-01 → M6-05.
- [ ] Còn lại: user chạy W8; hình nhân vật (M4-02/03), hình màn 2, hồi tưởng, màn 3; cân bằng (M7); M8.

## Last Completed & Verification
- ✅ **25/12 Bộ prompt asset tiếng Anh** (`Design_v2/PROMPT_ASSET_EN.md`, 155 prompt, HD theo D14): nhân vật 3D Meshy, binh khí và đồ vật 3D, map màn 2 + hồi tưởng + màn 3, 13 tranh kể, giao diện, VFX, nhạc và tiếng. Thay `PROMPT_ANH.md` ở mục trùng. Chưa tạo thử prompt nào.
  - ✅ User duyệt 25/12: nhạc/tiếng AI có quyền thương mại (GDD §15.3, ghi nguồn ở `Design_v2/NGUON_AM_THANH.md`) · phông **Be Vietnam Pro** (`Resources/Fonts/`, mọi chữ qua `GameFont.Get()`, không dùng phông hệ điều hành; phông không có ký tự mũi tên nên hướng vật ghi bằng chữ). **Chưa xem trong Unity/WebGL.**
- ✅ **25/12 Kiểm chéo màn 2** (`a4c25dc`): sửa 3 lỗi: kẹt ngoài tường khóa khi rơi xuống nước cạnh thuyền trùm (`LeftWallX`) · không nhặt được trang 2 dưới sạp (`SapHang` nay chỉ là cảnh) · nhạc trùm không tắt sau khi tha. Biên dịch bản mô phỏng OK, 250 test qua, 37 test cần Unity thật. **Phải dựng lại scene.**
  - Chưa sửa, để ý khi chơi thử: thắng Thủy Xà chưa lưu tới lúc tổng kết màn · 2 khe nước sang bờ rộng 3,0 đv (nhảy tối đa khoảng 3,8) · đòn Thủy Xà có thể không có tiếng.
- ✅ **25/12 Kiểm chéo hồi tưởng + màn 3** (`d15482a`): sửa 3 lỗi: mất thưởng cứu diêm dân khi thoát rồi Chơi tiếp · bè nâng Trường kẹt vào xà kho muối (`BeamLeft`) · trận Lam và pha 1 Lão Cà Kheo không có nhạc trùm.
  - 3 chỗ khác thiết kế: user đã chốt, xem Blockers / Decisions. Còn thiếu nhạc chèo chậm, buồn cho trận Lam (đang dùng nhạc trùm chung).
- ✅ **25/12 Đợt 6, nhánh `claude/fix-m2-review`** (Opus điều phối; Opus làm trùm, Sonnet làm phần còn lại; Gemini không gọi được từ cloud nên Sonnet làm thay). Kiểm: biên dịch bằng thư viện Unity cũ + stub, test logic qua; test cần engine thật bị bỏ qua.
  - Dùng chung: `IHitReactionModifier`, `IGrappleThrowOutcome`, `AttackPattern`, `EliteRules`, `IStageClearSource`, `ICheckpointSkip`, `StageFlow` (tranh mở đầu → chơi → tranh kết → tổng kết → làng nghỉ).
  - Trùm: `Enemies/Bosses/{GaDauLinh,ThuyXa,LaoCaKheo,Lam}/`. Trùm phụ dùng `EnemyDef.elite`.
  - Màn: `Editor/M0SceneBuilder.{Stages,Man1,Man2,Man3,M2Test}.cs`. Scene do code sinh ra: sửa file builder, không sửa scene. Menu `HacHo/Dựng lại TẤT CẢ scene`.
  - Sân tập M0/M1 cũ chuyển sang `M0_SanTap.unity`. `Man1_HaDe.unity` là màn 1 thật trên tranh HD.
  - Khác: `MiniGames/`, `Village/`, `Companion/`, `Rest/`, `Economy/Shop/`, `Quests/`, `UI/Menus/`, `UI/Settings/`, `Vfx/`, `Audio/`, `Stage/{Boats,Tide}/`, `Flashback/`, `Player/Lam/`.
  - Công cụ sinh hình và tiếng: `Tools/vfx/make_vfx.py`, `Tools/audio/make_sfx.py`.
- Lịch sử Đợt 1–5: `PROGRESS_ARCHIVE.md`.

## Next Task (Start Here)
**Luật chung (giữ từ Đợt 3):**
- **H1:** không đổi chữ ký public của các class M1 (`PlayerController`, `ComboRunner`, `HealthComponent`, `GuardSystem`, `InnerEnergy`, `GrappleSystem`, `EnemyBrain`, `EnemyDef`, `AttackDef`), chỉ thêm member.
- **H2:** mỗi khu màn 1 = prefab `Prefabs/Art/Man1/man1_<khu>.prefab`, gốc ở mép trái, đất y = 0, con `_rong_<n>dv`. M3-01 (Gemini) đặt vào `Man1_HaDe`.
- **H3:** `ProjectSettings/`, `Packages/manifest.json`, `HacHo.Runtime.asmdef`, `Design/` thì hỏi user trước. Excel: Gemini ghi, Claude ghi ở đây (trừ khi user giao).
- **H4:** chỉ 1 Unity Editor. Kiểm code bằng Roslyn (rsp ở `Library/Bee/artifacts/1900b0aE.dag/*.rsp`).

### W8 · User (Unity Editor)
1. Checkout `claude/nifty-ride-qlqeja`, mở Unity. Lần đầu tự dựng mọi scene; nếu không thấy `Man2_BenVan` thì chạy menu `HacHo/Dựng lại TẤT CẢ scene`.
2. Console 0 lỗi → Test Runner EditMode chạy hết.
3. Mở `MainMenu`, Play, chơi từ đầu tới trận với Lam. Ghi lại chỗ kẹt, chỗ quá khó, tiếng khó nghe.
4. Commit các file `.meta`, `.asset`, `.unity` Unity vừa sinh ra. Báo Claude sửa.

**Tiết kiệm token:**
- Turn 1 chỉ đọc file này. `PROGRESS_ARCHIVE.md`, `Design/`, `Design_v2/*.md` thì đọc theo mục cần, không đọc cả file.
- File > 200 dòng (`ArtAreaBuilder`, `M0SceneBuilder`, `EnemyBrain`…) dùng `jcodemunch` hoặc Grep + đọc khoảng dòng.
- Không quét `Library/`, `Temp/`, `Builds/`, ảnh trong `art_ref/`.
- Kiểm code: `python -I Tools/ci/roslyn_check.py --out <tên agent> [UNITY_WEBGL]` (mỗi agent 1 thư mục ra, không đè nhau).
- Mỗi lượt chỉ ghi 1 mục ngắn vào Last Completed. Khi file này vượt ~90 dòng thì chuyển mục cũ sang ARCHIVE.

## Blockers / Decisions
- ❓ **Tỉ lệ đồ vật** (ghế, trống, hàng rào cao ≈ 2× thật so với Trường 3 đv; chặn phần cuối M4-04): (a) giữ to kiểu Đông Hồ · (b) builder thu nhỏ đồ vật ~0,5× (HD thu nhỏ không mất nét) · (c) Flow vẽ lại.
- ❓ **Cách làm hoạt ảnh nhân vật** (chặn M4-02/03), nay phải **HD** theo D14: Claude đề xuất ảnh chuẩn → Meshy 3D + rig → động tác → Blender render nhìn ngang + viền → sprite sheet. Thử trước Trường 3 động tác.
- ❓ **M8:** "sửa M8 theo homebrew" hay "giữ nguyên" (Claude không hỗ trợ SDK/module console lậu; homebrew Switch qua Android/Switchroot dùng module Android thường).
- ✅ **`Design_v2/SPEC_M2.md`**: Q1–Q6 chốt theo đề xuất 25/12.
- ❓ **Lời thoại và chữ tranh kể** đều ghi "(tạm)", cần user duyệt. Thiếu tranh kể: hồi tưởng kết, màn 2 và 3 mở đầu, màn 3 kết.
- ❓ **Phím uống thuốc** 1/2 (LB/LT) là đề xuất. **Thủy Xà pha 1** chỉ thắng bằng hóa giải hoặc ném binh khí: có thêm cách khác không?
- ❓ Luật +30% lợi thế vật đang tính cho mọi kiểu choáng (GDD: "choáng/mất thế"): cần user xác nhận.
- ❓ Bậc nhảy chưa có hình HD (cần ảnh phản tre/ván từ Flow). `productName` vẫn là `_tmp_unity_project` (ProjectSettings, chờ user).
- ✅ **Màn 3, user chốt 25/12:** (1) bỏ trận trong kho muối tối (docs/04 §5, 3e) ở bản đầu · (2) dân chài được cứu đi theo giúp (3c): để sau bản đầu · (3) bổ côn của Lão Cà Kheo chỉ hóa giải được, theo GDD v2 §13.3 (không theo docs/04); xem lại độ khó sau khi chơi thử.
- ✅ Đã chốt: đồ họa HD (D14) · nền tảng PC/WebGL/PS5/Switch (D13) · 60 fps (`FrameRateBootstrap`) · map liền mạch, mỗi màn 1 scene · gió thổi trái → phải.
