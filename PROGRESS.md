# PROGRESS — Hậu Duệ Hắc Hổ
- **Mode / Stack:** `UNITY` · `Unity 6000.6.3f1 (URP 2D 17.6.0), Input System 1.20.0, Test Framework 1.8.0, C# (namespace HacHo), Legacy 2D Physics, camera 24x13,5 đv KHÔNG Pixel Perfect, ảnh map HD PPU 56` · **Nền tảng:** PC, WebGL (itch.io), PS5, Switch OLED (port M8, ngân sách theo Switch)
- **Updated:** `2026-12-24 21:14` · **Branch/Commit:** `main @ 0eecb09` (`https://github.com/Duy18ND/Game_Jackeii_chan`, public)
- **Last Agent:** `Gemini Antigravity (Gemini 4 Neon High)` *(khởi tạo Git + `.gitignore` Unity + tạo & push repo công khai `Duy18ND/Game_Jackeii_chan`)*
- **Handoff Mode:** `parallel` · **Next Agent:** `User (Unity Editor, W7)`, sau đó `Claude Code (Opus 5.5 High)` sửa theo Console/Test Runner. Mọi việc code không cần user đã hết.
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
- [ ] Còn lại: đều chờ user (xem Blockers + W7).

## Last Completed & Verification
- ✅ **25/12 Nháp `Design_v2/SPEC_M2.md` (Claude, W6, user đồng ý):** spec M2-04 → M2-07 + phần dùng chung S0, 6 câu hỏi ở mục 0. **User chốt Q1–Q6 theo đề xuất, chưa code (chờ W7).** Phát hiện: `EnemyDef.dropWeaponId` chưa có code dùng → Lính Bóng chưa rơi binh khí. Nhánh `claude/nifty-ride-qlqeja`.
- ✅ **24/12 21:14 Khởi tạo Git & push GitHub (Gemini 4 Neon High, user yêu cầu):** thêm `.gitignore` chuẩn Unity (loại `Library/`, `Temp/`, `Logs/`, `Builds/`, `UserSettings/`, `*.zip` gồm `asset2.zip` 161 MB, `.env*`); giữ toàn bộ `Assets/`, `Design/`, `Design_v2/` (gồm `art_ref/`), `Packages/`, `ProjectSettings/`, `Tools/` (1.328 file, 0 bí mật lộ lọt). Commit đầu `0eecb09` → push thành công lên **https://github.com/Duy18ND/Game_Jackeii_chan** (`main`, public).
- ✅ **23:20 D16 chuyển khu bằng màn đen + tranh sới vật** (user: "chuyển map đang làm mờ, muốn đen như game Jackie Chan; map đầu vẫn vỡ"): `Stage/AreaCutSequence.cs` (logic, test được) + `Stage/AreaCutTransition.cs` (theo Player, tối 0,25 s, giữ 0,15 s, sáng 0,3 s, lề 0,75 đv; không dừng game). `AreaCrossfade.ForceArea/AreaIndexAt`. `Tools/pixel/compose_soi_vat.py` → `Far/man1_soi_vat_toan_canh.png` (giấy + núi gốc, cây, cờ, rào, trống, ghế, đống rơm, cỏ). `ArtMan1Builder` `man1_hd4`: 9 tranh, cắt cứng ở ranh, bỏ núi/mây/hình ghép sới vật. Dresser `_v7`: khu sới vật x 13 (giữa tranh = đoạn khóa 46). +4 test (`ArtCrossfadeTests` 8 ca). Excel D16. Roslyn 0/0 cả `UNITY_WEBGL`.
- ✅ **22:40 D15 tranh toàn cảnh làm phông** (user chọn): `asset.zip`/`asset2.zip` = y hệt `Design_v2/art_ref/` (121/121 MD5), lỗi nằm ở cách ghép. `Tools/pixel/export_backdrops.py` → 8 tranh sạch logo/sao vào `Art/MapHD/Man1/Far/*_toan_canh.png`. `ArtMan1Builder` `man1_hd3`: 9 đoạn (sới vật ghép + 8 tranh), tranh tỉ lệ 1,15, parallax ~0,9–0,95 neo giữa đoạn, chuyển dần ±6 đv ở mỗi ranh; khu 2–5 và đoạn nối bỏ cây/đồ vật cắt rời. Dresser `_v6`: `Man1_HaDe` dùng prefab Art_Man1 (sới vật ở x 18, vòng vật trên đoạn khóa 46; tắt collider prefab). Excel D15. Roslyn 0/0. **Chờ:** user focus Unity → chạy `HacHo/Art/Chụp kiểm tra toàn màn`.
- ✅ **22:10 Sửa "asset bị đứt, không liền mạch"** (ảnh Play `Man1_HaDe` của user): gốc cây/cỏ và đáy phông xa bị đất che theo 1 đường kẻ thẳng. Thêm hàng cỏ mép đất `ArtAreaBuilder.CreateGroundFringe` (order 2, trên viền đất, dưới nhân vật) cho `Art_SoiVat`, `Man1_HaDe`, 10 prefab `Art_Man1`. Bậc nhảy: mỏm đất tạm cắt từ dải đất HD (`Tools/pixel/make_ledge.py` → `Props/man1_bac_nhay/`), dresser gắn vào Platform_*, va chạm giữ nguyên. Menu mới `HacHo/Art/Chụp kiểm tra toàn màn` ghi ảnh vào `Temp/art_review/` để Claude tự soát. Versions `soi_vat_hd3`, dresser `_v5`, `man1_hd2`. Roslyn 0/0 cả `UNITY_WEBGL`. **Chờ:** user thoát Play, focus Unity, chạy menu chụp.
- ✅ **21:45 Đợt 5 + sửa review** (Roslyn 4 assembly 0/0 cả `UNITY_WEBGL`; 79 test EditMode biên dịch được, **chưa chạy**):
  - W8 `Scripts/Save/` (3 ô, `ISaveBackend`, `FileSaveBackend` PC/WebGL, `SaveService`, `SaveStation2D`), 13 test. Opus thêm `SaveService.directPlaySlot` = 0: chạy thẳng scene thì ghi đè ô 1, không đầy 3 ô.
  - W9 `Scripts/Economy/` (ví tiền, xu, gói xôi +15, `Breakable2D` chum/sạp/bù nhìn), `HealthComponent.Heal`, 7 test. Số tự đặt nằm trong `PickupConfig`/`BreakableDef`.
  - W10 `Scripts/Story/` tranh kể + `StringTable` + CSV (`HacHo/Story/...`), 10 test. 3 câu chữ "(tạm)" chờ user duyệt.
  - W11: Trường có ví + lưu tiền, HUD "Tiền: N", chum x 16, bù nhìn x 36, sạp x 61, trạm lưu x 2. Chưa tự lưu cuối khu (`CombatArenaSection` chưa có event xong khu).
  - Sửa review: builder M2 không đè số đã chỉnh; `BossDef.maxHealth` áp vào máu; reset trùm báo pha 0; binh khí rơi không xuyên tường; xích chỉ kéo địch cùng mặt đất; `Hurtbox2D` trả false khi né/bất tử; `ArtMan1Builder` không dựng khi `Art_Man1` đang mở. Số hóa giải chuyển sang `GuardConfig`.
- ✅ **21:10 Đợt 4 xong phần code** (Roslyn 4 assembly 0/0, cả `UNITY_WEBGL`; chưa mở Unity):
  - W1 (Opus): `ArtMan1Builder` → `Scenes/Art_Man1.unity` + 10 prefab `Prefabs/Art/Man1/` (5 khu 66 đv, 4 nối 22 đv, `man1_phong_xa` có `AreaCrossfade`), dài 418 đv, tự dựng 1 lần (`man1_hd1`). `ParallaxLayer.SetAnchor`, `AreaCrossfade` viết lại, `Tests/ArtCrossfadeTests.cs` 4 ca. Đồ vật đặt theo kích thước, chưa xem bằng mắt.
  - W2 (Sonnet): `Player/Weapons/`, `Player/Specials/`, `Enemies/Bosses/`, `UI/BossHealthBarUI`, `Editor/M2DataBuilder`, `Tests/M2WeaponTests` 8 ca. `M0SceneBuilder` `M2_weapons_v1`: gậy tre x 6, đao x 30 (**đi qua là nhặt: bấm Q cất trước khi thử vật K**).
  - W3 (Sonnet): số viết cứng → SO (`EnemyBrainTuning`, `GrappleConfig`, `InnerEnergyConfig`, `MovementConfig.knockbackDeceleration`), `Tests/M1ConfigTests` 6 ca. Số hóa giải nằm tạm trên `HealthComponent` (GuardSystem chưa có accessor GuardConfig).
  - W4 (Haiku): Excel 6 việc → "Đang làm", `PROMPT_ANH.md` thêm prompt bậc nhảy.
- ✅ **19:59 Sửa theo ảnh chụp HD của user** ("cây cỏ bị cắt đứt… hình 3 cao quá không nhảy được"):
  - Cây cỏ trông như đứng trên kệ vì nét đất vẽ sẵn ở gốc + 2–3 hàng xanh phông tối. Sửa: `hd.green_frame` khử xanh thuần, `ArtAreaBuilder.StandSink` 0,2.
  - Logo sao Flow: `Tools/pixel/flow_star.png` + `hd.unstar`.
  - Bậc nhảy: `M0SceneBuilder` Platform_02/03/06 mặt trên → 1,85, version `M1_GDDv2_v2` (file của Gemini, Claude chỉ sửa số theo yêu cầu user).
  - Versions: `soi_vat_hd2`, dresser `_v4`. Roslyn 4 assembly 0/0, cả `UNITY_WEBGL`.
- ✅ **19:40 Map HD** (user "duyệt"):
  - Code: `Tools/pixel/hd.py` + `pixelize.py --hd` + `export_to_unity.py --hd`; `ArtImportPostprocessor` v3 (`MapHD/`: PPU 56, Bilinear, CompressedHQ, cạnh bội số 4).
  - Camera bỏ PixelPerfectCamera, dresser gỡ khỏi `Man1_HaDe`.
  - Tài liệu: GDD §0 dòng 12 + §15.1, AGENTS §6, Excel D14.
- ✅ **19:35 Nền tảng** (GDD §0 dòng 11, §16 M8, §18; AGENTS §1/§4; Excel M8 + D13).

## Next Task (Start Here)
**Luật chung (giữ từ Đợt 3):**
- **H1:** không đổi chữ ký public của các class M1 (`PlayerController`, `ComboRunner`, `HealthComponent`, `GuardSystem`, `InnerEnergy`, `GrappleSystem`, `EnemyBrain`, `EnemyDef`, `AttackDef`), chỉ thêm member.
- **H2:** mỗi khu màn 1 = prefab `Prefabs/Art/Man1/man1_<khu>.prefab`, gốc ở mép trái, đất y = 0, con `_rong_<n>dv`. M3-01 (Gemini) đặt vào `Man1_HaDe`.
- **H3:** `ProjectSettings/`, `Packages/manifest.json`, `HacHo.Runtime.asmdef`, `Design/` thì hỏi user trước. Excel: Gemini ghi, Claude ghi ở đây (trừ khi user giao).
- **H4:** chỉ 1 Unity Editor. Kiểm code bằng Roslyn (rsp ở `Library/Bee/artifacts/1900b0aE.dag/*.rsp`).

### Đợt 4 · chia cho nhiều model (Claude Opus điều phối, CHỜ user nhắn "chạy")
Không có git nên không tách worktree: mỗi việc giữ **danh sách file riêng**, không ai sửa file của việc khác. Không subagent nào chạy được Unity Editor (MCP ECONNREFUSED): kiểm code bằng Roslyn, phần Editor để user (W7).
| Việc | Model · cách gọi | Nội dung | File được sửa (chỉ những file này) |
| :--- | :--- | :--- | :--- |
| **W1** | Claude Opus 5.5 (điều phối, làm trực tiếp) | M4-04 HD: 4 khu + 4 đoạn nối, `ParallaxLayer` neo theo khu, `AreaCrossfade` chuỗi 5 khu, prefab H2, `Scenes/Art_Man1.unity`. Tỉ lệ đồ vật tạm giữ (a), đổi sau được | phạm vi Claude ở bảng khóa |
| **W2** | Sonnet 5.6 · subagent `unity-gameplay-engineer` (nền) | M2-01 `WeaponHolder` (1 ô, Q rút/cất, K ném, độ bền, rơi khi trúng đòn mạnh) · M2-02 `WeaponDef` + SO `gay_tre`, `con`, `xich`, `dao` (GDD §8) · M2-08 `SpecialMoveDef` + `ho_xuat_son`, `ho_khieu` (khóa theo trang, tốn nội khí) · M2-03 `BossDef`/`BossPhaseController`/`BossHealthBarUI` (khung chung, chưa có trùm cụ thể) · `M0SceneBuilder`: bỏ PixelPerfectCamera, đặt binh khí thử · EditMode test | `Scripts/Player/` (trừ file của W3), `Scripts/Player/{Weapons,Specials}/`, `Scripts/Combat/` (trừ `HealthComponent`), `Scripts/Enemies/Bosses/`, `Scripts/UI/`, `Scripts/Editor/M0*.cs`, `Data/{Weapons,Moves,Bosses}/`, `Tests/M2*.cs` |
| **W3** | Sonnet 5.6 · subagent `unity-architect` (nền) | Dời số viết cứng vào SO (góp ý M1-10): `EnemyBrain` 4.2/0.55/0.6/0.4/2.6/0.45–0.95/0.8, `GrappleSystem` 0.45/1.35/+1.2, `InnerEnergy` 1.5×/30 s, `HealthComponent` 4f, `FighterMotor` 18. Mặc định = số cũ (asset cũ chạy y hệt) + test | `Enemies/{EnemyBrain,EnemyDef}.cs`, `Player/{GrappleSystem,GrappleConfig,InnerEnergy,InnerEnergyConfig,FighterMotor,MovementConfig}.cs`, `Combat/HealthComponent.cs`, `Tests/M1ConfigTests.cs` (mới) |
| **W4** | Haiku 5.5 · subagent (nền, ngắn) | Excel: M1-10 "Đang làm", M4-04 "Đang làm", ghi D14 xong · `PROMPT_ANH.md`: thêm prompt HD "phản tre / tấm ván" cho bậc nhảy. Cuối đợt chạy lại để đánh dấu việc xong | `Design_v2/BANG_CONG_VIEC.xlsx`, `Design_v2/PROMPT_ANH.md` |
| **W5** | Gemini 3 Pro · Gemini CLI qua PAL `clink`, vai `codereviewer`, **chỉ đọc** | Kiểm chéo 1 lần khi W1–W3 xong: Gemini xem code của Claude (W1) và Sonnet (W2, W3). Opus soát lại W2 theo H1. Lỗi trả về chủ việc sửa | không sửa file |
| **W6** | Gemini 3 Pro · `clink` vai `planner` (**chỉ khi user ghi "kèm spec M2"**) | Viết nháp `Design_v2/SPEC_M2.md` (Gã Đầu Lĩnh 2 pha, Đội trưởng Bóng Gậy, cướp cầu bùn, đập niêu + câu hỏi cho user); Opus lưu file. Sau đó M2-04 → M2-07 mới làm | `Design_v2/SPEC_M2.md` |
| **W7** | User (Unity Editor) | Focus Unity → Console 0 lỗi → Test Runner EditMode (79 test) → Play `Art_SoiVat`, `Man1_HaDe`, `Art_Man1` → build PC + WebGL | — |
- **Thứ tự khi "chạy":** W4, W2, W3 chạy nền cùng lúc → Opus làm W1 → cả ba xong thì W5 → sửa lỗi → W4 đánh dấu xong → cập nhật file này → báo user làm W7.
- **Gemini Antigravity (IDE):** Opus không điều khiển được. Nếu user muốn Antigravity làm M2 thay Sonnet thì ghi "M2 cho Antigravity": W2 bỏ, Antigravity nhận đúng phạm vi W2.
- **Mỗi subagent:** đọc file này + `AGENTS.md` + mục GDD liên quan, chỉ sửa file của mình, Roslyn 0/0 (cả `UNITY_WEBGL`) trước khi báo xong, ghi 1 mục ngắn vào Last Completed.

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
- ✅ **`Design_v2/SPEC_M2.md`**: Q1–Q6 chốt theo đề xuất 25/12. Bắt đầu code S0 sau khi W7 qua. Lời thoại của trùm và của ông vẫn cần user duyệt riêng.
- ❓ Luật +30% lợi thế vật đang tính cho mọi kiểu choáng (GDD: "choáng/mất thế"): cần user xác nhận.
- ❓ Bậc nhảy chưa có hình HD (cần ảnh phản tre/ván từ Flow). `productName` vẫn là `_tmp_unity_project` (ProjectSettings, chờ user).
- ✅ Đã chốt: đồ họa HD (D14) · nền tảng PC/WebGL/PS5/Switch (D13) · 60 fps (`FrameRateBootstrap`) · map liền mạch, mỗi màn 1 scene · gió thổi trái → phải.
