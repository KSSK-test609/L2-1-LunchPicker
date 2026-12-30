# 午餐吃什麼抽籤（LunchPicker）

C# Level 2 Windows Forms 專題。讓中午不知道吃什麼的同學，能快速隨機決定店家，減少討論時間。

## 功能
- 開啟程式後顯示六家預設店家。
- 按「抽籤」立即隨機選店。
- 按「開始」讓店名每 0.1 秒跳動，按「停」保留目前結果。
- 顯示累計完成的抽籤次數。
- 可新增店家，並防止空白或重複輸入。新店家也可以被抽到，關閉程式後不保存。

## 開發環境與執行方式
- Windows、Visual Studio 2022（17.14）、.NET 9、Windows Forms。
- 需安裝 .NET 桌面開發工作負載及 .NET 9 SDK。
- 下載或複製本存放庫，以 Visual Studio 開啟 LunchPicker.sln，按 F5 執行。

## 學習重點
陣列、Random、foreach、Timer、ListBox、事件處理，以及 Array.Resize 新增陣列元素。

## 測試
開發者回報 PRD 功能測試 10/10、預測與驗證測試 3/3 符合預期。

## 執行畫面
![午餐吃什麼抽籤實際執行畫面](screenshots/lunchpicker.webp)

完成一次抽籤後，畫面會顯示抽中的店家與累計次數。
