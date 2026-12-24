# Hậu Duệ Hắc Hổ · Prompt tạo ẢNH (Google Flow)

**File này chỉ có ẢNH.** Mọi video (hoạt ảnh, hiệu ứng, cảnh động, tranh kể chuyển động) nằm ở `Design_v2/PROMPT_VIDEO.md`. Hai file này thay cho 3 file cũ (`DANH_MUC_ASSET_VA_PROMPT.md`, `PROMPT_FLOW_ANIMATION.md`, `PROMPT_FLOW_KHAC_GO_V2.md`), bản cũ cất ở `Design_v2/_cu/`. Không có gì ở đây đổi luật chơi trong `GDD_V2.md`.

> **Tiến độ (23/12/2026):** file này **chỉ còn việc chưa làm** `[ ]` và **làm lại** `[↻]`. Mục đã xong đã xóa; bản đầy đủ ở `Design_v2/_cu/PROMPT_ANH_day_du_23-12.md`. Còn: **R18, 11 ảnh giao diện, 7 tranh kể**, map các màn sau. **Làm tiếp: mục 6.**

## Cài đặt Flow cho ảnh

- Chế độ **Hình ảnh** · model **Nano Banana 3** · chất lượng **2K** · số lượng **x4**, chọn 1 bản · gói Google AI Pro: **0 credits**.
- Tỉ lệ theo bảng dưới. Trước khi bấm tạo, kiểm biểu tượng khung hình trong ô nhập (hình vuông là đang để 1:1).

| Loại ảnh | Mục | Phong cách | Tỉ lệ | Nền |
| --- | --- | --- | --- | --- |
| Ảnh chuẩn nhân vật (R18) | 1 | Khung A (tham khảo sprite) | 16:9 | xanh `#00FF00` |
| Map các màn sau | 2 | **Khung B (khắc gỗ)**, nhìn ngang tuyệt đối | 16:9 | theo khung bố cục |
| Giao diện | 4 | Khung B | 1:1 hoặc 16:9 | giấy điệp trơn |
| Tranh kể (ảnh, bước 1) | 5 | **Khung B (khắc gỗ)** | 16:9 | cảnh đầy đủ |

## 0. Quy tắc chung

1. **Không ai phải vẽ tay.** Ảnh **map** (mục 2) được **script thu nhỏ ~4 lần và ép về đúng 8 màu** thành pixel art (Claude chạy, chỉ dọn chấm lẻ), nên mọi prompt map có câu `PIXEL-ART FRIENDLY` (nét dày, mảng lớn, không chi tiết li ti). **Nhân vật**: cách làm hoạt ảnh không vẽ tay đang chờ người dùng chọn (đề xuất: ảnh chuẩn → mô hình 3D Meshy → render nhìn ngang 48 px → ép 8 màu). Ảnh AI gốc không đưa thẳng vào `Assets/`. Riêng **tranh kể** có thể dùng gần như nguyên bản sau khi người dùng duyệt.
2. **Không để chữ trong hình.** Chữ thêm sau trong Unity.
3. **Mỗi prompt bên dưới đã ghép sẵn**: copy nguyên khung code, dán vào Flow.
4. **Đặt tên và lưu** đúng đường dẫn ghi ở từng mục (chữ thường, không dấu, gạch dưới).
5. **Tự kiểm trước khi đưa người dùng:** đúng 8 màu, viền đen dày, không chữ, không giống người thật hay nhân vật game/phim có sẵn, không võ phục karate/kung fu/ninja, không đánh nhau trong đình, chùa, nhà thờ.

## 1. Ảnh chuẩn nhân vật (còn R18)

**Ảnh chuẩn là gì:** một ảnh cố định cho **mỗi nhân vật có hoạt ảnh**, gồm nhân vật chơi được, quái, trùm và NPC. Nó giống chứng minh thư của nhân vật: mọi video của nhân vật đó đều lấy ảnh này làm khung đầu, nên Flow vẽ đúng người, đúng áo, đúng mặt.

**Trước khi bấm tạo:** trong ô nhập của Flow, bấm biểu tượng khung hình, chọn **16:9 (ngang)**. Biểu tượng hình vuông nghĩa là đang để 1:1.

Tất cả là **ẢNH, tỉ lệ 16:9**. Mỗi ảnh tạo 4 bản, chọn 1. Ảnh này làm **khung đầu** cho mọi video của nhân vật đó (số R.. được ghi trong từng prompt của `PROMPT_VIDEO.md`).


**[↻] R18 · Ảnh chuẩn `do_sat`** · **LÀM LẠI:** bản 22/12 giống võ sĩ sumo Nhật (búi tóc, khố kiểu sumo). Thêm vào prompt: `Vietnamese village wrestler, NOT a sumo wrestler, no topknot`. · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/do_sat_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: giant wrestler, bare-chested, black iron belt and iron wrist rings, wrestling loincloth, barefoot. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**Tiêu chí chung cho ảnh chuẩn:**

**Nền ảnh chuẩn và video:** ưu tiên nền xanh `#00FF00`. Vì khung tách ra chỉ để vẽ lại, **nền phẳng một màu** (kể cả giấy trơn) **vẫn dùng được**. Bỏ ảnh có cảnh vật, nhà, cây, con vật, dải đất, hoặc có từ 2 người trở lên.

**Chọn ảnh chuẩn (cả 6 ý mới giữ):** 1 nhân vật · quay mặt **sang phải** · thấy trọn từ đầu đến chân · nền phẳng một màu · trang phục đúng mô tả trong prompt (không thành võ phục karate, kung fu, ninja) · nét viền đen dày, màu phẳng kiểu Đông Hồ.

**Nhân vật chưa có ảnh chuẩn riêng:** `lam_boss` dùng R03 (`lam`); `hinh_nom_rom` là đồ vật (dùng `bu_nhin_rom` đã có); `nguoi_tren_be` chưa có, tạo khi làm tới màn 2 (ghép từ R26 `dan_lang`).

---

## 2. Map các màn sau (Khung B)

> ⚠️ **Hai luật của map:** (1) **Đồng nhất:** mỗi lần tạo luôn đính kèm **ảnh khung bố cục** (kẻ sẵn chân trời, mặt đất) và **ảnh mẫu phong cách** (sới vật đã duyệt); prompt cố định, chỉ đổi dòng *Scene / Objects*. (2) **Nối liền:** mỗi **màn là một map dài liền mạch**, đi từ khu này sang khu kia **không có màn đen, không có hình chờ**. Chỉ chuyển cảnh khi sang màn mới (tranh cuộn bản đồ) hoặc khi xem tranh kể.

#### Bộ ảnh cố định (đính kèm mỗi lần tạo)

| Ảnh khung bố cục | Dùng cho | Nội dung |
| --- | --- | --- |
| `art_ref/map/_khung/khung_toan_canh.png` | (A) toàn cảnh | chân trời nét đứt 55%, mặt đất nét đậm 78% |
| `art_ref/map/_khung/khung_noi.png` | (D1) đoạn nối | như toàn cảnh + 2 vạch dọc chia 3 phần (trái / chuyển / phải) |
| `art_ref/map/_khung/khung_phong_xa.png` | (B1) phông xa | chân trời 60%, dưới 70% để trống |
| `art_ref/map/_khung/khung_mat_dat.png` | (B2), (D2) mặt đất | mép đất ở 50% |
| `art_ref/map/_khung/khung_do_vat.png` | (C), (D3) đồ vật | nền xanh #00FF00, đường đất 85% |

**Ảnh mẫu phong cách:** `art_ref/map/man1_soi_vat_mau.png` (sới vật đã duyệt, **lưu file này trước**). Giữ ảnh này cho mọi màn để cả game cùng nét.

#### Cách làm trong Flow (mỗi ảnh)

1. Nano Banana 3, tỉ lệ **16:9** (khung đã 16:9), x4.
2. Thêm ảnh tham chiếu **đúng thứ tự ghi ở đầu mỗi mục** (ảnh 1, ảnh 2, ảnh 3). Prompt gọi ảnh theo số thứ tự.
3. Dán prompt. Không sửa phần đầu, chỉ khác dòng *Scene / Objects*.
4. Chọn ảnh: chân trời và mặt đất **đúng độ cao vạch**, không sót vạch kẻ, không nhìn từ trên xuống, nét và màu giống ảnh mẫu. Sai thì tạo lại, đừng sửa prompt.
5. Phông xa và dải đất: đặt 2 bản cạnh nhau để kiểm tra mép nối. Phông xa từ khu thứ 2 trở đi **không có núi** (núi là lớp chung), nên không cần khớp núi.
6. **Chọn bản nét dày, mảng to** hơn là bản nhiều chi tiết đẹp: chi tiết li ti sẽ mất khi thu nhỏ thành pixel.
7. Tải về, **lưu đúng tên ghi ở từng mục** vào `Design_v2/art_ref/map/` rồi báo Claude. Claude chạy script ra bản pixel (`art_ref/map/pixel/`) để duyệt, không cần vẽ gì.

### Các màn sau (màn 1 đã đủ, làm khi tới màn đó)

Dùng cùng cách của màn 1 (bản đầy đủ `_cu/PROMPT_ANH_day_du_23-12.md` mục 3.2–3.6; cả màn là một map liền, có đoạn nối giữa các khu): cùng 5 ảnh khung, cùng ảnh mẫu phong cách `man1_soi_vat_mau.png`. Mẫu prompt toàn cảnh (thay `<MẶT ĐẤT>` và `<CẢNH>`; phông xa, mặt đất, đồ vật thì chép prompt ở 3.3–3.4 và đổi dòng cuối):

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE GUIDE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as image 2: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat <MẶT ĐẤT> seen from the side, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: <CẢNH> Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**Mẫu phông xa (B1)** · ảnh 1 = `khung_phong_xa.png`, ảnh 2 = `man1_soi_vat_mau.png` · thay `<CẢNH XA>` (không núi, núi là lớp chung của màn, cắt từ phông xa khu đầu):

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a MIDDLE-DISTANCE LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything stands on it; below the faint lower dashed line keep only plain paper color #EFE6D2, nothing else. NO mountains, NO hills, NO clouds, NO sun: everything behind and between the objects is plain flat paper color #EFE6D2, because the mountain range and the clouds are separate shared layers. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: <CẢNH XA>. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark, mountains, hills.
```

**Mẫu mặt đất (B2)** · ảnh 1 = `khung_mat_dat.png`, ảnh 2 = `man1_soi_vat_mau.png` · thay `<MẶT ĐẤT>`:

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with <MẶT ĐẤT>, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**Mẫu bảng đồ vật (C, D3)** · ảnh 1 = `khung_do_vat.png`, ảnh 2 = `man1_soi_vat_mau.png` · thay `<N>` và các `<MÓN>`:

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: <N> separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) <MÓN 1>; (2) <MÓN 2>; (3) <MÓN 3>. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

Đoạn nối (D1, D2) và cảnh động (E): chép từ bản đầy đủ `Design_v2/_cu/PROMPT_ANH_day_du_23-12.md` mục 3.5–3.6, đổi tên khu.

#### Bậc nhảy màn 1 (bảng đồ vật, `man1_bac_nhay.png`)

**[ ] Bậc nhảy màn 1** · ảnh 1 = `khung_do_vat.png`, ảnh 2 = `man1_soi_vat_mau.png` · file lưu: `man1_bac_nhay.png` · 4 món, thay `<N>` bằng 4 và giữ nguyên các `<MÓN>` dưới đây:

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 4 separate platform pieces standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen strictly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Each platform is about 5 to 6 times wider than it is tall, with a flat, walkable top edge and thick black outline. Objects: (1) a bamboo plank bench top (phan tre), split bamboo planks tied on a low frame; (2) a wooden board laid across two short wooden posts; (3) a stack of rice-straw bales with a flat top; (4) a low earthen ledge with grass tufts on top. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, three-quarter view, fields or paths going into the distance, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

Dùng cho bậc nhảy (mặt trên phải phẳng, chạy được). Hình HD, không ép pixel (D14).

#### Màn 2: Bến Vạn và chợ phiên (`man2_ben_van`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man2_cho_phien` | Chợ phiên | `busy rural market day, rows of thatched stalls with baskets, clay jars, conical hats, carrying poles` |
| [ ] | `man2_sap_thuoc` | Sạp thuốc | `herbal medicine stall with hanging dried herbs, clay pots, mortar and pestle, a calm corner of the market` |
| [ ] | `man2_cau_tre` | Cầu tre ra bến | `long bamboo bridge over shallow water leading to a river landing, reeds, wooden posts` |
| [ ] | `man2_thuyen_nan` | Dãy thuyền nan | `row of round woven bamboo basket boats and narrow sampans tied together on a wide river, gentle waves` |
| [ ] | `man2_giua_song` | Giữa sông | `middle of a wide brown river, two sampans side by side, distant banks, overcast sky` |

#### Hồi tưởng của Lam (`hoi_tuong_lam`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `ht_san_nha` | Sân nhà | `courtyard of a rural family house at dusk, brick yard, haystack, water jar, straw training dummies` |
| [ ] | `ht_bo_ao` | Bờ ao | `fish pond behind the house at twilight, bamboo grove, lotus leaves, wooden stakes in the water` |

#### Màn 3: Cồn Muối (`man3_con_muoi`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man3_ruong_muoi` | Ruộng muối | `white salt fields in square plots, narrow earthen paths between them, salt piles, bright sun` |
| [ ] | `man3_rung_su_vet` | Rừng sú vẹt | `coastal mangrove forest with tangled roots above mud, wooden plank walkways; one version at low tide (mud flats) and one at high tide (water up to the roots)` |
| [ ] | `man3_leu_chai` | Lều chài | `fishermen's huts on the shore, drying nets, tall wooden stilts leaning on the wall` |
| [ ] | `man3_bai_trong` | Bãi trống | `wide empty sandy flat by the sea at rising tide, puddles, distant waves` |
| [ ] | `man3_kho_muoi` | Kho muối cũ | `inside an old abandoned salt warehouse, heavy wooden beams, dim light through gaps in the thatch roof, salt dust` |

#### Màn 4: Đêm lũ ở Cống Đá (`man4_cong_da`, để sau)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man4_than_de` | Thân đê trong mưa | `river dike at night in heavy rain, flood water rising, torches flickering, indigo dominant` |
| [ ] | `man4_be_chuoi` | Bè chuối | `rafts of banana trunks floating on a flooded field at night, rain` |
| [ ] | `man4_cong_da` | Cống đá | `old stone sluice gate on the dike with big wooden winches, water pressing against it` |

#### Màn 5: Am Mười Tám (`man5_am_muoi_tam`, để sau)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man5_hang_da` | Hang đá vôi | `limestone cave with stalactites, shafts of light, dripping water` |
| [ ] | `man5_song_ngam` | Sông ngầm | `underground river through a karst cave, a small boat, dark water` |
| [ ] | `man5_am` | Am trên đỉnh | `small hermitage of a martial sect on a limestone peak, training ground with weapon racks, clouds below` |

#### Các map khác

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `lang_nghi` | Làng nghỉ (giữa các màn) | `peaceful village corner with a training yard, the herbalist's stall, an old wrestler teaching, kapok tree` |
| [ ] | `ban_do_tranh_cuon` | Bản đồ tranh cuộn | `long hand scroll map in folk painting style showing a path from a riverside village, to a river market, to salt fields by the sea, to a dike, to limestone mountains` |

---

## 3. Mini game: hình còn thiếu

Các mini game màn 1 (keo vật thờ, thi vật trai làng, cướp cầu bùn, đập niêu) đã đủ hình. Còn thiếu, làm khi tới màn đó:

| | id | Mini game | Màn | Cần thêm |
| --- | --- | --- | --- | --- |
| [ ] | `dua_thuyen` | Đua thuyền nan | 2 | thuyền nan nhìn ngang có người chèo (video 226), cành cây chắn ngang sông (bảng đồ vật màn 2) |
| [ ] | `chem_hinh_nom` | Chém hình nộm | HT | `hinh_nom_rom` (có thể dùng `bu_nhin_rom`), cọc tre |
| [ ] | `di_ca_kheo` | Đi cà kheo | 3 | map `man3_bai_trong` |
| [ ] | `quay_toi_cong` | Quay tời cống (để sau) | 4 | map `man4_cong_da` |

## 4. Giao diện (Khung B)

Phần tử UI vẽ lại pixel trên canvas UI. Ảnh AI để chốt dáng và chất liệu (vải, gỗ khắc, giấy điệp, trống con). **Không có chữ trong hình.**

Lưu: `Design_v2/art_ref/ui/<id>_01.png`

**[↻] `ui_suc_do` · Thanh Sức đỡ** · **LÀM LẠI:** có người vẽ trong thanh.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: thin horizontal strip of sophora-yellow cloth with carved wood frame. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_o_binh_khi` · Ô binh khí** · **LÀM LẠI:** có người trong ô.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: square carved woodblock frame. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_mau_trum` · Thanh máu trùm** · **LÀM LẠI:** có người vẽ trong thanh.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: long vermilion cloth banner bar divided into segments. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_trong_sap_nga` · Biểu tượng `sap_nga`** · **LÀM LẠI:** có người đánh trống, icon nhỏ không đọc được.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with dense rapid strokes and an exclamation shape made of ink. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_trong_phan_thang_bai` · Biểu tượng `phan_thang_bai`** · **LÀM LẠI:** có người đánh trống, icon nhỏ không đọc được.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with a single bold ring. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_mui_ten` · Mũi tên hướng khi vật** · **LÀM LẠI:** có người trong mũi tên, nhỏ thì không đọc được.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: bold ink-brush arrow. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_khung_giay_diep` · Khung giấy điệp** · **LÀM LẠI:** có người giữa khung.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: rectangular paper-white panel with shimmering shell flecks and woodblock border. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_so_tay` · Sổ tay** · **LÀM LẠI:** trang sổ không trống.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: open old notebook bound with string, empty pages. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_tam_dung` · Nền menu tạm dừng** · **LÀM LẠI:** có người giữa khung.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: dimmed paper panel with ink border. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_icon_tay_cam` · Biểu tượng nút tay cầm** · **LÀM LẠI:** vẽ võ sĩ thay vì nút bấm.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: simple round button icons in carved wood style, no letters. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[↻] `ui_thuoc_slot` · Ô thuốc** · **LÀM LẠI:** có người trên khung.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: two small square slots with clay bottle silhouettes. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 5. Tranh kể, bước 1: ẢNH (Khung B · 16:9)

Lấy nội dung từ `Design_v2/COT_TRUYEN_MO_DAU.md`. **Không đưa chữ vào hình.** Ảnh xong và được duyệt thì làm bước 2 (video) trong `PROMPT_VIDEO.md` nhóm L, cùng số thứ tự.

Lưu: `Design_v2/art_ref/ke_chuyen/<id>.png`

**[↻] 240 · Mở đầu tờ 3** (`ke_mo_dau_to3`) · *(prompt khắc gỗ của Gemini)* · **LÀM LẠI:** đô vật trông giống võ sĩ sumo (thân to, mặt tròn cười): tạo lại thân vừa, mặt nghiêm.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 energetic folk festival scene. Scene: sturdy bare-chested young village wrestler in traditional wrestling loincloth with vermilion red waist belt and black head cloth standing proudly at the center of an open earthen wrestling ring, encircled by cheering village men in simple brown clothes and fluttering festival banners. Lean muscular farmer build, not fat, serious calm face, short hair under a black head cloth, NOT a sumo wrestler, no topknot, no smile. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes, modern items; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 253 · Hồi tưởng kết tờ 1** (`ke_hoi_tuong_ket_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) taking wooden swords from (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) by a pond at dusk. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 254 · Hồi tưởng kết tờ 2** (`ke_hoi_tuong_ket_to2`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) hiding a handwritten page inside her shirt. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 255 · Sau màn 3 tờ 1** (`ke_sau_man3_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) sitting up on the salt warehouse floor, brushing dust off her back. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 256 · Sau màn 3 tờ 3** (`ke_sau_man3_to3`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) looking straight at (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair), close-up, determined. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 257 · Sau màn 3 tờ 4** (`ke_sau_man3_to4`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) walking away toward distant limestone mountains. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 258 · Sau màn 3 tờ 5** (`ke_sau_man3_to5`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) standing alone in the warehouse doorway, light behind him. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 6. Làm ngay (theo thứ tự)

Chỉ còn các mục `[↻]` và `[ ]` trong file này (19 ảnh). Lưu đúng tên, đúng thư mục ghi ở từng mục rồi báo Claude.

1. **Giao diện, 11 ảnh `[↻]`** (mục 4): prompt đã thêm *không người, bên trong để trống*. Chọn bản sạch, mảng to, đọc được khi thu nhỏ còn 16–24 px.
2. **Tranh kể, 7 ảnh** (mục 5): 240 tạo lại; 253–258 làm mới. Duyệt rồi mới làm video.
3. **R18 `do_sat`** (mục 1): để sau, khi làm màn 4.
4. **Không cần làm thêm cho map màn 1.** Ảnh đã được script `Tools/pixel/pixelize.py` chuyển thành pixel ở `art_ref/map/pixel/`. Màn khác: dùng mẫu ở mục 2.
