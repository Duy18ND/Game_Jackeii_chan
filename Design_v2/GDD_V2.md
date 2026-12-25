# Hậu Duệ Hắc Hổ · GDD v2

Bản thiết kế gộp các quyết định người dùng duyệt ngày 22/12/2026. Thư mục `Design/` vẫn giữ nguyên bản gốc. Chỗ nào GDD v2 khác `Design/`, làm theo GDD v2. Sau khi chơi thử bản M0 mới, người dùng tự quyết có chép thay đổi vào `Design/` hay không.

**Ký hiệu**

- **[Chốt]**: giữ nguyên từ concept gốc.
- **[Đổi, đã duyệt]**: đổi so với concept, người dùng duyệt 22/12/2026.
- **[Đề xuất]**: Claude thêm vào. Được dùng, mọi con số để trong ScriptableObject, chơi thử thấy không ổn thì báo người dùng.

---

## 0. Thay đổi so với concept gốc

| # | Concept gốc | GDD v2 | Loại |
| --- | --- | --- | --- |
| 1 | Nhảy: W | Nhảy: **W hoặc Space** | Đổi, đã duyệt |
| 2 | J nhẹ, K nặng, O nắm, U thế tấn, Q/E binh khí | **5 phím hành động:** J đánh theo ngữ cảnh (giữ J để tụ lực), K vật, L đỡ, I chiêu, Q binh khí. Bỏ O, U, E | Đổi, đã duyệt |
| 3 | Ba thế tấn đổi bằng U | Bỏ nút. Dáng đứng tự đổi theo việc đang làm, chỉ để trang trí | Đổi, đã duyệt |
| 4 | Mang 2 binh khí cộng tay không | Mang **1** binh khí cộng tay không. K khi đang cầm binh khí thì **ném binh khí** | Đổi, đã duyệt (ném: Đề xuất) |
| 5 | Đỡ giảm 80%, sức đỡ ẩn | Đỡ **chỉ phía trước**, **thanh Sức đỡ hiện trên HUD**, chống bấm liên tục để hóa giải | Đề xuất, đã duyệt |
| 6 | Không có | **Bất tử 0,6 giây** sau khi trúng đòn | Đề xuất, đã duyệt |
| 7 | Cả bản đầu dài 45–60 phút | **Mỗi màn 45–60 phút** khi chơi kỹ (khoảng 30 phút đường chính, phần còn lại là nội dung phụ) | Đổi, đã duyệt |
| 8 | Không có | Trùm phụ, Thuốc cứu, tăng máu tối đa qua nhiệm vụ, miếng vật, mini game | Đề xuất, đã duyệt |
| 9 | Đồ họa làm ở M5 | Làm **màn 1 hoàn chỉnh cả hình và tiếng trước**, đưa lên itch.io làm bản thử, rồi mới sang màn 2 | Đổi, đã duyệt |
| 10 | Không nói | **Không có chưởng bay xa.** Hổ Khiếu là sóng mực tầm ngắn | Đề xuất, đã duyệt |
| 11 | PC kèm bản WebGL trên itch.io | **PC (Windows), WebGL (bản thử itch.io), PS5, Nintendo Switch (OLED).** Port console ở M8 sau bản đầu; ngân sách hiệu năng theo Switch ngay từ bây giờ. Xem mục 18 | Đổi, đã duyệt 23/12/2026 |
| 12 | Pixel art Đông Hồ, khung 384×216, 8 màu | **Hình HD giữ nguyên nét vẽ gốc** (ảnh gốc Google Flow, đủ màu, viền mềm), không đổi sang pixel 8 màu. Khung nhìn vẫn **24×13,5 đơn vị** (bằng khung 384×216 cũ), nhân vật vẫn cao 3 đơn vị; bỏ Pixel Perfect Camera. Ảnh map nhập PPU 56. Hình nhân vật làm sau phải cùng kiểu HD. Xem mục 15.1 | Đổi, đã duyệt 23/12/2026 |

Giữ nguyên từ concept: cốt truyện, nhân vật, 9 chiêu Hắc Hổ quyền, luật vật và 4 nhịp trống, điểm Tâm, ba kết cục, 5 màn, 6 trùm, luật nội dung, hướng hình Đông Hồ (đổi từ pixel sang HD, xem dòng 12).

---

## 1. Lối chơi tóm tắt

Hành động màn ngang 2D, một mặt phẳng ngang có nhảy. Ba trụ cột [Chốt]: **đánh, đỡ đúng lúc, vật ngã**. Nhịp trống báo thế trận.

**Vòng đánh cốt lõi** [Đề xuất]: đánh J-J-J làm choáng → bấm K vào thế vật → trống dồn thì bấm đúng hướng → quật ngửa để tha (+Tâm, +nội khí).

**Lựa chọn xuyên suốt** [Chốt]: cầm binh khí thì đánh nhanh, đánh xa, nhưng không vật được nên không cộng Tâm. Tay không thì phải đỡ khéo và vật, chậm hơn nhưng được nội khí và Tâm.

---

## 2. Điều khiển

| Hành động (id) | Bàn phím | Tay cầm | Việc |
| --- | --- | --- | --- |
| `Move` | A / D (mũi tên) | Cần trái / D-pad | Đi |
| `Crouch` | S | Cần trái xuống | Ngồi, hạ hitbox còn 60% |
| `Jump` | W, Space | A | Nhảy |
| `Attack` | J | X | Đánh theo ngữ cảnh (mục 4) |
| `Grab` | K | B | Nắm, vào thế vật. Đang cầm binh khí thì ném binh khí |
| `Guard` | L | RB | Giữ để đỡ. Bấm đúng lúc là hóa giải |
| `Special` | I | RT | Chiêu, kết hợp hướng |
| `WeaponSwitch` | Q | Y | Rút hoặc cất binh khí |
| `Pause` | Esc | Start | Tạm dừng |
| `Confirm` | Enter, J | A | Chọn, lật tranh kể |

- Không dùng hướng "lên" cho việc gì, để W chỉ có nghĩa là nhảy.
- **Tách bấm J nhanh và giữ J:** giữ J **quá 15 khung** mới bắt đầu tụ lực. Thả J trước 15 khung là một đòn chuỗi bình thường.
- Đổi phím được trong Cài đặt (Input System rebinding).

---

## 3. Di chuyển [Đề xuất về số]

| Thông số | Trường | Lam (hồi tưởng) |
| --- | --- | --- |
| Tốc độ đi | 4 đơn vị/giây | 4,8 đơn vị/giây |
| Nhảy | cao 2,5 đơn vị, lên đỉnh trong 0,35 giây, **một lần nhảy** | **nhảy hai lần** |
| Ngồi | hitbox còn 60%, né được đòn Cao | như Trường |
| Bùn | chậm 40% | chậm 40% |

---

## 4. Đánh

### 4.1 Bộ đòn tay không [Đề xuất về số]

Khung hình tính ở 60 khung/giây: khởi / ra đòn / hồi.

| id | Bấm | Sát thương | Khung | Hiệu ứng |
| --- | --- | --- | --- | --- |
| `nhe_1` | J | 4 | 4 / 3 / 8 | |
| `nhe_2` | J (trong chuỗi) | 4 | 4 / 3 / 9 | |
| `nhe_3` | J (trong chuỗi) | 6 | 6 / 3 / 14 | **Choáng 0,6 giây**, mở đường cho vật |
| `tu_luc` | Giữ J rồi thả | 10 đến 16 theo thời gian tụ (tụ đủ sau 40 khung) | 8 / 4 / 18 | Phá thế đỡ, đánh văng 2 đơn vị |
| `quet_chan` | S + J | 5 | 6 / 3 / 14 | Đòn **Thấp**, đánh ngã. Cần để đánh cà kheo của Lão Cà Kheo |
| `da_bay` | J trên không | 6 | 5 / 6 / 10 | Đạp chéo xuống |

- Chuỗi đòn được nối ngay khi hết khung ra đòn, có **bộ đệm phím 8 khung** (code M0 đã có).
- **Đòn nhử** [Chốt, đổi cách bấm]: concept ghi "K rồi hủy bằng L". Vì K đã thành phím vật, đòn nhử thành **đang tụ lực thì bấm L để hủy**. Địch biết đỡ sẽ giơ tay đỡ sớm rồi mở thế 0,5 giây.
- **Cảm giác đánh:** dừng hình 4 khung khi trúng đòn nhẹ, 8 khung khi trúng đòn tụ lực. Rung màn hình nhẹ khi tụ lực trúng và khi quật ngửa.

### 4.2 Độ cao đòn và cách tránh [Đề xuất]

Mỗi `AttackDef` có trường `height`. Địch luôn ra dấu trước khi đánh.

| Độ cao | Dấu báo | Ví dụ | Cách tránh |
| --- | --- | --- | --- |
| `Cao` | Gồng tay ngang | Gậy quét, côn quét | Ngồi né, hoặc đỡ |
| `Giua` | Lùi tay ra sau | Đấm, đâm dao, ném bùn, xích thẳng | Đỡ, hoặc hóa giải |
| `Thap` | Hạ người, chân lướt | Quét chân, côn đâm lao tới | **Nhảy.** Đứng đỡ không được |
| `Nam` | Trống `vao_the` báo trước | Lính Bóng vật, trùm lao vào nắm | Không đỡ được. Nhảy, lùi hoặc ngồi |
| `ChopDo` | Người địch chớp đỏ | Đòn mạnh của trùm | Không đỡ được, nhưng **hóa giải được** |

Dấu báo dùng cả **hình dáng lẫn biểu tượng**, không chỉ dựa vào màu, để người mù màu vẫn đọc được.

### 4.3 Sau khi trúng đòn

- Trường **bất tử 0,6 giây** (36 khung), người nhấp nháy. Tránh bị 4 địch đánh liên tiếp không thoát được.
- Địch không có bất tử sau khi trúng đòn, để chuỗi đòn của Trường vẫn ăn trọn.

---

## 5. Đỡ và hóa giải [Chốt về luật, Đề xuất về số]

- **Giữ L** để đỡ, chỉ đỡ được đòn đến từ **phía trước**. Bị đánh sau lưng thì trúng đủ.
- Đỡ thường giảm **80%** sát thương và bị đẩy lùi nhẹ.
- **Thanh Sức đỡ 100**, hiện trên HUD:
  - Đỡ đòn nhẹ mất 10, đòn nặng hoặc phá thế mất 25.
  - Sau 1 giây không đỡ thì hồi 25 mỗi giây.
  - Về 0 là **vỡ đỡ**: choáng 1 giây, rồi thanh đầy lại.
- **Hóa giải:** đòn trúng trong N khung đầu kể từ lúc **vừa bấm** L (Dễ 10, Thường 6, Khó 4).
  - Kết quả: không mất máu, không mất Sức đỡ, địch mất thế 0,6 giây, +35 nội khí, hiện **dấu son đỏ**.
  - **Chống bấm liên tục:** thả L rồi bấm lại trong vòng 20 khung thì lần bấm đó không mở cửa sổ hóa giải.
- Đỡ không được đòn `Thap`, `Nam`, `ChopDo`. Đòn `ChopDo` vẫn hóa giải được.
- Không đỡ được khi đang ở trên không.

---

## 6. Thế vật và nhịp trống [Chốt về luật, Đề xuất về số]

1. Bấm **K** khi sát địch (tầm 0,8 đơn vị), tay không. Nếu địch đang ra đòn thì Trường bị trúng.
   - Địch **đang choáng** thì vào thế ngay và được **+30% lợi thế** [Đề xuất].
2. Trống `vao_the` (nhanh). Giằng co 1 đến 2 giây, bấm J để ghì lấy lợi thế.
3. Trống `sap_nga` (dồn). Mũi tên hiện ra: **trái, phải hoặc xuống**, tính theo màn hình chứ không theo hướng mặt.
   - Bấm đúng trong cửa sổ theo độ khó → đòn **"Lấm Lưng Trắng Bụng"** → trống `phan_thang_bai`.
   - Bấm sai hoặc không bấm → mất lợi thế. Lợi thế đã thấp thì Trường bị quật, mất máu, trống `qua_nguy`, có thêm 1 lần nữa.
4. Bị địch nắm: trống báo trước. Đến `sap_nga` thì bấm **ngược** hướng mũi tên để thoát.
5. **Trong lúc Trường đang vật**, chỉ 1 địch khác được tấn công [Đề xuất].
6. Mỗi tín hiệu trống có biểu tượng nhỏ trên đầu nhân vật cho người tắt tiếng [Chốt].

**Địch chịu thua:** quỳ 3 giây rồi bỏ chạy.

---

## 7. Nội khí và chiêu

### 7.1 Nội khí [Chốt: 3 vạch, nạp khi đỡ đúng và vật thắng]

| Nguồn | Điểm |
| --- | --- |
| Hóa giải | +35 |
| Đỡ thường | +2 |
| Vật thắng | +60 |
| Đánh trúng bằng đòn thường | +0 |
| Nhịp lắng của Chú Kép | +10 mỗi giây |
| Thuốc khí | +100 |

Mỗi vạch 100 điểm, tối đa 3 vạch.

### 7.2 Chín chiêu Hắc Hổ quyền [Chốt: tên và mô tả. Đề xuất: cách bấm]

| # | Chiêu | Bấm | Nội khí | Có ở bản đầu |
| --- | --- | --- | --- | --- |
| 1 | Hổ Xuất Sơn | I | 1 vạch | Có |
| 2 | Hổ Vĩ Tảo | S + I | 1 vạch | Có |
| 3 | Hổ Trảo | Tiến + I | 1 vạch | Có |
| 4 | Hổ Khiếu | Lùi + I. Sóng mực tầm 3 đơn vị, đẩy lùi cả đám | 1 vạch | Có |
| 5 | Hổ Phục | Ngồi né đúng lúc một đòn Cao (hoặc hóa giải một đòn Cao) rồi bấm I trong 20 khung | 0 | Có |
| 6 | Hổ Dược Giản | Trên không + I | 1 vạch | Không |
| 7 | Hổ Bão Sơn | Trong thế vật, khi trống `sap_nga` thì bấm I thay cho hướng. Quật chắc chắn | 1 vạch | Không |
| 8 | Hắc Hổ Liên Hoàn | Giữ I 0,5 giây | 2 vạch [Chốt] | Không |
| 9 | Hổ Quy Sơn | Tự kích hoạt ở pha ẩn của trận cuối, chỉ L có tác dụng | 0 | Không |

- **Không có chưởng bay xa** [Đề xuất, đã duyệt]. Hiệu ứng chiêu là **vệt mực**, kèm chữ tên chiêu viết kiểu thư pháp.
- Chưa nhặt trang thì tổ hợp phím chiêu đó không ra gì. Nhặt trang thì hiện cửa sổ "Chiêu mới" có hướng dẫn bấm.

### 7.3 Miếng vật học ở màn nghỉ [Đề xuất]

Sau mỗi màn chọn học **1 trong 2** miếng được đưa ra.

| id | Miếng | Tác dụng |
| --- | --- | --- |
| `ngang_chan` | Ngáng chân | Thêm một hướng quật, cửa sổ `sap_nga` dài hơn 0,1 giây |
| `ghi_vai` | Ghì vai | Lợi thế khi giằng co +30% |
| `gong_thoat` | Gồng thoát | Cửa sổ thoát khi bị nắm dài hơn 0,15 giây |
| `dung_tan_vung` | Đứng tấn vững | Sức đỡ +20 |

---

## 8. Binh khí [Chốt: điểm mạnh, yếu. Đổi, đã duyệt: 1 ô]

- Mang **1 binh khí** cộng tay không. **Q** để rút hoặc cất.
- **K khi đang cầm binh khí = ném binh khí** về phía trước [Đề xuất]: sát thương bằng đòn nặng của binh khí đó, rồi mất binh khí, về tay không và vật được ngay.
- Binh khí rơi khi Trường trúng đòn tụ lực của địch hoặc bị quật [Chốt: rơi khi bị đánh mạnh].
- Nhặt binh khí mới khi đang cầm một cái thì đổi chỗ, cái cũ rơi xuống đất.

| id | Tầm | Đòn nhẹ / nặng | Độ bền | Đặc biệt |
| --- | --- | --- | --- | --- |
| `gay_tre` | 2,0 | 5 / 10 | 20 | Quét được cả đám |
| `con` | 1,6 | 6 / 18 | 25 | Phá thế đỡ, chậm |
| `xich` | 3,0 | 4 / 6 | 18 | K **kéo** địch trong tầm 3 đơn vị lại sát người, rồi tự về tay không để vật (thay cho ném) |
| `dao` | 1,3 | 8 / 20 | 15 | Sát thương cao |
| `song_kiem` | 1,1 | 3 / 8 | không gãy | Chỉ Lam dùng |

Với binh khí, **giữ J để tụ lực** là đòn nặng của binh khí đó.

---

## 9. Máu, mạng, chết, lưu

| Hạng mục | Thiết kế |
| --- | --- |
| Máu Trường | Bắt đầu 100. **Tăng tối đa lên 150** qua 5 nhiệm vụ phụ, mỗi nhiệm vụ +10 [Đề xuất]. Không có cửa hàng tăng chỉ số [Chốt] |
| Máu Lam | 70 [Chốt: ít máu] |
| Mạng | **Không tính mạng.** Chết thì chơi lại từ đầu đoạn khóa hoặc đầu pha trùm |
| Thuốc cứu | Hết máu thì tự dậy tại chỗ với 50% máu. Mang tối đa 1 |
| Lưu | **3 ô lưu.** Tự lưu ở trạm (lều nghỉ ven đường) và cuối mỗi khu. Lưu: màn đã qua, trang đã nhặt, Tâm, chiêu, miếng vật, máu tối đa, tiền, thuốc, nhiệm vụ, độ khó |
| Chơi lại màn | Từ làng chọn lại màn đã qua để tìm trang và nhiệm vụ bỏ lỡ. Tâm tính theo lần chơi tốt nhất của mỗi màn |

---

## 10. Độ khó [Chốt: 3 mức, Dễ nới khung hóa giải và trống báo sớm hơn]

| Thông số | Dễ | Thường | Khó |
| --- | --- | --- | --- |
| Sát thương địch | ×0,6 | ×1 | ×1,3 |
| Khung hóa giải | 10 | 6 | 4 |
| Hao Sức đỡ | ×0,7 | ×1 | ×1,3 |
| Trống báo địch sắp nắm | sớm 0,6 giây | 0,4 giây | 0,25 giây |
| Cửa sổ bấm hướng khi vật | 0,8 giây | 0,5 giây | 0,35 giây |
| Số địch cùng tấn công | 3 | 4 | 5 |
| Giá thuốc | ×0,7 | ×1 | ×1,3 |

Đổi độ khó được bất cứ lúc nào trong menu tạm dừng [Đề xuất].

---

## 11. Tiền và cửa hàng [Đề xuất]

- **Đồng tiền** có từ: đập chum sành, sạp chợ, bù nhìn rơm; cứu dân làng; thắng sới vật phụ và mini game. Mỗi màn có khoảng **150 đến 250 tiền**.
- **Sạp thuốc của Bà Lang** có từ màn 2, rồi ở màn nghỉ và ở trạm lều.

| id | Món | Tác dụng | Giá | Mang tối đa |
| --- | --- | --- | --- | --- |
| `thuoc_hoi_mau` | Thuốc hồi | +40 máu | 30 | 2 |
| `thuoc_khi` | Thuốc khí | +1 vạch nội khí, nội khí nạp nhanh hơn 50% trong 30 giây | 40 | 2 |
| `thuoc_cuu` | Thuốc cứu | Tự hồi sinh 1 lần | 80 | 1 |
| `goi_xoi` | Gói xôi | +15 máu. Chỉ nhặt trong màn, không bán | | |

Màn 1 chưa có Bà Lang: thuốc chỉ có từ phần thưởng.

---

## 12. Điểm Tâm [Chốt: ẩn, quyết định kết cục. Số theo `Design/data/diem_tam.json`]

Thêm luật chống trừ oan [Đề xuất]:

- Chỉ trừ Tâm khi **đánh trực tiếp** bằng J, đòn tụ lực hoặc binh khí cầm tay vào kẻ đang quỳ chịu thua hoặc dân làng.
- Đòn diện rộng (Hổ Khiếu, gậy quét) và binh khí ném **không trúng** kẻ đang quỳ và dân làng.

---

## 13. Kẻ địch

### 13.1 Lính Bóng [Chốt: các biến thể. Đề xuất: số]

| id | Máu | Đòn chính (độ cao) | Dạy người chơi | Rơi |
| --- | --- | --- | --- | --- |
| `linh_bong_tay_khong` | 20 | Đấm 2 đòn (Giữa), hay đỡ | Phá đỡ bằng tụ lực, đòn nhử, Hổ Trảo | |
| `linh_bong_dao` | 18 | Lao tới đâm nhanh (Giữa) | Hóa giải | `dao` |
| `linh_bong_gay` | 24 | Quét tầm xa (Cao) | Ngồi né | `gay_tre` |
| `linh_bong_nem_bun` | 14 | Ném bùn từ xa (Giữa), trúng thì chậm 1 giây | Đỡ, áp sát | |
| `linh_bong_vat` | 30 | Lao vào nắm (Nắm), có trống báo | Nghe trống, nhảy hoặc lùi, thoát khi bị nắm | |

### 13.2 Trùm phụ [Đề xuất, mới]

Là Lính Bóng loại khỏe hơn: dùng lại hình, to hơn một chút, đổi màu khăn, thêm 1–2 đòn.

| id | Tên | Màn | Máu | Nét riêng |
| --- | --- | --- | --- | --- |
| `doi_truong_bong_gay` | Đội trưởng Bóng Gậy | 1 | 70 | Quét hai vòng (Cao rồi Thấp): ngồi rồi nhảy |
| `bong_dao_doi` | Bóng Dao Đôi | 2 | 70 | Chuỗi 3 nhát (Giữa), nhát cuối chớp đỏ |
| `bong_vat_luc_si` | Bóng Vật Lực Sĩ | 3 | 90 | Nắm hai lần liên tiếp. Phải vật thắng 2 keo |
| `bong_nem_bun_dau_muc` | Bóng Ném Bùn Đầu Mục | 4 | 70 | Ném bùn ba hướng, đứng trên cao |
| `hinh_bong_hoc_tro` | Hình bóng học trò cũ | 5 | 80 | Bắt chước 2 chiêu Hắc Hổ quyền |

### 13.3 Trùm chính [Chốt: lối đánh và các pha. Chi tiết theo `Design/docs/04_MAN_CHOI_VA_TRUM.md`]

Chỉ thêm độ cao cho từng đòn:

| Trùm | Máu | Đòn (độ cao) |
| --- | --- | --- |
| Gã Đầu Lĩnh | 160 | Quét côn (Cao), bổ côn (Giữa), đâm lao (Thấp), pha 2 nắm (Nắm) |
| Thủy Xà | 180 | Xích thẳng (Giữa), xích vòng (Thấp, phải nhảy), kéo xuống nước (Nắm) |
| Lão Cà Kheo | thanh Vững 100, máu 150 | Bổ côn từ trên cao (ChopDo), bước dài vượt qua người |
| Lam | thanh Thế 100 | Chuỗi 5 nhát (Giữa, nhát 5 ChopDo), pha 2 dùng Hổ Xuất Sơn, Hổ Vĩ Tảo (Thấp), Hổ Trảo, nắm |
| Đô Sắt *(để sau)* | 3 nấc vật | Đấm nặng (ChopDo), vật (Nắm) |
| Bà Mười Tám *(để sau)* | 400 | 4 pha theo concept |

Vào trận với Lam thì Trường tự cất binh khí, vì trận này chỉ thắng bằng quật ngửa [Đề xuất].

---

## 14. Màn chơi

### 14.1 Tổng quan [Chốt: 5 màn và hồi tưởng. Đổi, đã duyệt: thời lượng]

| Màn | Các khu | Trùm phụ | Trùm chính | Đường chính / chơi kỹ |
| --- | --- | --- | --- | --- |
| 1. Hạ Đê ngày hội | Sới vật ngoài sân đình, ruộng bùn, đường làng, đường đê, đầu đê | Đội trưởng Bóng Gậy | Gã Đầu Lĩnh | 30 / 55 phút |
| 2. Bến Vạn và chợ phiên | Chợ phiên, sạp thuốc, cầu tre ra bến, dãy thuyền nan, giữa sông | Bóng Dao Đôi | Thủy Xà | 30 / 55 phút |
| HT. Hồi tưởng của Lam | Sân nhà, bờ ao | | | 12 / 20 phút |
| 3. Cồn Muối | Ruộng muối, rừng sú vẹt, lều chài, bãi trống, kho muối | Bóng Vật Lực Sĩ | Lão Cà Kheo, rồi Lam | 35 / 60 phút |
| 4. Đêm lũ ở Cống Đá *(để sau)* | Thân đê trong mưa, bè chuối, cống đá | Bóng Ném Bùn Đầu Mục | Đô Sắt | 30 / 50 phút |
| 5. Am Mười Tám *(để sau)* | Hang đá vôi, sông ngầm, am trên đỉnh | Hình bóng học trò cũ | Bà Mười Tám | 35 / 60 phút |

- **Bản đầu:** màn 1, 2, hồi tưởng, màn 3, khoảng **2,5 đến 3 giờ** khi chơi kỹ. Dừng sau trận với Lam [Chốt].
- **Màn nghỉ ở làng** xen giữa các màn: học miếng vật, mua thuốc, chọn lại màn cũ.
- **Bản đồ tranh cuộn** kiểu Đông Hồ giữa các màn, vẽ đường Hạ Đê → Bến Vạn → Cồn Muối.
- **Mỗi màn là một scene, các khu nối liền** trên cùng một đường đi, **không có màn đen hay hình chờ giữa các khu** (đoạn nối ~1 màn hình: phông xa hòa dần, mặt đất đổi dần, đồ vật che chỗ ghép). Chỉ chuyển cảnh khi sang màn mới (tranh cuộn bản đồ) hoặc khi xem tranh kể. Ảnh map pixel 8 màu nhẹ, tải một lần lúc vào màn; màn nào quá lớn thì nạp khu kế tiếp ngầm (additive) khi đang đi. [Đổi, user yêu cầu 22/12: trước là "mỗi khu một scene riêng"]
- Trận đánh chỉ diễn ra ngoài sân. Đình, chùa, nhà thờ đá chỉ là phông nền xa [Chốt].

### 14.2 Nội dung phụ mỗi màn [Đề xuất]

Mỗi màn có: 1 sới vật phụ, 1–2 mini game, 2–3 nhiệm vụ, 1–2 trang quyền phổ giấu.

| Màn | Mini game | Nhiệm vụ phụ (thưởng) |
| --- | --- | --- |
| 1 | Keo vật thờ (hướng dẫn), thi vật trai làng, **cướp cầu bùn** [Chốt], **đập niêu** | Tìm 3 dùi trống bị cướp của Chú Kép (Chú Kép đi theo đánh trống). Cứu 2 dân làng (+Tâm, +10 máu tối đa) |
| 2 | **Đua thuyền nan**, sới vật ở bến | Hái 5 cây thuốc nam cho Bà Lang (+10 máu tối đa). Tìm trang 2 dưới sạp |
| HT | Chém hình nộm rơm tính giờ, đánh trận giả bằng que với lũ trẻ | Lam chép lén trang 3 |
| 3 | **Đi cà kheo** cùng dân chài, sới vật ở lều chài | Cứu nhóm diêm dân (+10 máu tối đa). Dân chài giữ hộ trang 4. Đi theo thủy triều để lấy trang 5 |
| 4 | Quay tời đóng 3 cửa cống | Cứu người trên bè chuối (+10 máu tối đa) |
| 5 | Chèo thuyền qua sông ngầm | Tìm trang 8 (+10 máu tối đa: ông lão giữ hang) |

### 14.3 Luật mini game [Đề xuất]

| Mini game | Luật | Thời gian | Thưởng |
| --- | --- | --- | --- |
| Cướp cầu bùn | Trường đấu 2 trai làng dưới ruộng bùn, đồng đội chỉ để trang trí. K giành cầu (keo vật ngắn), L đẩy người cản. Đưa cầu vào hố được điểm. Bùn chậm 40%, cầm cầu chậm thêm 20% | 2 phút | Thuốc hồi, 30 tiền |
| Đập niêu | Niêu treo đung đưa, màn tối dần như bị bịt mắt. Nghe tiếng mõ rồi bấm J đúng lúc. 3 lượt | 1 phút | 20 tiền mỗi niêu vỡ |
| Đua thuyền nan | Bấm A và D xen kẽ theo nhịp trống chèo để chèo, S để cúi tránh cành cây | 90 giây | Thuốc khí, 40 tiền |
| Đi cà kheo | Giữ thăng bằng bằng A và D trước gió và sóng, đi hết bãi | 60 giây | 40 tiền, câu chuyện của dân chài |
| Chém hình nộm (Lam) | Chém hết hình nộm trước khi hết giờ, nhảy hai lần lên cọc | 90 giây | Dạy song kiếm |
| Quay tời cống | Giữ K 3 giây ở mỗi cửa cống, Lính Bóng xông vào cắt ngang | | Theo truyện |

Thua mini game không mất gì, chơi lại được.

### 14.4 Ví dụ màn 1 khi chơi kỹ (khoảng 55 phút)

1. Keo vật thờ hướng dẫn: 5 phút
2. Thi vật với trai làng: 5 phút
3. Cướp cầu bùn và đập niêu: 6 phút
4. Lính Bóng phá hội, 3 đoạn khóa ở đường làng: 10 phút
5. Nhiệm vụ tìm dùi trống: 8 phút
6. Đường đê: 2 đoạn khóa, cứu dân làng, sới vật phụ ở gốc gạo: 10 phút
7. Trùm phụ Đội trưởng Bóng Gậy: 4 phút
8. Trùm chính Gã Đầu Lĩnh: 5 phút
9. Tranh kể, về màn nghỉ học miếng vật: 2 phút

### 14.5 Trang quyền phổ [Theo `Design/docs/02_COT_TRUYEN.md` mục 7]

Màn 1 không có trang. Màn 2: trang 1, 2. Hồi tưởng: trang 3. Màn 3: trang 4, 5. Màn 4: trang 6, 7. Màn 5: trang 8, 9.

---

## 15. Hình, giao diện, âm thanh

### 15.1 Hình [Chốt: tinh thần Đông Hồ, nhân vật cao 3 đơn vị. Đổi, đã duyệt 23/12/2026: HD thay cho pixel 384×216]

- **Hình HD theo ảnh gốc** (Google Flow), giữ nét vẽ tay, đủ màu, viền mềm. Người dùng chọn kiểu này sau khi xem bản pixel 8 màu ("xấu và đau mắt"). Bảng 8 màu trong `Design/data/bang_mau.json` vẫn là màu chủ đạo để vẽ và chọn ảnh, không còn là giới hạn cứng.
- **Kích thước thế giới không đổi:** một khung nhìn là 24×13,5 đơn vị, mặt đất ở y = 0, nhân vật cao 3 đơn vị. Ảnh map xuất bằng `Tools/pixel/pixelize.py --hd` (gấp 3,5 lần bản pixel) vào `Assets/_Project/Art/MapHD/`, nhập **PPU 56**, lọc Bilinear, nén chất lượng cao, không mipmap, cạnh ảnh là bội số của 4. Bộ pixel cũ ở `Art/Map/` chỉ để tham khảo.
- **Camera:** bỏ Pixel Perfect Camera, cảnh trôi mượt dưới mức pixel. Chữ và UI vẫn ở canvas riêng.
- Viền đen dày như bản khắc gỗ, mảng màu phẳng.
- Mỗi động tác 4 đến 6 khung hình.
- Trường cần khoảng **18 động tác**: đứng, đi, nhảy lên, rơi, ngồi, đánh 1, 2, 3, tụ lực, quét chân, đá bay, đỡ, vỡ đỡ, trúng đòn, ngã và dậy, vào thế vật, quật, bị quật.
- **Hiệu ứng:** vệt mực khi trúng đòn, vệt mực cuộn khi tụ lực, dấu son đỏ khi hóa giải, bùn bắn khi quật ngửa, giấy điệp lấp lánh ở menu.

### 15.2 Giao diện [Đề xuất, chi tiết sẽ ở `UNITY_UI_DESIGN.md`]

- **Trải nghiệm hiện đại:** đổi phím, hỗ trợ tay cầm, phụ đề, biểu tượng trống, chỉnh âm lượng.
- **Chữ và UI nằm trên canvas riêng** ở độ phân giải gấp 2 đến 3 lần khung 384×216, để chữ tiếng Việt chồng dấu (ệ, ở, ữ) đọc rõ. Phông vẫn mang dáng pixel. Phông phải có đủ dấu tiếng Việt và giấy phép rõ ràng. **[Đổi, đã duyệt 25/12/2026]** Phông chính là **Be Vietnam Pro** (OFL 1.1), không theo dáng pixel nữa vì hình đã là HD.
- **HUD góc trên trái:** máu (dải vải nâu), Sức đỡ, 3 vạch nội khí (3 chiếc trống con), ô binh khí kèm độ bền, tiền. **Thanh máu trùm** ở dưới màn hình, chia nấc theo pha. **Không có thanh Tâm.**
- **Menu tạm dừng** có danh sách chiêu và cách bấm.
- **Màn tổng kết cuối màn:** thời gian, số người đã tha, số trang tìm được, nhiệm vụ đã làm. Không hiện Tâm.
- **Sổ tay:** trang quyền phổ, miếng vật, nhân vật đã gặp, chuyện dân làng kể.
- Mọi chữ người chơi đọc nằm trong **bảng chuỗi** (Unity Localization hoặc CSV), để sau thêm tiếng Anh và tiếng Nhật [Chốt: thêm sau] mà không phải sửa code.

### 15.3 Âm thanh [Chốt về hướng]

- Trống hội vật theo 4 tín hiệu, dùng âm thanh tạm từ M1.
- Nhạc cụ chèo, âm thanh môi trường, tiếng hô ngắn.
- Không dùng nhạc nghi lễ tín ngưỡng.
- Âm thanh lấy ngoài chỉ dùng nguồn có giấy phép CC0 rõ ràng.
- **[Đổi, đã duyệt 25/12/2026]** Được dùng nhạc và tiếng do AI tạo nếu gói đang dùng cho quyền thương mại. Lưu tên công cụ, gói và ngày tạo của từng file vào `Design_v2/NGUON_AM_THANH.md`.

---

## 16. Lộ trình mới [Đổi, đã duyệt: màn 1 hoàn chỉnh trước]

| Mốc | Nội dung | Xong khi |
| --- | --- | --- |
| **M0** | Sửa M0 theo GDD v2: bàn phím 5 nút, đỡ mới và Sức đỡ, tụ lực, quét chân, đá bay, độ cao đòn, bất tử sau trúng đòn. Test, build | Người dùng chơi thử thấy đánh và đỡ đã tay |
| **M1** | Vật và 4 nhịp trống, hóa giải đầy đủ, nội khí, AI địch và giới hạn số địch, 5 Lính Bóng, chịu thua và Tâm | Một đoạn khóa có đủ 5 loại Lính Bóng, vật được |
| **M2** | Binh khí (1 ô, ném), khung trùm, Gã Đầu Lĩnh, trùm phụ màn 1, cướp cầu bùn, đập niêu, 2 chiêu thử | Đánh được trùm màn 1 |
| **M3** | Màn 1 đầy đủ nội dung (grey-box): 5 khu, nhiệm vụ, sới phụ, tiền, lưu, màn nghỉ, tranh kể, UI thật | Màn 1 chơi kỹ được 45–60 phút |
| **M4** | Hình Đông Hồ và âm thanh cho màn 1, bản thử itch.io (PC và WebGL), chơi thử 3–5 người | Có link itch.io |
| **M5** | Màn 2: Bến Vạn, Bà Lang, thuyền, Thủy Xà, đua thuyền | |
| **M6** | Hồi tưởng của Lam, màn 3, Lão Cà Kheo, trận với Lam | |
| **M7** | Hoàn thiện bản đầu: cân bằng, độ khó, sửa lỗi | Bản đầu 2,5–3 giờ |
| **M8** | Port PS5 và Nintendo Switch (OLED): dev kit, lớp nền tảng, hiệu năng Switch, chứng nhận hệ máy, xếp hạng tuổi, trang cửa hàng (mục 18) | Chơi hết bản đầu trên cả hai máy, nộp chứng nhận |

Màn 4, màn 5, ba kết cục, tiếng Anh, tiếng Nhật, hai người chơi: để sau bản đầu [Chốt].

---

## 17. Câu hỏi đã chốt (22/12/2026: người dùng "chốt all gợi ý mới")

Toàn bộ GDD v2 được duyệt, kể cả các mục [Đề xuất]. Các câu hỏi trước đây còn mở:

1. **Ném binh khí bằng K:** giữ. Riêng xích thì K là kéo.
2. **Hổ Phục:** ngồi né đúng lúc một đòn Cao (hoặc hóa giải một đòn Cao) rồi bấm I trong 20 khung.
3. **Hắc Hổ Liên Hoàn:** giữ I 0,5 giây, tốn 2 vạch.
4. **Thứ tự xét kết cục:** giữ thứ tự đề xuất ở `Design/docs/02_COT_TRUYEN.md` mục 6. Chưa cần cho bản đầu.
5. **Phông chữ:** chọn ở mốc M4 khi viết `UNITY_UI_DESIGN.md`.

Cốt truyện và đoạn mở đầu: xem `Design_v2/COT_TRUYEN_MO_DAU.md`.

---

## 18. Nền tảng [Đổi, đã duyệt 23/12/2026]

| Nền tảng | Vai trò | Độ phân giải, khung hình | Điều khiển |
| --- | --- | --- | --- |
| **PC (Windows)** | Bản chính, build mỗi mốc | Theo màn hình, 60 khung/giây | Bàn phím, tay cầm Xbox, DualSense |
| **WebGL (itch.io)** | Bản thử để người chơi góp ý (M4, M7) | Theo cửa sổ trình duyệt; ảnh có thể giảm cỡ riêng cho bản này để tải nhanh | Bàn phím, tay cầm |
| **PS5** | Port ở M8 | 60 khung/giây | DualSense (rung nhẹ khi trúng đòn và khi vật) |
| **Nintendo Switch (OLED)** | Port ở M8 | 60 khung/giây ở 1080p cắm TV và 720p cầm tay | Joy-Con rời hoặc ghép, Pro Controller |

**Luật kỹ thuật, áp dụng từ bây giờ** [Đề xuất]:

- **Ngân sách theo Switch**, máy yếu nhất: RAM cho game tối đa khoảng 2,5 GB, nạp từng màn (không nạp cả game), ảnh lớn nén theo nền tảng (ASTC cho Switch), chữ và biểu tượng trống đọc được ở 720p trên màn 7 inch.
- **Code không phụ thuộc nền tảng:** lưu game qua một lớp `ISaveBackend` (PC ghi file, PS5 và Switch dùng hệ lưu của máy); nhập liệu chỉ qua Input System; mọi `#if` theo nền tảng gom về một chỗ.
- **Biểu tượng nút theo thiết bị** đang dùng (bàn phím, Xbox, DualSense, Joy-Con), tự đổi khi người chơi đổi thiết bị.
- **Tạm dừng và lưu** khi rút tay cầm, khi máy vào chế độ nghỉ, khi về màn hình chính của máy.

**Việc người dùng phải tự làm:** đăng ký Nintendo Developer Portal và PlayStation Partners để có máy dev (dev kit) và module Unity cho Switch, PS5 (không tải công khai được), chứng nhận hệ máy (TRC của Sony, Lotcheck của Nintendo), xếp hạng tuổi (IARC, ESRB, PEGI). Có thể đăng ký sớm vì chờ duyệt lâu; build console chỉ làm được khi có dev kit.

Bảng việc: `BANG_CONG_VIEC.xlsx` mốc M8 (M8-01 → M8-08), quyết định D13.
