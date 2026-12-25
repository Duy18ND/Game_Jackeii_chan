# Hậu Duệ Hắc Hổ · Bộ prompt tiếng Anh cho asset còn thiếu (HD, 2D + 3D)

Chép nguyên khung code rồi dán vào công cụ. Ghi chú bằng tiếng Việt, prompt bằng tiếng Anh. Đường dẫn tính từ `Design_v2/art_ref/`.

**Dùng file này thay cho `PROMPT_ANH.md`** với các mục trùng nhau: file cũ còn câu "PIXEL-ART FRIENDLY" và "ONLY these 8 colors" từ trước khi đổi sang HD (D14). Video hoạt ảnh 2D vẫn ở `PROMPT_VIDEO.md`.

| Phần | Nội dung | Công cụ | Khổ |
| --- | --- | --- | --- |
| A | Nhân vật 3D để làm hoạt ảnh | Nano Banana (ảnh) rồi Meshy (3D) | 1:1 |
| B | Binh khí và đồ vật 3D | Meshy | |
| C | Map màn 2, hồi tưởng, màn 3 và bậc nhảy | Nano Banana | 16:9 |
| D | Tranh kể còn thiếu | Nano Banana | 16:9 |
| E | Giao diện | Nano Banana | theo mục |
| F | VFX | Nano Banana | theo mục |
| G | Nhạc và tiếng | công cụ tạo nhạc, tiếng | |

**Thứ tự nên làm:** A với riêng Trường (thử trọn quy trình trước khi làm 19 nhân vật còn lại) → C màn 2 → C hồi tưởng và màn 3 → D → A các nhân vật khác → E, F, G.

**Luật chung**
- Ảnh: 2K, tạo 4 bản, chọn 1. Có ghi "đính kèm" thì phải đính kèm, đúng thứ tự (ảnh 1, ảnh 2...).
- Bỏ ảnh có chữ, có người thừa, sai góc nhìn, giống người thật hay giống game có sẵn. Xóa dấu sao ở góc phải dưới của Flow là việc của Claude.
- Không sửa hay đè file cũ trong `art_ref/`. Lưu đúng tên rồi báo Claude cắt, nhập Unity.

## A. Nhân vật 3D

Vì sao cần bước A1: 33 ảnh chuẩn đang có đều vẽ **nhìn ngang, tay che thân, cầm sẵn đồ**. Đưa thẳng vào Meshy dễ dính tay vào người và khó gắn xương. A1 đổi thành ảnh đứng chữ A, tay không.

1. **A1:** đính kèm ảnh chuẩn, tạo ảnh mặt trước.
2. **A2:** đính kèm ảnh A1 vừa chọn, tạo thêm mặt bên và mặt lưng.
3. **A3:** Meshy → Image to 3D (Multi-image, 3 ảnh trên), bật texture, pose **A-pose**, dưới 300.000 mặt. Nếu màu sai, dùng prompt A3 ở phần Retexture.
4. **A4:** Meshy → Rig (cao khoảng 1,7 m) → chọn động tác. Đi và chạy có sẵn khi rig xong.
5. Gửi file `.glb` cho Claude. Bước render nhìn ngang thành sprite sẽ dựng sau khi mẫu thử Trường đạt.

**Binh khí, đòn gánh, trống, gậy, cà kheo không được dính vào thân**: làm riêng ở phần B. Các động tác vật có hai người (nắm, quật, bị quật) thường không có sẵn trong thư viện, phải chỉnh tay hoặc làm từ video.

### A1. Ảnh mặt trước, đứng chữ A

**[ ] Trường** · lưu `anim/apose/truong_truoc.png` · đính kèm: `anim/chuan/truong_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: young village wrestler, sturdy athletic build, short black hair with a black head cloth, sleeveless earth-brown wrap shirt, mud-brown trousers rolled to the knee, vermilion cloth belt, barefoot, calm determined face, no facial hair. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Trường ở sới vật** · lưu `anim/apose/truong_vat_truoc.png` · đính kèm: `anim/chuan/truong_vat_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: the same young village wrestler, short black hair with a black head cloth, bare chest, dark blue and vermilion wrestling loincloth over fitted short trousers, vermilion belt, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lam** · lưu `anim/apose/lam_truoc.png` · đính kèm: `anim/chuan/lam_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: young adult woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo wrap jacket, wide black ankle-length trousers, vermilion ribbon on the right wrist, barefoot, sharp stubborn eyes. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lam hồi nhỏ** · lưu `anim/apose/lam_nho_truoc.png` · đính kèm: `anim/chuan/lam_nho_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: village girl a few years younger than in the main story, hair in a bun with a vermilion ribbon, loose indigo shirt fully covering the torso, long wide black trousers, vermilion ribbon on the wrist, barefoot, serious face. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall for adults, natural youth proportions for this younger character, not chibi. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lính Bóng tay không** · lưu `anim/apose/linh_bong_tay_khong_truoc.png` · đính kèm: `anim/chuan/linh_bong_tay_khong_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: masked fighter of a fictional martial sect, indigo head cloth and indigo mask over nose and mouth, indigo wrap jacket with thin vermilion trim, black trousers tied at the calf, black belt, barefoot, medium build. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lính Bóng Dao** · lưu `anim/apose/linh_bong_dao_truoc.png` · đính kèm: `anim/chuan/linh_bong_dao_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: lean masked fighter of a fictional martial sect, indigo head cloth and mask, plain indigo jacket, black belt with an empty sheath, black trousers, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lính Bóng Gậy** · lưu `anim/apose/linh_bong_gay_truoc.png` · đính kèm: `anim/chuan/linh_bong_gay_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: tall masked fighter of a fictional martial sect, indigo head cloth and mask, loose indigo jacket, black belt, black trousers tied at the calf, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lính Bóng Ném Bùn** · lưu `anim/apose/linh_bong_nem_bun_truoc.png` · đính kèm: `anim/chuan/linh_bong_nem_bun_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: short agile masked fighter, indigo head cloth and mask, indigo jacket with vermilion collar, cloth strap across the chest and a small woven basket fixed tight on the hip, black trousers, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lính Bóng Vật** · lưu `anim/apose/linh_bong_vat_truoc.png` · đính kèm: `anim/chuan/linh_bong_vat_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: broad heavy masked wrestler, indigo head cloth and mask, sleeveless open indigo vest, strong bare arms, black belt, black trousers, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Đội trưởng Bóng Gậy** · lưu `anim/apose/doi_truong_bong_gay_truoc.png` · đính kèm: `anim/chuan/doi_truong_bong_gay_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: large masked squad captain, vermilion head cloth and vermilion scarf mask, wide indigo jacket, vermilion belt with ochre knot, black trousers, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Bóng Dao Đôi** · lưu `anim/apose/bong_dao_doi_truoc.png` · đính kèm: `anim/chuan/bong_dao_doi_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: lean masked elite fighter, ochre yellow head cloth and ochre scarf mask, indigo jacket, vermilion belt with two empty sheaths, black trousers, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Bóng Vật Lực Sĩ** · lưu `anim/apose/bong_vat_luc_si_truoc.png` · đính kèm: `anim/chuan/bong_vat_luc_si_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: very muscular masked wrestler, vermilion head cloth and mask, bare chest, indigo belt, black trousers, barefoot, NOT a sumo wrestler, no topknot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Gã Đầu Lĩnh** · lưu `anim/apose/ga_dau_linh_truoc.png` · đính kèm: `anim/chuan/ga_dau_linh_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: burly gang leader, vermilion head cloth, short black moustache and goatee, indigo wrap coat with vermilion edges, ochre sash, brown trousers with cloth leg wraps, straw sandals, arrogant face. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Thủy Xà** · lưu `anim/apose/thuy_xa_truoc.png` · đính kèm: `anim/chuan/thuy_xa_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: wiry river fighter, wide conical palm-leaf hat, thin beard, open indigo short-sleeved shirt, vermilion belt, brown knee-length trousers, barefoot, cold narrow eyes. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Lão Cà Kheo** · lưu `anim/apose/lao_ca_kheo_truoc.png` · đính kèm: `anim/chuan/lao_ca_kheo_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: thin tough old man, white head cloth, long white beard, straw rain cape on the shoulders, vermilion shirt, indigo knee-length trousers, barefoot, standing directly on the floor WITHOUT stilts. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Ông Hắc Hổ** · lưu `anim/apose/ong_hac_ho_truoc.png` · đính kèm: `anim/chuan/ong_hac_ho_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: old village wrestling master, broad shoulders, long white beard, black turban, faded brown wrap shirt, vermilion belt, indigo trousers, barefoot, stern but kind eyes. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Chú Kép Trống** · lưu `anim/apose/chu_kep_trong_truoc.png` · đính kèm: `anim/chuan/chu_kep_trong_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: cheerful village drummer, vermilion head cloth, green shirt, ochre belt, off-white trousers rolled at the calf, barefoot, WITHOUT the drum. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Bà Lang** · lưu `anim/apose/ba_lang_truoc.png` · đính kèm: `anim/chuan/ba_lang_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: middle-aged herbalist woman, wide flat round palm hat, long brown four-panel gown over a white inner top, vermilion sash, indigo ankle-length skirt, barefoot, gentle face, WITHOUT carrying pole and baskets. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Đô vật già** · lưu `anim/apose/do_vat_gia_truoc.png` · đính kèm: `anim/chuan/do_vat_gia_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: dignified old village wrestler, white hair tied back, white beard, lean muscular body, bare chest, vermilion wrestling loincloth over fitted short trousers, white belt, barefoot. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

**[ ] Trai làng** · lưu `anim/apose/trai_lang_truoc.png` · đính kèm: `anim/chuan/trai_lang_chuan.png`

```text
Redraw the exact character from the attached reference image as a clean 3D-modeling reference. Keep the same face, hair, costume and colors. Character: strong young villager wrestler, black hair tied back, bare chest, vermilion wrestling loincloth over fitted short trousers, indigo wrist cloths, barefoot, friendly confident face. View: straight FRONT view, full body, symmetrical A-pose: standing upright, legs slightly apart, both arms straight and held 45 degrees away from the body, open empty hands with five separate visible fingers. Nothing held in the hands, no weapon, no prop. Clothing stays close to the body so the arms, legs and torso are clearly separated. Even flat lighting, no cast shadow, no ground line. Bold clean outlines, flat hand-painted colors in Vietnamese Dong Ho folk style. Exactly one character, centered, whole body visible with a small margin, square 1:1 image, plain light gray background. Realistic heroic proportions, about 6.5 to 7 heads tall. Avoid: karate gi, kung fu uniform, ninja or samurai look, cropped feet, crossed arms, extra fingers, text, watermark, likeness of any real person or existing game character.
```

### A2. Mặt bên và mặt lưng (dùng chung mọi nhân vật)

Đính kèm ảnh A1 đã chọn. Lưu `anim/apose/<id>_ben.png` và `anim/apose/<id>_lung.png`.

```text
Show the exact same character from the attached image in a LEFT SIDE profile view, turned exactly 90 degrees. Same A-pose, same height and scale, same costume, same colors, same flat even lighting; the near arm held slightly away so the torso stays readable. Empty hands, nothing added, nothing removed. One character only, whole body visible, centered, square 1:1 image, plain light gray background, no cast shadow, no text.
```

```text
Show the exact same character from the attached image in a BACK view, turned exactly 180 degrees. Same A-pose, same height and scale, same costume, same colors, same flat even lighting; show the back of the hair, the knot of the head cloth and belt, and the back of the costume. Empty hands, nothing added, nothing removed. One character only, whole body visible, centered, square 1:1 image, plain light gray background, no cast shadow, no text.
```

### A3. Prompt màu trong Meshy (Retexture, mỗi prompt dưới 600 ký tự)

**Trường** (`truong`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Young village wrestler, sturdy athletic build, short black hair with a black head cloth, sleeveless earth-brown wrap shirt, mud-brown trousers rolled to the knee, vermilion cloth belt, barefoot, calm determined face, no facial hair. Natural linen and cotton cloth, no logos, no text.
```

**Trường ở sới vật** (`truong_vat`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. The same young village wrestler, short black hair with a black head cloth, bare chest, dark blue and vermilion wrestling loincloth over fitted short trousers, vermilion belt, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Lam** (`lam`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Young adult woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo wrap jacket, wide black ankle-length trousers, vermilion ribbon on the right wrist, barefoot, sharp stubborn eyes. Natural linen and cotton cloth, no logos, no text.
```

**Lam hồi nhỏ** (`lam_nho`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Village girl a few years younger than in the main story, hair in a bun with a vermilion ribbon, loose indigo shirt fully covering the torso, long wide black trousers, vermilion ribbon on the wrist, barefoot, serious face. Natural linen and cotton cloth, no logos, no text.
```

**Lính Bóng tay không** (`linh_bong_tay_khong`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Masked fighter of a fictional martial sect, indigo head cloth and indigo mask over nose and mouth, indigo wrap jacket with thin vermilion trim, black trousers tied at the calf, black belt, barefoot, medium build. Natural linen and cotton cloth, no logos, no text.
```

**Lính Bóng Dao** (`linh_bong_dao`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Lean masked fighter of a fictional martial sect, indigo head cloth and mask, plain indigo jacket, black belt with an empty sheath, black trousers, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Lính Bóng Gậy** (`linh_bong_gay`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Tall masked fighter of a fictional martial sect, indigo head cloth and mask, loose indigo jacket, black belt, black trousers tied at the calf, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Lính Bóng Ném Bùn** (`linh_bong_nem_bun`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Short agile masked fighter, indigo head cloth and mask, indigo jacket with vermilion collar, cloth strap across the chest and a small woven basket fixed tight on the hip, black trousers, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Lính Bóng Vật** (`linh_bong_vat`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Broad heavy masked wrestler, indigo head cloth and mask, sleeveless open indigo vest, strong bare arms, black belt, black trousers, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Đội trưởng Bóng Gậy** (`doi_truong_bong_gay`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Large masked squad captain, vermilion head cloth and vermilion scarf mask, wide indigo jacket, vermilion belt with ochre knot, black trousers, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Bóng Dao Đôi** (`bong_dao_doi`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Lean masked elite fighter, ochre yellow head cloth and ochre scarf mask, indigo jacket, vermilion belt with two empty sheaths, black trousers, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Bóng Vật Lực Sĩ** (`bong_vat_luc_si`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Very muscular masked wrestler, vermilion head cloth and mask, bare chest, indigo belt, black trousers, barefoot, NOT a sumo wrestler, no topknot. Natural linen and cotton cloth, no logos, no text.
```

**Gã Đầu Lĩnh** (`ga_dau_linh`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Burly gang leader, vermilion head cloth, short black moustache and goatee, indigo wrap coat with vermilion edges, ochre sash, brown trousers with cloth leg wraps, straw sandals, arrogant face. Natural linen and cotton cloth, no logos, no text.
```

**Thủy Xà** (`thuy_xa`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Wiry river fighter, wide conical palm-leaf hat, thin beard, open indigo short-sleeved shirt, vermilion belt, brown knee-length trousers, barefoot, cold narrow eyes. Natural linen and cotton cloth, no logos, no text.
```

**Lão Cà Kheo** (`lao_ca_kheo`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Thin tough old man, white head cloth, long white beard, straw rain cape on the shoulders, vermilion shirt, indigo knee-length trousers, barefoot, standing directly on the floor WITHOUT stilts. Natural linen and cotton cloth, no logos, no text.
```

**Ông Hắc Hổ** (`ong_hac_ho`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Old village wrestling master, broad shoulders, long white beard, black turban, faded brown wrap shirt, vermilion belt, indigo trousers, barefoot, stern but kind eyes. Natural linen and cotton cloth, no logos, no text.
```

**Chú Kép Trống** (`chu_kep_trong`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Cheerful village drummer, vermilion head cloth, green shirt, ochre belt, off-white trousers rolled at the calf, barefoot, WITHOUT the drum. Natural linen and cotton cloth, no logos, no text.
```

**Bà Lang** (`ba_lang`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Middle-aged herbalist woman, wide flat round palm hat, long brown four-panel gown over a white inner top, vermilion sash, indigo ankle-length skirt, barefoot, gentle face, WITHOUT carrying pole and baskets. Natural linen and cotton cloth, no logos, no text.
```

**Đô vật già** (`do_vat_gia`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Dignified old village wrestler, white hair tied back, white beard, lean muscular body, bare chest, vermilion wrestling loincloth over fitted short trousers, white belt, barefoot. Natural linen and cotton cloth, no logos, no text.
```

**Trai làng** (`trai_lang`)

```text
Hand-painted game character texture, Vietnamese Dong Ho folk print style, flat matte colors, dark ink lines in the folds, no baked lighting, no metal shine. Strong young villager wrestler, black hair tied back, bare chest, vermilion wrestling loincloth over fitted short trousers, indigo wrist cloths, barefoot, friendly confident face. Natural linen and cotton cloth, no logos, no text.
```

### A4. Động tác cần có

Từ khóa để tìm trong thư viện động tác của Meshy. Thư viện là động tác chung nên phải xem thử; thiếu động tác nào thì ghi lại, đừng lấy tạm động tác sai độ cao đòn.

| Nhóm | Từ khóa tìm (tiếng Anh) | Dùng cho |
| --- | --- | --- |
| Di chuyển | `combat idle`, `walk`, `run`, `jump`, `fall`, `land`, `crouch idle` | mọi nhân vật đánh |
| Đánh tay không | `jab`, `cross punch`, `hook`, `heavy punch`, `charged punch`, `low sweep kick`, `flying kick` | Trường, Lính Bóng tay không |
| Thủ | `block`, `parry`, `guard break`, `stagger` | Trường, trùm |
| Bị đòn | `hit reaction`, `knockdown`, `fall on back`, `get up` | mọi nhân vật đánh |
| Gậy, côn | `staff swing`, `staff overhead`, `staff thrust` | Bóng Gậy, Gã Đầu Lĩnh, Lão Cà Kheo |
| Dao, song kiếm | `stab`, `slash`, `dual sword combo` | Bóng Dao, Lam |
| Ném | `throw`, `overhand throw` | Ném Bùn |
| Vật | `grapple`, `wrestling`, `throw opponent`, `thrown` | Trường, Bóng Vật, Lam |
| Dân làng | `idle`, `talking`, `wave`, `clapping`, `cheer` | NPC |

**Lão Cà Kheo:** rig bản đứng dưới đất, gắn hai cây cà kheo (phần B) vào bàn chân khi render. Đừng đưa cả cà kheo vào Meshy để rig.

## B. Binh khí và đồ vật 3D

Binh khí: đã có ảnh trong `binh_khi/`, dùng **Image to 3D** với ảnh đó, prompt dưới đây dán vào phần texture. Đồ vật còn lại dùng **Text to 3D**. Các vật này không cần rig. Mỗi prompt dưới 600 ký tự.

**[ ] Gậy tre** · lưu `3d/gay_tre.glb` · ảnh `binh_khi/gay_tre_01.png`

```text
A straight bamboo fighting staff, about 1.6 m long, aged yellow bamboo with clear joints, a few dark rope bindings. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Côn** · lưu `3d/con.glb` · ảnh `binh_khi/con_01.png`

```text
A straight hardwood fighting staff, about 1.8 m long, dark reddish-brown wood with simple carved bands, blue-gray iron caps at both ends. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Xích** · lưu `3d/xich.glb` · ảnh `binh_khi/xich_01.png`

```text
An iron fighting chain laid out straight, thick separate oval links, dull rust-brown iron, one curved hook at the end. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Đao** · lưu `3d/dao.glb` · ảnh `binh_khi/dao_01.png`

```text
A single-edged broad curved saber, matte pale steel blade, small square guard, grip wrapped in brown cord, short vermilion cloth tail. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Song kiếm** · lưu `3d/song_kiem.glb` · ảnh `binh_khi/song_kiem_01.png`, cắt lấy 1 thanh

```text
One short straight double-edged sword, matte pale steel, plain dark iron guard, brown cord grip, short vermilion tassel. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Kiếm gỗ của Lam** · lưu `3d/kiem_go.glb` · Text to 3D

```text
One simple wooden practice sword, about 60 cm long, hand-carved from a single piece of pale brown wood, rounded blunt edges, cord-wrapped grip, small knife marks. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Cà kheo** · lưu `3d/ca_kheo.glb` · Text to 3D

```text
One tall wooden stilt, about 1.6 m long, a straight thick bamboo pole with a small sturdy wooden foot rest lashed on with rope, worn muddy lower tip. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Trống chèo nhỏ** · lưu `3d/trong_nho.glb` · Text to 3D

```text
A small two-headed Vietnamese village drum, barrel-shaped red-brown wooden body, pale stretched hide on both ends, wooden pegs, simple cloth shoulder strap. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Đòn gánh và hai thúng** · lưu `3d/don_ganh.glb` · Text to 3D

```text
A curved bamboo carrying pole with two round woven bamboo baskets hanging on ropes, one at each end, baskets filled with bundled green herbs. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Thuyền nan** · lưu `3d/thuyen_nan.glb` · Text to 3D

```text
A long narrow woven bamboo sampan, shallow hull sealed with dark resin, raised pointed ends, flat plank floor, two simple cross seats, empty. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

**[ ] Hình nộm rơm** · lưu `3d/hinh_nom_rom.glb` · Text to 3D

```text
A straw training dummy, golden rice straw bundled on a thick wooden post, short horizontal wooden arms, dark rope bindings around chest and waist, no face. Single game-ready prop, clean simple silhouette, hand-painted matte texture in Vietnamese Dong Ho folk print style, bold dark ink lines, flat earthy colors, no baked lighting, no text, no ornament of any real sect or brand.
```

## C. Map

Mỗi khu làm theo thứ tự **toàn cảnh → phông xa → mặt đất → đồ vật**. Toàn cảnh chỉ để chốt bố cục; ba loại sau mới được cắt vào game. Khi toàn cảnh đã duyệt, dùng nó làm ảnh mẫu phong cách (ảnh 2) cho ba loại sau của cùng khu.

Khung bố cục (ảnh 1) nằm ở `map/_khung/`. Ảnh mẫu phong cách (ảnh 2) là `map/man1_duong_lang_toan_canh.png`. Ảnh `man1_soi_vat_mau.png` mà `PROMPT_ANH.md` nhắc tới không có trong repo.

Toàn cảnh đất ở 78% chiều cao, chân trời 55%. Hai khu nằm cạnh nhau sẽ chuyển mờ bằng `AreaCrossfade`, không cần vẽ đoạn nối ngay.

### C0. Bậc nhảy màn 1

**[ ] Bậc nhảy màn 1 · đồ vật** · lưu `map/man1_bac_nhay.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a low bamboo plank bench with a flat top, five times wider than tall; (2) a wooden board lying flat across two short wooden posts; (3) a wide stack of rice-straw bales with a flat level top; (4) a low earthen ledge with a flat top and short grass tufts on its sides. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

### C1. Màn 2 · Bến Vạn và chợ phiên

**[ ] Chợ phiên · toàn cảnh** · lưu `map/man2_cho_phien_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: packed brown market earth with scattered straw and a few flat stones, filling the band from edge to edge. Scene: a rural market day, rows of thatched bamboo stalls with woven baskets, clay jars, bundles of vegetables, hanging conical hats and carrying poles, areca palms behind. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Chợ phiên · phông xa** · lưu `map/man2_cho_phien_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man2_cho_phien_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: distant thatched market roofs, bamboo clumps and areca palms. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Chợ phiên · mặt đất** · lưu `map/man2_cho_phien_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man2_cho_phien_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with packed brown market earth with scattered straw and a few flat stones, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Sạp thuốc · toàn cảnh** · lưu `map/man2_sap_thuoc_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: packed brown earth with dry leaves, filling the band from edge to edge. Scene: a calm corner of the market with one herbal medicine stall, dried herbs hanging from the bamboo roof, clay medicine pots, wooden drawers, a stone mortar and pestle, a shady banyan tree beside it. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Sạp thuốc · phông xa** · lưu `map/man2_sap_thuoc_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man2_sap_thuoc_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: village houses with brown tile roofs behind low bamboo fences, banana trees. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Sạp thuốc · mặt đất** · lưu `map/man2_sap_thuoc_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man2_sap_thuoc_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with packed brown earth with dry leaves, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Cầu tre ra bến · toàn cảnh** · lưu `map/man2_cau_tre_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: a level bamboo walkway deck on top, bamboo support posts and calm indigo shallow water below, filling the band from edge to edge. Scene: a long level bamboo walkway on sturdy posts over shallow water leading to a river landing, reeds, mooring posts, folded fishing nets; the walkway deck is the walkable ground. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Cầu tre ra bến · phông xa** · lưu `map/man2_cau_tre_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man2_cau_tre_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: the far river bank with low reeds, small thatched huts and bamboo clumps. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Cầu tre ra bến · mặt đất** · lưu `map/man2_cau_tre_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man2_cau_tre_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with a level bamboo walkway deck on top, bamboo support posts and calm indigo shallow water below, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Dãy thuyền nan · toàn cảnh** · lưu `map/man2_thuyen_nan_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: deep indigo river water with bold curling Dong Ho style wave lines, filling the band from edge to edge. Scene: a wide river with several narrow woven bamboo sampans moored in a row, tied together with ropes, gentle stylized waves, mooring poles; leave the boats low so a character could stand on them. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Dãy thuyền nan · phông xa** · lưu `map/man2_thuyen_nan_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man2_thuyen_nan_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: distant sampans with folded brown sails, the far river bank and low trees. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Dãy thuyền nan · mặt đất** · lưu `map/man2_thuyen_nan_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man2_thuyen_nan_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with deep indigo river water with bold curling Dong Ho style wave lines, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Giữa sông · toàn cảnh** · lưu `map/man2_giua_song_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: dark indigo and mud-brown river water with strong curling Dong Ho style waves, filling the band from edge to edge. Scene: the middle of a very wide brown and indigo river under an overcast paper-colored sky, two empty sampans side by side, strong curling waves, both banks very far away. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Giữa sông · phông xa** · lưu `map/man2_giua_song_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man2_giua_song_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: a very low distant river bank with tiny trees and a few reed beds. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Giữa sông · mặt đất** · lưu `map/man2_giua_song_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man2_giua_song_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with dark indigo and mud-brown river water with strong curling Dong Ho style waves, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 2, sạp và hàng chợ · đồ vật** · lưu `map/man2_do_vat_cho.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a thatched bamboo market stall with an empty wooden counter; (2) the same stall collapsed and broken; (3) a stack of round woven baskets with vegetables; (4) a bamboo rack with hanging conical hats. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 2, sạp thuốc và bến · đồ vật** · lưu `map/man2_do_vat_thuoc_ben.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) an herbal medicine stall with hanging dried herbs and small clay pots; (2) a stone mortar with a pestle; (3) a wooden mooring post wrapped with thick rope; (4) a bamboo rack with a drying fishing net. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 2, thuyền · đồ vật** · lưu `map/man2_do_vat_thuyen.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 3 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a long narrow woven bamboo sampan, empty, with a flat level deck, six times wider than tall; (2) a second sampan with a small arched woven roof in the middle; (3) a fallen tree branch floating on water as an obstacle. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

### C2. Hồi tưởng của Lam

**[ ] Sân nhà lúc chạng vạng · toàn cảnh** · lưu `map/ht_san_nha_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: worn terracotta courtyard bricks with brown earth below, filling the band from edge to edge. Scene: the courtyard of a rural family house at dusk, a wide low house with cream walls and a brown tile roof, a haystack, a large clay water jar, an areca palm, muted warm brown and indigo evening tones, a quiet nostalgic mood. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Sân nhà lúc chạng vạng · phông xa** · lưu `map/ht_san_nha_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/ht_san_nha_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: garden trees, a bamboo hedge and the roof of a neighboring house in dusk tones. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Sân nhà lúc chạng vạng · mặt đất** · lưu `map/ht_san_nha_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/ht_san_nha_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with worn terracotta courtyard bricks with brown earth below, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Bờ ao · toàn cảnh** · lưu `map/ht_bo_ao_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: soft brown pond-bank earth with grass roots and small stones, filling the band from edge to edge. Scene: a fish pond behind the house at twilight, dense bamboo grove, lotus leaves, wooden stakes in the water, a small washing platform, dark indigo water with pale reflections, a quiet lonely mood; the near bank is the walkable ground. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Bờ ao · phông xa** · lưu `map/ht_bo_ao_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/ht_bo_ao_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: a dense bamboo grove and banana trees in dark indigo and green dusk tones. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Bờ ao · mặt đất** · lưu `map/ht_bo_ao_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/ht_bo_ao_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with soft brown pond-bank earth with grass roots and small stones, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Hồi tưởng, đồ vật · đồ vật** · lưu `map/ht_do_vat.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a straw training dummy on a thick post with short wooden arms and no face; (2) a round rice haystack around a central pole; (3) a large clay water jar with a coconut-shell ladle; (4) an old wooden chest with a slightly open lid, one blank sheet of paper sticking out. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

### C3. Màn 3 · Cồn Muối

**[ ] Ruộng muối · toàn cảnh** · lưu `map/man3_ruong_muoi_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: a gray-brown raised salt-field bank with white salt crust, filling the band from edge to edge. Scene: bright coastal salt fields shown as low flat bands, white cone-shaped salt piles, wooden salt rakes, narrow raised earth banks, bamboo water-scoop frames, open pale sky. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Ruộng muối · phông xa** · lưu `map/man3_ruong_muoi_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man3_ruong_muoi_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: low white salt piles, small thatched sheds and a thin line of mangroves. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Ruộng muối · mặt đất** · lưu `map/man3_ruong_muoi_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man3_ruong_muoi_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with a gray-brown raised salt-field bank with white salt crust, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Rừng sú vẹt, triều xuống · toàn cảnh** · lưu `map/man3_rung_su_vet_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: dark wet mud with roots, small shells and shallow puddles, filling the band from edge to edge. Scene: a coastal mangrove forest at LOW tide, thick tangled arched roots above exposed wet mud flats, narrow wooden plank walkways, small shallow puddles. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Rừng sú vẹt, triều lên · toàn cảnh** · lưu `map/man3_rung_su_vet_trieu_len_toan_canh.png` · đính kèm: ảnh triều xuống đã chọn

```text
Repaint the attached mangrove scene at HIGH tide. Keep exactly the same composition, trees, roots, plank walkways, line style and colors. Only change the water: indigo sea water now covers all the mud and reaches the middle of the roots, with a few bold curling Dong Ho style wave lines. The wooden walkways stay dry just above the water. Same 16:9 framing, no people, no animals, no text, nothing else added or moved.
```

**[ ] Rừng sú vẹt, triều xuống · phông xa** · lưu `map/man3_rung_su_vet_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man3_rung_su_vet_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: a dense row of mangrove trees with arched roots, soft green and indigo. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Rừng sú vẹt, triều xuống · mặt đất** · lưu `map/man3_rung_su_vet_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man3_rung_su_vet_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with dark wet mud with roots, small shells and shallow puddles, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Lều chài · toàn cảnh** · lưu `map/man3_leu_chai_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: pale brown beach sand with shells and dry seaweed, filling the band from edge to edge. Scene: fishermen's thatched huts on the shore, drying nets on poles, tall wooden stilts leaning against a wall, overturned basket boats, clay jars. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Lều chài · phông xa** · lưu `map/man3_leu_chai_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man3_leu_chai_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: a calm low sea line with a few small fishing boats and reed huts. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Lều chài · mặt đất** · lưu `map/man3_leu_chai_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man3_leu_chai_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with pale brown beach sand with shells and dry seaweed, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Bãi trống · toàn cảnh** · lưu `map/man3_bai_trong_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: wet brown beach sand with thin puddles and wave marks, filling the band from edge to edge. Scene: a wide empty sandy flat by the sea with a rising tide, long shallow puddles, distant curling waves, a few broken bamboo stakes, a tense gray and indigo sky; a large open area for a boss fight. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Bãi trống · phông xa** · lưu `map/man3_bai_trong_xa.png` · đính kèm: `map/_khung/khung_phong_xa.png`, `map/man3_bai_trong_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: distant curling Dong Ho style sea waves and a thin line of mangroves. Everything stands on the dashed horizon line of image 1, small and simple with softer contrast than the foreground. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Everything behind, between and below these objects is plain flat paper white #EFE6D2, because sky, clouds and hills are separate layers. No ground band, no large foreground object. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No mountains, no clouds, no sun, no frame.
```

**[ ] Bãi trống · mặt đất** · lưu `map/man3_bai_trong_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man3_bai_trong_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with wet brown beach sand with thin puddles and wave marks, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Kho muối cũ · toàn cảnh** · lưu `map/man3_kho_muoi_toan_canh.png` · đính kèm: `map/_khung/khung_toan_canh.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint one wide 16:9 side-scrolling game background in exactly the style of image 2. Follow image 1: the dashed line is the horizon and the thick black line is the top of the walkable ground, both at exactly the same heights, perfectly level. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Below the thick line: an old packed-earth warehouse floor covered with white salt dust, filling the band from edge to edge. Scene: the inside of an old abandoned salt warehouse seen in cross-section, heavy dark wooden beams and posts, a thatched roof with gaps, pale light falling through, heaps of white salt, old baskets, a broken wooden door on the right; a wide empty floor in the middle. Keep the zone just above the ground open and low in contrast so fighting characters stay readable. The scene continues past both side edges. No people, no animals. Remove all guide lines. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame, no border, no vignette.
```

**[ ] Kho muối cũ · tường trong (phông xa)** · lưu `map/man3_kho_muoi_xa.png` · đính kèm: `map/man3_kho_muoi_toan_canh.png`

```text
Use the attached image as the style and place reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a far background layer for a side-scrolling game, 16:9: the inner back wall of the warehouse: dark wooden planks, posts and small bright gaps, filling the layer from edge to edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Darker and lower in contrast than the characters who will fight in front of it. Seamless horizontal tiling: the left edge continues exactly into the right edge. No people, no floor band, no objects in the foreground. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No frame.
```

**[ ] Kho muối cũ · mặt đất** · lưu `map/man3_kho_muoi_dat.png` · đính kèm: `map/_khung/khung_mat_dat.png`, `map/man3_kho_muoi_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a ground strip for a side-scrolling game, 16:9: fill only the area below the thick black line with an old packed-earth warehouse floor covered with white salt dust, seen as a cross-section exactly from the side. The top edge is a bold black outline, perfectly level across the whole width at the height shown in image 1. The upper half stays plain flat paper white #EFE6D2. Muted, low contrast, no bright patches. Seamless horizontal tiling: the left edge continues exactly into the right edge. No objects standing on top, no plants above the line, no people. Remove the guide line. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 3, ruộng muối · đồ vật** · lưu `map/man3_do_vat_muoi.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a large white cone-shaped pile of salt; (2) a wooden salt rake leaning on a post; (3) two woven baskets full of white salt with a carrying pole; (4) a small thatched salt shed on posts. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 3, rừng sú vẹt · đồ vật** · lưu `map/man3_do_vat_su_vet.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a wide mangrove root arch with a flat walkable top; (2) a level wooden plank walkway section on two posts, six times wider than tall; (3) a flat bamboo raft tied with rope, five times wider than tall; (4) a single mangrove tree with tall arched roots. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 3, lều chài và kho · đồ vật** · lưu `map/man3_do_vat_chai.png` · đính kèm: `map/_khung/khung_do_vat.png`, `map/man1_duong_lang_toan_canh.png`

```text
Image 1 is the layout guide, image 2 is the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint a prop sheet for a side-scrolling game, 16:9: exactly 4 separate objects in one row, all standing on the same black ground line, wide empty gaps between them, nothing overlapping or touching the image edge. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Clean closed black outlines so each object is easy to cut out. Objects from left to right: (1) a fisherman's thatched hut; (2) a pair of tall wooden stilts leaning on a short bamboo rack; (3) an overturned round woven basket boat; (4) a thick wooden warehouse beam on two posts, with a flat walkable top. Background: one solid flat chroma green #00FF00 with no texture, no scenery, no cast shadow; none of the objects uses that bright green. No people, no animals. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

### C4. Trời và núi dùng chung

**[ ] Màn 2, đồi xa** · lưu `map/man2_nui_chung.png` · đính kèm: `map/man1_duong_lang_toan_canh.png`

```text
Use the attached image as the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint only one element for a parallax game layer, 16:9: a long range of very low rounded river hills, pale indigo and pale green, sitting on one level line at 60 percent of the image height, pale and low in contrast. Everything above and below it is plain flat paper white #EFE6D2. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Seamless horizontal tiling: the left edge continues exactly into the right edge. No sun, no clouds, no buildings, no people, no boats. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

**[ ] Màn 3, chân trời biển** · lưu `map/man3_bien_chung.png` · đính kèm: `map/man1_duong_lang_toan_canh.png`

```text
Use the attached image as the style reference. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Paint only one element for a parallax game layer, 16:9: a calm distant sea horizon band with small stylized waves and a few far low islands, pale indigo, sitting on one level line at 60 percent of the image height, pale and low in contrast. Everything above and below it is plain flat paper white #EFE6D2. Strict flat side-on orthographic view like a theatre stage seen from the front: no top-down, no isometric, no three-quarter view, no vanishing point. Seamless horizontal tiling: the left edge continues exactly into the right edge. No sun, no clouds, no buildings, no people, no boats. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime.
```

## D. Tranh kể (13 tranh)

Khổ 16:9. Đính kèm **ảnh chuẩn của từng nhân vật có mặt** và một tranh kể đã duyệt (`ke_chuyen/ke_sau_man2_to2.png`) làm mẫu nét. Chừa phần dưới tranh cho phụ đề.

**[ ] Mở đầu tờ 3 (làm lại)** · lưu `ke_chuyen/ke_mo_dau_to3_v2.png` · đính kèm: `anim/chuan/truong_vat_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the young wrestler Truong, lean muscular farmer build, short hair under a black head cloth, wrestling loincloth over fitted short trousers with a vermilion belt, stands calm and serious in an open earthen wrestling ring while village men in simple brown clothes cheer around him under festival banners without writing; not a sumo wrestler, no topknot. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Mở đầu màn 2** · lưu `ke_chuyen/ke_man2_mo_dau_to1.png` · đính kèm: `anim/chuan/truong_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot), seen from behind, walks along a river dike toward a busy riverside market far below, sampans on the water, morning light. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 2 tờ 3** · lưu `ke_chuyen/ke_sau_man2_to3.png` · đính kèm: `anim/chuan/truong_chuan.png`, `anim/chuan/nguoi_lai_do_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the old ferryman (conical hat, thin gray beard, brown clothes, long bamboo pipe) sits in his moored boat and gently shakes his head, pointing with an open hand to the river; the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot) listens, surprised. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Trước hồi tưởng tờ 2** · lưu `ke_chuyen/ke_truoc_hoi_tuong_to2.png` · đính kèm: `anim/chuan/lam_nho_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: a dreamlike memory: a pond behind a village house many years ago at twilight, bamboo and lotus leaves, the small silhouette of the younger Lam (a village girl with a hair bun and vermilion ribbon, loose indigo shirt, long black trousers) standing alone at the water's edge, colors slightly faded toward the picture edges. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Hồi tưởng kết tờ 1** · lưu `ke_chuyen/ke_hoi_tuong_ket_to1.png` · đính kèm: `anim/chuan/lam_nho_chuan.png`, `anim/chuan/ong_hac_ho_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: by the pond at dusk the old grandfather (long white beard, black turban, faded brown wrap shirt, black bamboo walking stick) firmly takes two wooden practice swords away from the younger Lam (a village girl with a hair bun and vermilion ribbon, loose indigo shirt, long black trousers); both are still and sad, nobody is hurt, no threat. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Hồi tưởng kết tờ 2** · lưu `ke_chuyen/ke_hoi_tuong_ket_to2.png` · đính kèm: `anim/chuan/lam_nho_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: at night beside a small oil lamp and an old wooden chest, the younger Lam (a village girl with a hair bun and vermilion ribbon, loose indigo shirt, long black trousers) kneels at a low table copying one page with a brush, dry-eyed and determined; the paper shows only simple figure poses, no writing. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Hồi tưởng kết tờ 3** · lưu `ke_chuyen/ke_hoi_tuong_ket_to3.png` · đính kèm: `anim/chuan/truong_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: back in the present at the river landing, the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot) holds one old folded page in both hands and looks at it silently; the page shows only a simple tiger-claw hand sketch, no writing. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Mở đầu màn 3** · lưu `ke_chuyen/ke_man3_mo_dau_to1.png` · đính kèm: `anim/chuan/truong_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot), seen from behind, reaches the coast: white salt fields with cone-shaped salt piles, a mangrove forest and the sea beyond, wide bright sky. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 3 tờ 1** · lưu `ke_chuyen/ke_sau_man3_to1.png` · đính kèm: `anim/chuan/lam_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: inside an old salt warehouse, the young adult woman Lam (black hair in a high bun wrapped with indigo cloth, indigo jacket, wide black trousers, vermilion ribbon on the right wrist) sits up on the salt-dusted floor and brushes white dust off her shoulder, tired but proud, unhurt, two short swords lying on the floor beside her. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 3 tờ 2** · lưu `ke_chuyen/ke_sau_man3_to2.png` · đính kèm: `anim/chuan/truong_chuan.png`, `anim/chuan/lam_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: inside the old salt warehouse, the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot) reaches out an open hand to help; the young adult woman Lam (black hair in a high bun wrapped with indigo cloth, indigo jacket, wide black trousers, vermilion ribbon on the right wrist) sits on the floor and looks at the hand without taking it; an empty space between them. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 3 tờ 3** · lưu `ke_chuyen/ke_sau_man3_to3.png` · đính kèm: `anim/chuan/truong_chuan.png`, `anim/chuan/lam_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: half-body view, the young adult woman Lam (black hair in a high bun wrapped with indigo cloth, indigo jacket, wide black trousers, vermilion ribbon on the right wrist) now stands and looks straight at the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot), two siblings face to face, sad and firm, pale light from the broken warehouse roof between them. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 3 tờ 4** · lưu `ke_chuyen/ke_sau_man3_to4.png` · đính kèm: `anim/chuan/lam_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the young adult woman Lam (black hair in a high bun wrapped with indigo cloth, indigo jacket, wide black trousers, vermilion ribbon on the right wrist), seen from behind with two sheathed short swords on her back, walks away along a narrow salt-field bank toward distant limestone mountains. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

**[ ] Sau màn 3 tờ 5** · lưu `ke_chuyen/ke_sau_man3_to5.png` · đính kèm: `anim/chuan/truong_chuan.png`, `ke_chuyen/ke_sau_man2_to2.png`

```text
Use the attached character images for exact faces and costumes, and the last attached image for the line and color style. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. One wide 16:9 story illustration, calm cinematic composition, natural adult proportions unless a younger character is described. Scene: the young village wrestler Truong (short black hair with black head cloth, sleeveless earth-brown shirt, rolled mud-brown trousers, vermilion belt, barefoot) stands alone in the dark doorway of the salt warehouse, bright pale light outside, a long quiet empty space on the right side of the picture. Keep the lower fifth of the picture simple and quiet so a subtitle can be placed there. Ragged hand-printed paper edges. No blood, no wounds, no temple, pagoda, church or communal house. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No karate gi, kung fu uniform, ninja or samurai look.
```

## E. Giao diện

Bản cũ hay bị vẽ thêm người vào khung. Prompt dưới không nhắc tới võ sĩ hay nhân vật để tránh lỗi đó. Nền xanh để cắt; bên trong khung để trống.

**[ ] Khung thanh máu Trường (bản không có mặt người) · 16:9** · lưu `ui/ui_thanh_mau_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: a long empty horizontal bar frame made of two carved brown wooden rails tied with rope, plain brown cloth inside, a plain empty round wooden ring at the left end. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Thanh Sức đỡ · 16:9** · lưu `ui/ui_suc_do_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: a thin long empty horizontal bar frame of carved dark wood, plain ochre cloth inside. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Thanh máu trùm · 16:9** · lưu `ui/ui_mau_trum_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: a very long empty horizontal bar frame of dark wood with iron corners, plain vermilion cloth inside, divided into two equal halves by one small wooden pin. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Ô binh khí · 1:1** · lưu `ui/ui_o_binh_khi_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 1:1 image, straight front view, centered: one empty square slot with a thick carved wooden frame and a plain paper-white inside. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Ô thuốc · 16:9** · lưu `ui/ui_thuoc_slot_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: two identical empty square slots side by side, thin wooden frames, plain paper-white inside. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Khung giấy điệp · 16:9** · lưu `ui/ui_khung_giay_diep_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: one large empty rectangular panel of paper-white giay diep paper with fine pale shell flecks and a thin carved black woodblock border, corners simple and equal so the frame can be stretched. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Khung menu tạm dừng · 16:9** · lưu `ui/ui_tam_dung_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: one tall empty vertical paper panel hanging from a wooden rod with two vermilion cords, plain inside. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Sổ tay · 16:9** · lưu `ui/ui_so_tay_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: one open old handmade notebook seen from directly above, bound with brown string, two completely blank paper pages. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Mũi tên khi vật · 1:1** · lưu `ui/ui_mui_ten_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 1:1 image, straight front view, centered: one single bold solid arrow pointing RIGHT, vermilion with a thick black ink outline, very simple silhouette readable at 24 pixels. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Bốn biểu tượng trống · 16:9** · lưu `ui/ui_trong_4_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: exactly four small icons in one row, all with the same simple front-view round village drum: (1) drum with two short diagonal ink strokes; (2) drum with one wavy ink line below it; (3) drum surrounded by many dense short ink strokes; (4) drum inside one single bold vermilion ring; very simple, readable at 24 pixels. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Mặt nút trống · 16:9** · lưu `ui/ui_nut_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: exactly six blank round buttons in one row, identical carved wooden discs with thick black outlines, plain centers colored ochre, vermilion, indigo, leaf green, brown and paper white. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

**[ ] Nội khí, đầy và cạn · 16:9** · lưu `ui/ui_noi_khi_02.png` · đính kèm: `map/man1_duong_lang_do_vat.png` (mẫu nét)

```text
Match the line and color style of the attached image, but draw none of its objects. High-resolution hand-painted 2D game art in the spirit of Vietnamese Dong Ho folk woodblock prints: bold carved black outlines with uneven thickness, mostly flat color fills, a little ink hatching, matte paper grain. Colors led by charcoal black #1E1B18, vermilion #B5452A, earth brown #A4553A, ochre yellow #D9A441, indigo #2F4A6B, leaf green #5E7A3A, mud brown #7A5236 and warm paper white #EFE6D2, with only small natural shades between them. Rural Red River Delta in an unspecified olden time, no modern objects. Game interface asset, 16:9 image, straight front view, centered: exactly two versions of one tiny village drum side by side: left version full and bright with a vermilion body, right version empty, gray-brown and faded, same size and shape. Clean closed outlines, no perspective. Background: one solid flat chroma green #00FF00, no texture, no shadow. The picture contains only the object described: interiors stay blank and plain. Avoid: text, letters, calligraphy, signature, logo, watermark, photorealism, 3D render look, smooth vector look, pixel art, neon, anime style, likeness of any real person, any character or design from an existing game, film or anime. No faces, no figures, no animals, no symbols, no extra decoration.
```

## F. VFX

Game đã có 12 dải hiệu ứng tạm chạy được, nên phần này làm sau cùng. AI hay chia khung lệch: đếm đủ số khung, khoảng cách đều rồi mới giữ. Claude sẽ cắt về đúng kích thước cũ và giữ tên file.

**[ ] Vệt đòn nhẹ · 4 khung · 16:9** · lưu `vfx/slash_light_4f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 4 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a thin quick crescent brush stroke opening to the right, pale paper white with black ink edge. Frame order from left to right: thin start, full arc, broken arc, last few ink flecks. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Vệt đòn nặng · 5 khung · 16:9** · lưu `vfx/slash_heavy_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a thick powerful crescent brush stroke opening to the right, vermilion core with rough black ink edge. Frame order from left to right: small start, thick arc, widest arc, torn arc, last ink splatter. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Mực cuộn khi tụ lực · 6 khung · 16:9** · lưu `vfx/charge_roll_6f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 6 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a ring of rolling black ink curls with small ochre sparks turning clockwise around an EMPTY center. Frame order from left to right: six equal steps of one continuous rotation, the last leads back to the first. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Dấu son hóa giải · 4 khung · 16:9** · lưu `vfx/seal_4f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 4 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a square vermilion ink stamp impression with only an abstract tiger-stripe pattern. Frame order from left to right: small light press, full solid stamp, stamp with ink spray, fading rough stamp. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Bùn bắn khi quật · 6 khung · 16:9** · lưu `vfx/mud_splash_6f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 6 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a wide splash of mud-brown mud rising from one flat ground line. Frame order from left to right: low burst, rising crown, highest wide splash, falling drops, low drops, last flat specks. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Bụi khi đáp đất · 5 khung · 16:9** · lưu `vfx/dust_land_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: two low puffs of pale brown dust spreading left and right from one center point on a flat ground line. Frame order from left to right: small puff, growing, widest, thinning, last wisps. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Bụi khi lướt · 4 khung · 16:9** · lưu `vfx/dust_dash_4f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 4 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: one low trail of pale brown dust blowing to the LEFT along a flat ground line. Frame order from left to right: dense puff, long trail, thin trail, last wisps. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Vỡ đỡ · 5 khung · 16:9** · lưu `vfx/guard_shards_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: ochre and paper-white woodblock shards bursting outward from one center. Frame order from left to right: cracked shape, first break, wide burst, scattered shards, last tiny shards. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Binh khí gãy · 5 khung · 16:9** · lưu `vfx/weapon_splinters_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: brown bamboo and wood splinters bursting outward from one center. Frame order from left to right: crack, first break, wide burst, falling splinters, last tiny splinters. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Vệt chiêu · 5 khung · 16:9** · lưu `vfx/special_trail_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a long horizontal rushing black ink brush trail moving to the RIGHT with tiger-stripe gaps and vermilion edges. Frame order from left to right: short start, long trail, thickest trail, torn trail, last streaks. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Sóng Hổ Khiếu · 5 khung · 16:9** · lưu `vfx/roar_wave_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: curved sound-wave arcs of black ink and ochre moving to the RIGHT, sharp like claw marks. Frame order from left to right: one small arc, two arcs, three wide arcs, broken arcs, last fragments. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] Vòng nhịp trống · 4 khung · 16:9** · lưu `vfx/drum_ring_4f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 4 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: one empty round ring drawn with a rough vermilion ink brush, always the same size and center. Frame order from left to right: four slightly different hand-drawn versions of the same ring. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] MỚI: nước bắn (màn 2, 3) · 6 khung · 16:9** · lưu `vfx/water_splash_6f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 6 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a splash of indigo water with paper-white Dong Ho style curls rising from one flat water line. Frame order from left to right: low burst, rising crown, highest splash, falling curls, small ripples, last flat ripple. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

**[ ] MỚI: bụi muối (trận với Lam) · 5 khung · 16:9** · lưu `vfx/salt_puff_5f.png`

```text
2D game visual effect sprite sheet, 16:9 image: exactly 5 animation frames in ONE single horizontal row, equal invisible cells, the effect centered on the same point in every cell, wide empty gaps, no frame touching another, no grid lines, no numbers. Effect: a low spreading burst of white salt dust with fine gray ink outlines from one flat ground line. Frame order from left to right: small puff, growing, widest, thinning, last specks. Bold hand-carved ink brush style like a Vietnamese Dong Ho woodblock print, solid opaque shapes, crisp edges, flat colors, no soft glow, no blur, no transparency, no gradients. Effect only: no person, no hand, no weapon, no scenery. Background: one solid flat chroma green #00FF00. No text, no letters, no watermark, no green in the effect.
```

Hai hiệu ứng **MỚI** chưa được code gọi tới. Claude gắn vào sau khi có hình.

## G. Nhạc và tiếng

**Cần bạn quyết trước khi dùng:** GDD mục 15.3 ghi âm thanh lấy ngoài chỉ dùng nguồn CC0. Nhạc do AI tạo đi theo điều khoản và gói của từng công cụ, không phải CC0. Muốn dùng trong bản bán thì phải kiểm quyền thương mại của gói đang dùng và cho phép sửa luật này.

### Nhạc (chọn chế độ không lời)

**[ ] Trận với Lam** · lưu `audio/music_lam_duel.wav`

```text
Instrumental game music loop, 90 to 120 seconds, 60 BPM. Slow sorrowful duel between a brother and sister in an old salt warehouse. Solo dan nhi two-string fiddle carries a simple original lament, soft bamboo flute answers, sparse low drum and wood block keep a tense pulse. It grows slightly in the middle but never becomes heroic. Inspired only by the instruments of northern Vietnamese village theatre. Original melody, natural acoustic recording, clean ending that loops smoothly back to the start. No vocals, no chanting, no religious or ritual music, no modern synths, no electric guitar, no quotation of any existing song.
```

**[ ] Chợ phiên màn 2** · lưu `audio/music_market.wav`

```text
Instrumental game music loop, 90 seconds, 100 BPM. A lively but light riverside market. Playful bamboo flute, plucked moon lute, wood block and small hand drum, bright original folk-like melody. Inspired only by the instruments of northern Vietnamese village theatre. Original melody, natural acoustic recording, clean ending that loops smoothly back to the start. No vocals, no chanting, no religious or ritual music, no modern synths, no electric guitar, no quotation of any existing song.
```

**[ ] Cồn Muối** · lưu `audio/music_salt_coast.wav`

```text
Instrumental game music loop, 90 seconds, 80 BPM. A wide lonely salt coast. Airy bamboo flute, long low fiddle notes, slow soft drum, plenty of empty space, slightly uneasy. Inspired only by the instruments of northern Vietnamese village theatre. Original melody, natural acoustic recording, clean ending that loops smoothly back to the start. No vocals, no chanting, no religious or ritual music, no modern synths, no electric guitar, no quotation of any existing song.
```

**[ ] Hồi tưởng** · lưu `audio/music_flashback.wav`

```text
Instrumental game music loop, 75 seconds, 66 BPM. A quiet childhood memory by a pond at dusk. Gentle plucked zither and soft bamboo flute, tender and a little sad, no drums. Inspired only by the instruments of northern Vietnamese village theatre. Original melody, natural acoustic recording, clean ending that loops smoothly back to the start. No vocals, no chanting, no religious or ritual music, no modern synths, no electric guitar, no quotation of any existing song.
```

**[ ] Menu chính** · lưu `audio/music_menu.wav`

```text
Instrumental game music loop, 75 seconds, 70 BPM. A calm proud opening theme. One deep village drum, bamboo flute and plucked moon lute, a short memorable original melody. Inspired only by the instruments of northern Vietnamese village theatre. Original melody, natural acoustic recording, clean ending that loops smoothly back to the start. No vocals, no chanting, no religious or ritual music, no modern synths, no electric guitar, no quotation of any existing song.
```

### Tiếng nền và hiệu ứng

**[ ] Nền chợ phiên** · lưu `audio/amb_market.wav`

```text
30 seconds, seamless loop. Distant murmur of an old rural market with no understandable words, soft basket creaks, a few chickens, light wind. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Nền bãi muối** · lưu `audio/amb_salt_coast.wav`

```text
30 seconds, seamless loop. Open coastal wind, small distant waves, a few far shore birds. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Nền rừng sú vẹt** · lưu `audio/amb_mangrove.wav`

```text
30 seconds, seamless loop. Quiet mangrove at low tide, tiny mud pops, dripping water, soft insects, leaves moving. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Nền bờ ao** · lưu `audio/amb_pond_dusk.wav`

```text
30 seconds, seamless loop. Village pond at dusk, frogs, crickets, gentle bamboo rustle. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Xích quăng** · lưu `audio/sfx_chain_whip.wav`

```text
1 second. A heavy iron chain whipped quickly through the air, sharp metal rattle at the end. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Xích trúng** · lưu `audio/sfx_chain_hit.wav`

```text
0.6 seconds. A heavy iron chain striking a wooden post, dull impact with a short metal rattle. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Rơi xuống nước** · lưu `audio/sfx_water_splash.wav`

```text
1.2 seconds. One person falling into a calm river, a deep splash and a few drops. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Thuyền chòng chành** · lưu `audio/sfx_boat_creak.wav`

```text
1.5 seconds. A small bamboo boat tilting, soft wood creak and water slapping the hull. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Bước cà kheo** · lưu `audio/sfx_stilt_step.wav`

```text
0.4 seconds. One heavy wooden stilt tip stepping into wet sand. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Báo triều lên** · lưu `audio/sfx_tide_warning.wav`

```text
4 seconds. A tide rushing in from far away, growing steadily louder, no melody. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```

**[ ] Song kiếm** · lưu `audio/sfx_sword_twin.wav`

```text
0.5 seconds. Two short light swords cutting the air one right after the other, thin quick whooshes. Dry clean close recording, no music, no voice, no reverb tail, no modern sounds.
```
