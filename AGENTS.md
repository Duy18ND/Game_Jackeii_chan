# AGENTS.md · Hậu Duệ Hắc Hổ

Hướng dẫn cho agent AI (Gemini, Claude hay bất kỳ agent nào) làm việc trong dự án này. Đọc hết file này trước khi viết code.

## 1. Dự án là gì

Game hành động màn ngang 2D làm bằng **Unity 6 (URP 2D)**, hình HD vẽ tay theo tinh thần tranh Đông Hồ (đổi từ pixel art ngày 23/12/2026, `Design_v2/GDD_V2.md` mục 0 dòng 12), chơi trên **PC (Windows), PS5 và Nintendo Switch (OLED)**, kèm bản WebGL thử trên itch.io (nền tảng đổi 23/12/2026, người dùng duyệt, xem `Design_v2/GDD_V2.md` mục 18). Một người làm. Trường, đô vật trẻ của làng Hạ Đê (làng hư cấu ở đồng bằng Bắc Bộ), đi tìm em gái Lam, người đã tự bỏ đi theo môn phái Thập Bát Môn. Chiến đấu xoay quanh **đánh, đỡ đúng lúc và vật ngã theo nhịp trống hội vật**; quật ngửa để tha đối thủ cộng điểm Tâm ẩn, quyết định ba kết cục.

Phạm vi bản đầu (đã chốt): **màn 1, 2, 3 và hồi tưởng của Lam**, khoảng 45 đến 60 phút, 4 trùm (Gã Đầu Lĩnh, Thủy Xà, Lão Cà Kheo, Lam), 5 trong 9 chiêu Hắc Hổ quyền, chưa có kết cục (dừng sau trận với Lam), tiếng Việt, PC và WebGL. PS5 và Nintendo Switch (OLED) port ở mốc M8 sau bản đầu.

## 2. Tài liệu nào là chuẩn

Thứ tự ưu tiên khi các nguồn khác nhau:

1. **`Design/docs/01_CONCEPT.md`**: concept đã duyệt, xuất nguyên văn. Mục “Quyết định đã chốt” là 8 quyết định của người dùng. Thứ gì concept nói là luật.
2. **`Design/docs/03_LOI_CHOI_CACH_CHOI.md`**: luật chơi chi tiết (điều khiển, đánh, đỡ, hóa giải, thế tấn, thế vật và nhịp trống, nội khí, chiêu, binh khí, độ khó, giao diện, camera).
3. **`Design/docs/04_MAN_CHOI_VA_TRUM.md`**: từng màn, từng đoạn, từng trùm và các pha.
4. **`Design/docs/02_COT_TRUYEN.md`**: ba hồi, cảnh, nhân vật, điểm Tâm, ba kết cục, trang quyền phổ.
5. **`Design/data/*.json`**: cùng nội dung ở dạng dữ liệu để nạp vào ScriptableObject.
6. **`Design/images/`**: sơ đồ và bảng màu tham khảo, không phải hình trong game.

**Ký hiệu [Chốt] và [Đề xuất]** (trong file .md) và trường `trang_thai: "chot"` / `"de_xuat"` (trong .json):

- **Chốt**: lấy từ concept đã duyệt. Không tự đổi.
- **Đề xuất**: Claude thêm để đủ làm prototype (phần lớn các con số, tay cầm, cách bấm chiêu, luật cướp cầu bùn, phân bổ trang quyền phổ). Được dùng, nhưng đặt trong ScriptableObject để chỉnh, và khi chơi thử thấy không ổn thì báo người dùng chứ không âm thầm đổi tài liệu.

Quy tắc:

- **Không tự đổi luật hay nội dung đã chốt.** Không thêm tính năng ngoài phạm vi bản đầu (màn 4, màn 5, kết cục, tiếng Anh, tiếng Nhật, chơi hai người) khi người dùng chưa yêu cầu.
- Gặp chỗ tài liệu không nói, chọn cách đơn giản nhất, ghi `// TODO(thiết kế): ...` trong code và báo người dùng.
- Mọi con số cân bằng (máu, sát thương, khung hình, thời gian, Tâm) nằm trong ScriptableObject, không viết cứng trong code.

## 3. Luật nội dung (bắt buộc)

- Truyện **hoàn toàn hư cấu**: không nhân vật nào mang họ, ghi tuổi, hay lấy theo tên, khuôn mặt, chuyện đời của người thật.
- Không câu thoại, hình hay tên nào chê cười người Nam Định hay một vùng quê nào.
- Địa danh trong game chỉ dùng tên đặt ra: Hạ Đê, Bến Vạn, Cồn Muối, Cống Đá, Am Mười Tám.
- **Không có trận đánh nào trong nơi thờ tự.** Đình, chùa, nhà thờ đá chỉ là phông nền xa.
- Không dùng tên Nhất Nam, Vovinam hay môn phái có thật nào cho nhân vật.
- Không dùng nhạc nghi lễ tín ngưỡng (như hát văn) làm nhạc đánh nhau.
- Không dùng nhân vật, màn, hình hay tên của bất kỳ game nào có sẵn.

## 4. Quy ước

- **Ngôn ngữ:** chữ người chơi đọc (UI, thoại, tên chiêu, tên màn) bằng tiếng Việt có dấu, đúng tên trong tài liệu. Code, tên class, biến, comment kỹ thuật bằng tiếng Anh.
- **Mã định danh (id)** cố định, dùng trong code, ScriptableObject và tên file. Danh sách đầy đủ trong `data/`. Tóm tắt:

| Loại | id |
| --- | --- |
| Nhân vật chơi được | `truong`, `lam` |
| Trùm | `ga_dau_linh`, `thuy_xa`, `lao_ca_kheo`, `lam_boss`, `do_sat`, `ba_muoi_tam` |
| Địch thường | `linh_bong_tay_khong`, `linh_bong_dao`, `linh_bong_gay`, `linh_bong_nem_bun`, `linh_bong_vat` |
| Màn | `man1_ha_de`, `man2_ben_van`, `hoi_tuong_lam`, `man3_con_muoi`, `man4_cong_da`, `man5_am_muoi_tam` |
| Binh khí | `tay_khong`, `gay_tre`, `con`, `xich`, `dao`, `song_kiem` |
| Chiêu | `ho_xuat_son`, `ho_vi_tao`, `ho_trao`, `ho_khieu`, `ho_phuc`, `ho_duoc_gian`, `ho_bao_son`, `hac_ho_lien_hoan`, `ho_quy_son` |
| Tín hiệu trống | `vao_the`, `qua_nguy`, `sap_nga`, `phan_thang_bai` |
| Nhịp chèo | `nhip_hoi`, `nhip_don`, `nhip_lang` |
| Kết cục | `dong_cua_vo_duong`, `hai_nga_duong`, `truyen_quyen` |

- **C#:** PascalCase cho class, camelCase cho biến, một class một file, namespace `HacHo`. Tên hệ thống gợi ý: `PlayerController`, `FighterMotor`, `AttackDef`, `ComboRunner`, `GuardSystem`, `StanceSystem`, `GrappleSystem`, `DrumCueService`, `InnerEnergy` (nội khí), `WeaponDef`, `WeaponHolder`, `SpecialMoveDef`, `EnemyDef`, `EnemyBrain`, `BossDef`, `BossPhaseController`, `ArenaSection`, `StageDef`, `TamTracker`, `SaveSystem`, `StoryPanelPlayer`.
- **Tên file asset:** chữ thường, không dấu, nối bằng gạch dưới (`truong_di_4f.png`).
- **Đơn vị:** khung nhìn **24×13,5 đơn vị**, nhân vật cao **3 đơn vị** (gốc là khung 384×216 ở PPU 16, giữ nguyên khi đổi sang HD). Ảnh map HD nhập **PPU 56**; sprite khác chọn PPU sao cho kích thước thế giới đúng bảng này. Thời gian của đòn tính bằng **khung ở 60 khung/giây** trong dữ liệu; code đổi sang giây.
- **Nền tảng:** PC (Windows), WebGL (bản thử), PS5, Nintendo Switch (OLED). Ngân sách hiệu năng theo Switch (máy yếu nhất: khoảng 2,5 GB RAM cho game, 60 khung/giây ở 720p cầm tay và 1080p cắm TV, nạp từng màn). Code không phụ thuộc nền tảng: lưu game qua `ISaveBackend`, nhập liệu chỉ qua Input System, mọi `#if` theo nền tảng gom về một chỗ. Chi tiết: `Design_v2/GDD_V2.md` mục 18.
- **Vật lý:** dùng `Rigidbody2D` kiểu Kinematic hoặc tự viết bộ di chuyển; hitbox và hurtbox bằng `Collider2D` trigger trên layer riêng (`Hitbox`, `Hurtbox`). Không dùng va chạm vật lý để tính đòn.

## 5. Cấu trúc thư mục đề xuất

```
<Thư mục dự án>/
├─ AGENTS.md                  (bản chép từ Design/AGENTS.md)
├─ Design/                    (gói thiết kế này, Unity không nhập)
│  ├─ docs/  data/  images/
├─ Assets/
│  └─ _Project/
│     ├─ Art/                 (Sprites/, Tiles/, UI/, Story/ cho tranh kể)
│     ├─ Audio/               (Drum/, Music/, Sfx/)
│     ├─ Data/                (ScriptableObject: Attacks/, Weapons/, Enemies/, Bosses/, Moves/, Stages/, Difficulty/)
│     ├─ Input/               (HacHoControls.inputactions)
│     ├─ Prefabs/
│     ├─ Scenes/              (Boot, MainMenu, Story, Man1_HaDe, Man2_BenVan, HoiTuong_Lam, Man3_ConMuoi)
│     ├─ Scripts/
│     │  ├─ Core/             (game loop, sự kiện, độ khó)
│     │  ├─ Player/           (di chuyển, đánh, đỡ, thế tấn, thế vật, nội khí, binh khí)
│     │  ├─ Combat/           (AttackDef, hitbox, hurtbox, sát thương, choáng)
│     │  ├─ Enemies/          (EnemyBrain, Lính Bóng, trùm)
│     │  ├─ Stage/            (ArenaSection, camera khóa, spawn)
│     │  ├─ Story/            (tranh kể, Tâm, trang quyền phổ)
│     │  ├─ Audio/            (DrumCueService)
│     │  ├─ UI/
│     │  ├─ Save/
│     │  └─ Debug/            (bật tắt hitbox, hồi máu, đầy nội khí, đổi độ khó, chạy chậm)
│     └─ Tests/               (EditMode test cho tính sát thương, khung hóa giải, Tâm, chọn kết cục)
```

## 6. Hình, camera, ánh sáng

- **Camera:** khung nhìn **24×13,5 đơn vị** (bằng khung 384×216 cũ ở PPU 16), camera orthographic size 6,75. **Không dùng Pixel Perfect Camera** từ 23/12/2026: hình đổi sang HD theo ảnh gốc, người dùng duyệt (`Design_v2/GDD_V2.md` mục 0 dòng 12 và mục 15.1). Camera theo Trường trên trục ngang, khóa khi vào đoạn đánh.
- **Một mặt phẳng ngang có nhảy**, không có trục chiều sâu (W nhảy, S ngồi). Đây là cách gói hiểu concept; nếu người dùng muốn kiểu đi lên xuống chiều sâu thì hỏi trước khi làm.
- **Ánh sáng:** dùng URP 2D Renderer, M0 chỉ có **Global Light 2D cường độ 1** (trông phẳng, đúng kiểu tranh khắc gỗ). Đèn, đuốc cho đêm lũ và hang là đề xuất cho sau, **chưa được người dùng chốt**, đừng làm.
- **Thông số nhập sprite** (khi có hình): hình HD, ảnh map ở `Art/MapHD/` nhập PPU 56, Filter Mode Bilinear, nén High Quality, không mipmap (`ArtImportPostprocessor` tự đặt); pivot Bottom Center cho nhân vật. Kích thước thế giới giữ như bảng đơn vị ở mục 4 (nhân vật 3 đơn vị). Hình nhân vật làm sau phải cùng kiểu HD, không làm pixel 8 màu.
- **Hình tạm:** M0 dùng khối màu (hình chữ nhật, viên nang) theo bảng màu `data/bang_mau.gpl`; Trường màu nâu đất, Lính Bóng màu xanh chàm, hitbox đỏ son khi bật debug.
- **Phông chữ:** cần phông pixel có đủ dấu tiếng Việt.

## 7. Lộ trình M0

Concept đã chốt thứ tự làm: **M0 = grey-box màn 1, di chuyển, đòn nhẹ và nặng, đỡ.** Hóa giải, thế vật có nhịp trống và Lính Bóng là M1. **Chỉ bắt đầu khi người dùng bảo bắt đầu.**

Làm từng bước, mỗi bước chạy được trong Editor rồi mới sang bước sau, xong mỗi bước báo ngắn bằng tiếng Việt:

1. **Dựng project:** Unity 6, mẫu 2D (URP), cấu trúc thư mục ở mục 5, scene `Man1_HaDe`. Pixel Perfect Camera 384×216, PPU 16. Cài Input System, tạo `HacHoControls.inputactions` với các hành động trong `data/dieu_khien.json` (bàn phím và tay cầm).
2. **Mặt đất xám:** một dải nền dài khoảng 120 đơn vị bằng Tilemap hoặc khối, vài bậc cao để thử nhảy. Parallax 2 lớp màu phẳng cho có cảm giác đi.
3. **Di chuyển:** A/D đi, W nhảy, S ngồi (hitbox thấp xuống 60%), quay mặt theo hướng đi. Số trong `data/so_lieu_chien_dau.json` (`di_chuyen`). Camera theo Trường.
4. **Dữ liệu đòn:** `AttackDef` (ScriptableObject) có sát thương, khung khởi, ra đòn, hồi, đẩy lùi, choáng. Tạo 5 đòn tay không theo `so_lieu_chien_dau.json` (`don`).
5. **Đánh:** J đòn nhẹ, chuỗi J, J, J; K đòn nặng; chuỗi J, J, K. Hitbox chỉ bật trong khung ra đòn. Có bộ đệm phím khoảng 8 khung để chuỗi mượt.
6. **Hình nộm và địch đứng:** một hình nộm có máu, nhận đòn, nháy khi trúng, ngã khi hết máu. Rồi một địch đơn giản đi tới và đấm mỗi 2 giây (đủ để thử đỡ; AI thật của Lính Bóng là M1).
7. **Đỡ:** giữ L giảm 80% sát thương, đẩy lùi nhẹ, sức đỡ vỡ sau 5 đòn nặng thì choáng 1 giây. Để sẵn chỗ cho hóa giải (cửa sổ khung tính từ lúc bấm L) nhưng chưa làm hiệu ứng, vì hóa giải thuộc M1.
8. **Máu và chết:** thanh máu Trường 100; hết máu thì hồi sinh ở đầu đoạn.
9. **Đoạn khóa (`ArenaSection`):** đi vào vùng thì camera khóa, dựng tường vô hình hai bên, sinh 3 địch đơn giản, sạch địch thì mở. Làm 1 đoạn.
10. **HUD tối thiểu:** máu, chỗ trống cho 3 đoạn nội khí (chưa chạy), tên đòn vừa ra (debug).
11. **Màn debug:** bật tắt hiện hitbox và hurtbox, hồi máu, chạy chậm 0,25×, đổi độ khó, in log khung hình của đòn.
12. **Bản chơi thử:** build PC (và thử build WebGL một lần để biết có chạy không). Báo người dùng: cảm giác đánh, chỗ số liệu cần chỉnh, việc gì đã làm khác tài liệu.

**M0 xong khi:** Trường đi, nhảy, ngồi, đánh được chuỗi nhẹ và nặng trúng hình nộm và địch, đỡ được đòn, một đoạn khóa chạy đúng, có màn debug, và có bản build chơi thử.

Sau M0 (người dùng quyết từng bước, theo concept):

- **M1:** hóa giải, thế vật với nhịp trống (4 tín hiệu, biểu tượng cho người tắt tiếng), Lính Bóng (5 biến thể).
- **M2:** binh khí, Gã Đầu Lĩnh, trò cướp cầu bùn.
- **M3:** màn 2 với thuyền nan và Thủy Xà.
- **M4:** hồi tưởng của Lam, màn 3, Lão Cà Kheo và trận với Lam.
- **M5:** đồ họa Đông Hồ, âm thanh, chỉnh độ khó, bản WebGL.
- *(Lộ trình hiện hành là `Design_v2/GDD_V2.md` mục 16, có thêm **M8: port PS5 và Nintendo Switch (OLED)**.)*

## 8. Cách làm việc với người dùng

- Người dùng làm theo từng giai đoạn: xong một bước thì dừng, báo ngắn bằng tiếng Việt, chờ duyệt rồi mới làm tiếp.
- **Hai AI làm song song** (Claude Code và Gemini Antigravity): lượt đầu đọc `PROGRESS.md` (bản gọn), ghi dòng của mình vào bảng khóa trước khi sửa, chỉ sửa trong phạm vi của mình, xong thì ghi 1 mục ngắn và trả khóa. Unity Editor chỉ một người dùng một lúc; kiểm code bằng Roslyn khi Editor bận. Lịch sử cũ nằm ở `PROGRESS_ARCHIVE.md`, chỉ đọc khi cần tra.
- Viết EditMode test cho tính sát thương (kể cả hệ số độ khó), cửa sổ hóa giải theo độ khó, cộng trừ Tâm và chọn kết cục theo `data/ket_cuc.json`.
- Không xoá hay viết đè file trong `Design/`; muốn đổi thiết kế thì đề xuất cho người dùng.
- Không tự thêm asset tải từ mạng có bản quyền không rõ; hình và tiếng tạm thì tự tạo.
