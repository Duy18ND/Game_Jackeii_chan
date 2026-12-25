# SPEC M2 · Trùm màn 1 và hai mini game

> **Trạng thái: BẢN NHÁP, chờ người dùng duyệt. Chưa được code theo file này.**
> Viết 25/12/2026 cho M2-04, M2-05, M2-06, M2-07. Luật gốc: `GDD_V2.md` mục 5, 6, 12, 13, 14.3 và `Design/docs/04_MAN_CHOI_VA_TRUM.md` mục 2.

**Ký hiệu**
- **[Chốt]** lấy từ concept. **[GDD]** đã có trong GDD v2 hoặc `Design/`, đã duyệt.
- **[Mới]** spec này thêm để làm được, cần bạn duyệt. Mọi con số [Mới] nằm trong ScriptableObject, chưa chơi thử.

Khung hình tính ở 60 khung/giây: khởi / ra đòn / hồi.

---

## 0. Bạn cần trả lời (nhắn "chốt hết" nếu đồng ý với mọi đề xuất)

| # | Câu hỏi | Đề xuất | Vì sao phải hỏi |
| --- | --- | --- | --- |
| Q1 | Vật thắng trùm khi trùm còn nhiều máu thì sao? | Trùm ngã, mất 20 máu, **chưa thua**. Chỉ thua khi máu đã xuống ngưỡng (mục 1.2) | Theo code hiện tại, một keo vật thắng là địch thua ngay. Vậy trùm 160 máu có thể thua sau một lần bấm K |
| Q2 | Tha Đội trưởng Bóng Gậy được mấy Tâm? | **+2**, như lính | Tài liệu chỉ ghi +2 cho lính, +5 cho trùm, không nói trùm phụ |
| Q3 | Cây côn Gã Đầu Lĩnh bỏ lại nhặt được khi nào? | **Sau khi trận kết thúc** | Trường tay không đi qua là tự nhặt. Cầm côn thì K thành ném, hết vật được, đúng lúc cần vật để kết thúc |
| Q4 | Cướp cầu bùn hòa điểm? | Tính là **không thắng**, chơi lại được | Tài liệu chỉ nói đội nhiều điểm thắng |
| Q5 | Thưởng mini game khi chơi lại? | Tiền và thuốc chỉ nhận **1 lần mỗi ô lưu**; đập niêu tính theo kỷ lục số niêu | Không giới hạn thì cày được tiền vô hạn |
| Q6 | Uống thuốc hồi bằng nút nào? | **Để M5-02.** Ở M2 chỉ cộng vào `potionCount` | Thuốc hồi là phần thưởng cầu bùn, nhưng GDD mục 2 chưa có nút dùng thuốc |

---

## 1. Phần dùng chung (làm trước, gọi là S0)

### 1.1 Những chỗ code hiện tại chưa hỗ trợ trùm

| Chỗ | Hiện tại | Cần thêm |
| --- | --- | --- |
| `GrappleSystem.ResolveSapNgaInput` | Vật thắng luôn gọi `RecordSpareEnemy()` (+2) | Mục tiêu cho biết kết quả keo vật: tha lính (+2), tha trùm (+5), hoặc chưa thua (+0) |
| `HealthComponent.ApplyHit` | Đòn nào trúng cũng gây choáng và đẩy lùi | Trùm có thể chặn phần choáng và đẩy lùi. Nếu không, J, J, J lặp lại sẽ giữ trùm đứng yên đến hết trận |
| `EnemyBrain` | Bị trúng là hủy đòn. Đòn thứ hai chỉ chạy với loại tay không | Cho đòn nối tiếp và độ lì, đặt trong `EnemyDef` |
| `BossPhaseController.ResetEncounter` | Luôn về pha 0 | Thêm hàm chơi lại từ **đầu pha hiện tại** [GDD mục 9] |
| `CombatArenaSection` | Chỉ nhận `EnemyBrain`, không báo khi xong | Thêm sự kiện xong đoạn, và đoạn khóa riêng cho trùm |

Chỉ **thêm** thành viên hoặc interface mới, không đổi chữ ký public đã có (luật H1). Địch thường phải chạy y như cũ khi không dùng phần thêm.

Ghi nhận ngoài phạm vi: `EnemyDef.dropWeaponId` đã có dữ liệu nhưng chưa có code nào dùng, nên Lính Bóng hiện **chưa rơi binh khí**. Nên sửa trong đợt sửa lỗi, trước S0.

### 1.2 Luật vật trùm [Mới, Q1]

| | Trên ngưỡng | Từ ngưỡng trở xuống |
| --- | --- | --- |
| Vào thế bằng K | Chỉ khi trùm đang **thở** hoặc **mất thế**. Lúc khác thì trượt tay | Như bên trái, cộng thêm sau khi thoát hoặc né cú nắm |
| Vật thắng | Ngã 1 giây, −20 máu nhưng không xuống dưới 1 | **Thắng trận**, trùm quỳ chịu thua |
| Tâm | 0 | Theo trùm |
| Nội khí | +60 [GDD] | +60 [GDD] |

Ngưỡng: Gã Đầu Lĩnh **25%** máu, Đội trưởng Bóng Gậy **50%**.

- "Thở" không phải choáng, nên không được +30% lợi thế. "Mất thế" thì theo quyết định +30% đang chờ bạn trong `PROGRESS.md`.
- Trùm hết máu do đòn thường: thắng, 0 Tâm [GDD].
- Khi trùm quỳ: trận dừng, khóa điều khiển đến lúc chuyển cảnh. Người chơi không thể lỡ tay đánh kẻ đang quỳ, và không cộng thêm +1 "để yên".

### 1.3 Độ lì [Mới]

| Trùm đang | Đòn nhẹ | Tụ lực | Hóa giải |
| --- | --- | --- | --- |
| Ra đòn hoặc di chuyển | Mất máu, không khựng, không lùi | Mất máu, khựng 0,3 giây, **hủy đòn đang khởi** | Mất thế 0,6 giây [GDD] |
| Thở | Trúng đủ, khựng như địch thường | Như bên trái | |

Mỗi lần thở chỉ khựng tối đa đến hết thời gian thở, không kéo dài thêm.

### 1.4 Đoạn khóa của trùm
1. Vào vùng: khóa camera, dựng tường, hiện thanh máu và tên trùm.
2. Chụp điểm Tâm lúc bắt đầu.
3. Trường chết: trùm về **đầu pha hiện tại**, xóa lính gọi ra, trả Tâm về mức đã chụp, Trường đầy máu.
4. Thắng: lính còn lại bỏ chạy (không cộng trừ Tâm), mở tường, phát sự kiện xong đoạn.

---

## 2. M2-04 · Gã Đầu Lĩnh (`ga_dau_linh`)

**Dạy người chơi:** đọc độ cao đòn, chờ lúc trùm thở, nghe trống để kết thúc bằng vật.
**Nơi:** đầu đê, ngoài trời. Nền phẳng, rộng một khung hình (24 đơn vị), không bậc nhảy.
**Máu:** 160, pha 2 từ 50% [GDD].

### 2.1 Đòn

| id | Tên | Độ cao [GDD] | Sát thương | Khung | Tầm | Cách tránh |
| --- | --- | --- | --- | --- | --- | --- |
| `gdl_quet_con` | Quét côn | Cao | 14 | 28 / 6 / 24 | 3,0 | Ngồi, hoặc đỡ |
| `gdl_bo_con` | Bổ côn | Giữa, đòn nặng | 18 | 34 / 5 / 30 | 2,4 | Đỡ hoặc hóa giải |
| `gdl_dam_lao` | Đâm lao | Thấp | 12 | 30 / 14 / 28 | lao 5,0 | Nhảy |
| `gdl_nam` | Lao vào nắm | Nắm | 15 nếu bị quật | trống báo theo độ khó | lao 3,5 | Nhảy, lùi, ngồi, hoặc thoát nắm |

Sát thương, khung và tầm là [Mới]. Vùng trúng đòn:
- Đòn Cao: cạnh dưới từ **2,0** trở lên, vì Trường ngồi cao 1,8.
- Đòn Thấp: cạnh trên không quá **0,8**. Cú nhảy cao 2,5 ở trên mức này khoảng 0,58 giây, đủ qua 14 khung ra đòn.

### 2.2 Pha 1: quét côn (100% đến 50%) [Chốt lối đánh]

1. Tiến tới tầm 2,5 đơn vị.
2. Ra 3 đòn lấy từ ba đòn côn, nghỉ 0,5 giây giữa các đòn. Không lặp cùng một đòn hai lần liền.
3. **Thở 1,5 giây** [GDD]: chống côn, cúi người, có biểu tượng. Đây là lúc đánh hoặc vật.
4. Lặp lại. Lượt đầu luôn theo thứ tự quét, bổ, đâm lao để người chơi thấy đủ ba đòn.

### 2.3 Pha 2: gọi Lính Bóng (50% đến 25%) [Chốt lối đánh]

- Vào pha: hô 1 giây, không nhận sát thương trong lúc hô.
- Gọi **2 `linh_bong_tay_khong` mỗi 15 giây** [GDD], một từ mỗi mép. Cùng lúc **không quá 2 lính** [Mới]: đủ 2 thì bỏ lượt gọi.
- Chỉ dùng lính tay không để không có binh khí rơi làm hỏng thế vật.
- Trùm đánh như pha 1. Không ra đòn trong 0,5 giây sau khi một lính vừa ra đòn.

### 2.4 Bỏ côn (dưới 25% máu) [GDD]

Là trạng thái cuối của pha 2, không phải pha 3. Thanh máu vẫn chỉ có một nấc ở 50%.

1. Trùm quăng côn ra nền xa (Q3), ngừng gọi lính.
2. Lặp: trống `vao_the` báo → lao vào nắm.

| Người chơi | Kết quả |
| --- | --- |
| Né cú nắm | Trùm hụt chân, hở **1 giây** |
| Bị nắm, thoát đúng hướng | Trùm mất thế 0,8 giây (số có sẵn trong `GrappleConfig`) |
| Bị nắm, bấm sai | Trường bị quật, −15 máu |

3. Trong lúc trùm hở, bấm K → trống `sap_nga` → bấm đúng hướng là **thắng trận, +5 Tâm** [GDD].
4. Trường đang cầm binh khí thì hiện nhắc "Q: cất binh khí để vật".

### 2.5 Kết thúc
- Rơi `con` [GDD]. Phát sự kiện để nối tranh kể 1.4 (làm ở M3).
- Câu nói của trùm: chưa viết, cần bạn duyệt lời riêng.

### 2.6 Xong khi
- [ ] Mỗi đòn tránh được đúng cách ghi trong bảng.
- [ ] J, J, J lặp lại không khóa được trùm.
- [ ] Thắng được bằng cả hai cách: vật (+5 Tâm) và đánh gục (0 Tâm).
- [ ] Chết ở pha 2 thì trùm bắt đầu lại ở 50% máu, không còn lính cũ, Tâm không cộng dồn.
- [ ] Không bao giờ quá 2 lính.
- [ ] Test EditMode: chọn đòn không lặp, ngưỡng vật, Tâm theo cách thắng, về đầu pha, trần số lính.

---

## 3. M2-05 · Đội trưởng Bóng Gậy (`doi_truong_bong_gay`)

**Dạy người chơi:** ngồi rồi nhảy. Là bài tập trước khi gặp Gã Đầu Lĩnh.
**Nơi:** đường đê, trước trùm chính. **Máu:** 70 [GDD].
**Hình:** Lính Bóng Gậy to hơn khoảng 15%, khăn đổi màu. Dùng lại `EnemyBrain`.

| id | Tên | Độ cao | Sát thương | Khung |
| --- | --- | --- | --- | --- |
| `dt_quet_cao` | Quét vòng một | Cao [GDD] | 10 | 26 / 5 / 8 |
| `dt_quet_thap` | Quét vòng hai | Thấp [GDD] | 10 | 22 / 5 / 26 |
| `dt_thuc_gay` | Thúc gậy [Mới] | Giữa | 8 | 20 / 4 / 20 |

- Hai vòng quét luôn đi liền nhau. Từ lúc vòng một chạm đến lúc vòng hai chạm là **35 khung**, nằm trong 36 khung bất tử sau trúng đòn. Trúng vòng một thì không ăn luôn vòng hai.
- Dấu báo vòng hai hiện ngay khi vòng một kết thúc.
- Nhịp đánh: quét hai vòng → thúc gậy → quét hai vòng → **thở 1,2 giây**.
- Không gọi lính, không chia pha.
- Vật thắng từ 50% máu trở xuống là thắng (Q1), Tâm theo Q2. Rơi `gay_tre`.

**Xong khi**
- [ ] Ngồi rồi nhảy thì qua cả hai vòng, không mất máu.
- [ ] Trúng vòng một không bị trúng tiếp vòng hai.
- [ ] Năm Lính Bóng cũ chạy y như trước, test M1 vẫn qua.

---

## 4. M2-06 · Cướp cầu bùn [Chốt: có, khoảng 2 phút]

### 4.1 Luật

Trường đấu 2 trai làng, đồng đội chỉ trang trí [GDD]. **Không có đòn đánh, không ai mất máu.**

| Việc | Thông số |
| --- | --- |
| Thời gian | 120 giây [GDD] |
| Sân | Một khung hình, camera khóa. Hố của Trường ở x = +10, của trai làng ở x = −10, cầu ở giữa [Mới] |
| Tốc độ trong bùn | 4 × 0,6 = 2,4 đơn vị/giây [GDD] |
| Khi cầm cầu | thêm × 0,8 = 1,92 đơn vị/giây [GDD] |
| Trai làng không cầm cầu | 2,2 đơn vị/giây [Mới], nên đuổi kịp người cầm cầu |
| Nhảy | cao 1,5 đơn vị vì bùn [Mới]. Đang cầm cầu thì không nhảy |
| Ghi điểm | Mang cầu tới hố của mình: 1 điểm, cầu về giữa sau 1,5 giây |

### 4.2 Nút

| Nút | Không cầm cầu | Đang cầm cầu |
| --- | --- | --- |
| K | Cầu nằm đất: nhặt. Sát người cầm cầu: giành cầu | |
| L | Đẩy: đối thủ sát người lùi 1,5 đơn vị, khựng 0,6 giây, chờ 1,5 giây mới đẩy tiếp | Như bên trái |
| J, I, Q | Tắt | Tắt |

**Giành cầu:** một keo ngắn, gồm 0,8 giây bấm J để ghì rồi một mũi tên hướng, cửa sổ theo độ khó như khi vật. Đúng thì lấy được cầu, sai thì khựng 0,6 giây. Bị giành thì bấm **ngược** mũi tên để giữ, như luật thoát nắm.

**Không gọi thẳng `GrappleSystem`:** mỗi lần thắng nó cộng Tâm và nội khí, người chơi sẽ cày được cả hai. Chỉ dùng lại phần tính toán ở `GrappleCalculator`.

### 4.3 Trai làng

| Tình huống | Người 1 | Người 2 |
| --- | --- | --- |
| Cầu tự do | Chạy tới cầu | Đứng giữa cầu và hố của Trường |
| Trường cầm cầu | Đuổi, vào giành | Chặn đường |
| Đồng đội cầm cầu | Mang về hố | Cản Trường |

- Chờ ít nhất 2 giây giữa hai lần vào giành. Không để cả hai giành cùng lúc.
- Tỉ lệ trai làng giữ được cầu khi bị Trường giành đúng hướng: 0%. Kết quả luôn do người chơi.

### 4.4 Kết quả
- Thắng: 1 thuốc hồi, 30 tiền [GDD], một câu khen của ông [GDD, lời cần duyệt].
- Thua hoặc hòa: đi tiếp hoặc chơi lại. Không ảnh hưởng truyện [GDD].
- Trai làng là người trong hội: lời thoại vui vẻ, không chê cười ai.

**Xong khi**
- [ ] Chơi hết 120 giây, có thắng, thua, hòa.
- [ ] Tâm, nội khí và máu trước và sau trận bằng nhau.
- [ ] Chơi lại không nhận thưởng lần hai.
- [ ] Test EditMode: tính điểm, tốc độ, kết quả hòa, thưởng một lần.

---

## 5. M2-07 · Đập niêu

- **3 lượt**, mỗi lượt một niêu [GDD]. Trường đứng yên cầm gậy, chỉ dùng J.
- Mỗi lượt: thấy niêu đung đưa 1,5 giây → màn tối dần trong 1 giây như bị bịt mắt → **4 tiếng mõ đều nhau** → bấm J đúng vào **nhịp thứ 5**, nhịp này không có tiếng [Mới].

| Lượt | Khoảng cách hai nhịp |
| --- | --- |
| 1 | 0,80 giây |
| 2 | 0,65 giây |
| 3 | 0,50 giây |

| Độ khó | Bấm lệch tối đa |
| --- | --- |
| Dễ | ±0,15 giây |
| Thường | ±0,10 giây |
| Khó | ±0,07 giây |

- Tính theo lúc **bấm** J, không theo lúc gậy chạm. Mỗi lượt chỉ tính lần bấm đầu tiên sau tiếng mõ thứ 4.
- Đo nhịp bằng `AudioSettings.dspTime` để không lệch tiếng. WebGL cần thử riêng vì tiếng có thể trễ.
- **Người tắt tiếng:** mỗi tiếng mõ kèm biểu tượng nháy trên nền tối, theo tinh thần biểu tượng trống đã chốt.
- Thưởng 20 tiền mỗi niêu vỡ [GDD]. Tiếng mõ là mõ hội làng tự tạo, không dùng nhạc nghi lễ.

**Xong khi**
- [ ] Đủ 3 lượt, bấm sớm, đúng, trễ đều có phản hồi khác nhau.
- [ ] Tắt tiếng vẫn chơi được.
- [ ] Test EditMode: cửa sổ bấm theo độ khó, chỉ tính lần bấm đầu, thưởng theo kỷ lục.

---

## 6. Chia việc

| Bước | Việc | Model | File được sửa |
| --- | --- | --- | --- |
| 1 | **S0** phần dùng chung (mục 1) | Opus | `Player/GrappleSystem.cs`, `Combat/HealthComponent.cs`, `Enemies/{EnemyBrain,EnemyDef,CombatArenaSection}.cs`, `Enemies/Bosses/` |
| 2a | M2-04 Gã Đầu Lĩnh | Opus | `Enemies/Bosses/GaDauLinh/` (mới), `Data/Bosses/`, `Tests/M2BossTests.cs` |
| 2b | M2-05 Đội trưởng | Sonnet | `Data/Enemies/` và `Data/Attacks/` (chỉ file mới), `Tests/M2CaptainTests.cs` |
| 2c | M2-06, M2-07 | Gemini | `Scripts/MiniGames/` (mới), `Data/MiniGames/`, `Tests/M2MiniGameTests.cs` |
| 3 | Đặt vào scene thử | Opus, một mình | `Editor/M0SceneBuilder.cs` |
| 4 | Soát chéo | Gemini soát 1, 2a, 2b. Opus soát 2c | chỉ đọc |
| 5 | Chơi thử, chỉnh số | Bạn | ScriptableObject |

- Bước 1 phải xong và qua test cũ rồi mới chạy 2a, 2b, 2c song song. 2b cần thêm code thì báo Opus, không tự sửa file của bước 1.
- **Điều kiện bắt đầu:** phần M1 và M2 đang có đã chạy trong Unity, Console 0 lỗi, test EditMode qua.
- Hình tạm dùng khối màu. Tranh tham khảo đã có trong `art_ref/`: `ga_dau_linh_chuan`, `doi_truong_bong_gay_chuan`, `cau_cu_chuoi_01`, `nieu_dat_01`.
