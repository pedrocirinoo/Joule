using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace BatteryTray.Core;

/// <summary>
/// 繁體中文（台灣）翻譯目錄。以英文原文作為鍵值，
/// 若遇尚未翻譯的新字串將安全地維持英文顯示。
/// Exact = 固定字串；Patterns = 含動態數值的字串。
/// </summary>
public static class TraditionalChinese
{
    private static readonly ConcurrentDictionary<string, string> Cache = new(StringComparer.Ordinal);

    public static string Of(string en)
    {
        if (Exact.TryGetValue(en, out var zhTw)) return zhTw;
        return Cache.GetOrAdd(en, static key =>
        {
            foreach (var (pattern, replacement) in Patterns)
            {
                var m = pattern.Match(key);
                if (m.Success) return m.Result(replacement);
            }
            return key;
        });
    }

    private static (Regex, string) P(string pattern, string replacement) =>
        (new Regex(pattern, RegexOptions.CultureInvariant | RegexOptions.Singleline), replacement);

    // 順序很重要：優先比對到的規則會先生效
    private static readonly (Regex Pattern, string Replacement)[] Patterns =
    {
        P(@"^below (\d+)%$", "低於 $1%"),
        P(@"^(\d+) devices below (\d+)%$", "$1 個裝置電量低於 $2%"),
        P(@"^(.+) below (\d+)%$", "$1 電量低於 $2%"),
        P(@"^(\d+) min ago$", "$1 分鐘前"),
        P(@"^(\d+) h ago$", "$1 小時前"),
        P(@"^(\d+) d ago$", "$1 天前"),
        P(@"^error reading: (.*)$", "讀取錯誤：$1"),
        P(@"^no data right now: (.*)$", "目前無資料：$1"),
        P(@"^Reading error: (.*)$", "讀取錯誤：$1"),
        P(@"^Last reading at (.+)$", "上次讀取於 $1"),
        P(@"^(\d+) controllers wired; showing the first$", "已透過有線連接 $1 支控制器；目前顯示第一支"),
        P(@"^level out of range \((.*)\)$", "電量數值超出範圍（$1）"),
        P(@"^voltage out of range \((.*) mV\)$", "電壓數值超出範圍（$1 mV）"),
        P(@"^(.+): couldn’t open (.+) for reading\.$", "$1：無法開啟 $2 進行讀取。"),
        P(@"^the device answered status (.+)$", "裝置回傳狀態碼 $1"),
        P(@"^XInputGetBatteryInformation returned (.+)$", "XInputGetBatteryInformation 回傳 $1"),
        P(@"^(.+), XInput only gives 4 bands$", "$1，XInput 僅提供 4 段電量顯示"),
        P(@"^battery type (.+)$", "電池類型：$1"),
        P(@"^(.+) · low battery$", "$1 · 低電量"),
        P(@"^Connected · (.+)$", "已連線 · $1"),
        P(@"^Low battery: (.+)$", "低電量：$1"),
        P(@"^(.+) disconnected$", "$1 已中斷連線"),
        P(@"^(.+) connected$", "$1 已連線"),
        P(@"^Welcome to (.+)$", "歡迎使用 $1"),
        P(@"^Plus (\d+) it found but can’t read yet\. They’re under “Show others” at the bottom of the panel\.$",
            "另外偵測到 $1 個尚無法讀取的裝置，位於面板底部的「顯示其他裝置」中。"),
        P(@"^Send my device · (.+)$", "回報我的裝置 · $1"),
        P(@"^(.+)/issues · public$", "$1/issues · 公開"),
        P(@"^Another service\? Send to (.+)$", "使用其他信箱？請寄至 $1"),
        P(@"^Device (\d+)$", "裝置 $1"),
        P(@"^Receiving data from (\d+) devices$", "正在接收 $1 個裝置的資料"),
        P(@"^And (\d+) more\. They all go in the file\.$", "還有另外 $1 個裝置，皆已一併寫入檔案中。"),
        P(@"^The (\d+) devices Windows shows and what each says about battery$", "Windows 顯示的 $1 個裝置及其各自回報的電量資訊"),
        P(@"^The (\d+) devices Windows lists and what each reports about battery$", "Windows 列出的 $1 個裝置及其各自回報的電量資訊"),
        P(@"^What they sent in the (\d+) seconds$", "裝置在這 $1 秒內傳送的資料"),
        P(@"^The data they sent in (\d+) seconds$", "裝置在這 $1 秒內傳送的資料"),
        P(@"^Joule records the data your devices send for (\d+) seconds, to learn how to read their battery\. You review the file before sending\.$",
            "Joule 將記錄您的裝置在 $1 秒內傳送的資料，以學習如何讀取其電量。送出前您可以完整檢視檔案內容。"),
        P(@"^(\d+) times you knew before a device died\.$", "已成功在裝置沒電前提前通知您 $1 次。"),
        P(@"^Joule is free and open source\. If it ever saved you from (.+?), (.+)\.$", "Joule 是免費且開源的軟體。如果它曾幫您避免「$1」，$2。"),
        P(@"^Restart and update to (.+)$", "重新啟動並更新至 $1"),
        P(@"^(.+): no device with battery$", "$1：沒有具備電池的裝置"),
        P(@"^\+(\d+) more$", "另有 $1 個"),
        P(@"^You’re on the latest version \((.+)\)\.$", "目前已是最新版本（$1）。"),
        P(@"^(.+): click here to restart and update\.$", "$1：點選此處以重新啟動並更新。"),
        P(@"^read (.+)$", "已讀取 $1"),
        P(@"^live · (.+)$", "即時 · $1"),
        P(@"^(.+) wired$", "$1（有線連接）"),
    };

    private static readonly Dictionary<string, string> Exact = new(StringComparer.Ordinal)
    {
        ["1 time you knew before a device died."] = "已成功在裝置沒電前提前通知您 1 次。",
        ["8BitDo Ultimate 2C (idle dongle)"] = "8BitDo Ultimate 2C（接收器閒置中）",
        ["A device is missing? Send its details"] = "找不到您的裝置？請回報裝置資訊",
        ["A device that doesn’t show up"] = "未顯示在清單中的裝置",
        ["A number with a little clock"] = "旁邊帶有小時鐘圖示的電量數字",
        ["About"] = "關於",
        ["About and licenses"] = "關於與授權條款",
        ["Adapter"] = "轉接器",
        ["Add another device"] = "新增其他裝置",
        ["Advanced"] = "進階",
        ["All your devices, each with its battery."] = "所有周邊裝置與各自電量，一目了然。",
        ["Allow"] = "允許",
        ["Almost everything is fixed like this:"] = "幾乎所有問題都能透過以下方式解決：",
        ["Always"] = "一律顯示",
        ["Appearance"] = "外觀",
        ["Attach this file, or drag from here"] = "請夾帶此檔案，或直接從這裡拖曳過去",
        ["Attack Shark mouse (wired)"] = "Attack Shark 滑鼠（有線連接）",
        ["Attack Shark, ATK, Keychron and other brands"] = "Attack Shark、ATK、Keychron 及其他品牌",
        ["Auto-hide"] = "自動隱藏",
        ["Back"] = "上一步",
        ["Battery %"] = "電量 %",
        ["Battery for your wireless mouse, headset, controller and keyboard, all in one place."] = "集中檢視無線滑鼠、耳機、控制器與鍵盤的即時電量。",
        ["Below this, the row turns to the alert color"] = "低於此數值時，該裝置列將轉為警示顏色",
        ["Blue"] = "藍色",
        ["Bluetooth address"] = "藍牙位址",
        ["Blur the background"] = "背景模糊效果",
        ["Brand and model, as on the box"] = "品牌與型號（與外包裝標示相同）",
        ["By email"] = "透過電子郵件",
        ["By email, only we see it. We’ll reply there when the device makes it into a version."] = "透過電子郵件寄送僅有開發團隊看得到。當新版本支援該裝置時，我們會直接回信通知您。",
        ["Can read"] = "可讀取",
        ["Cancel"] = "取消",
        ["Carefully, so it never gets in your devices’ way."] = "謹慎運作，絕不干擾您的裝置正常使用。",
        ["Change the headset volume"] = "調整耳機音量",
        ["Check for updates"] = "檢查更新",
        ["Check the device Joule should learn to read."] = "請勾選希望讓 Joule 學習讀取電量的裝置。",
        ["Check what’s included"] = "檢查檔案包含的內容",
        ["Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Send my device” in Settings."] = "請查看面板底部的「顯示其他裝置」，Joule 已偵測到但尚無法讀取的裝置會列在該處。如果那裡也沒有，請至「設定」使用「回報我的裝置」。",
        ["Checking…"] = "正在檢查…",
        ["Choose where you use email. It opens with the address and subject filled in; you only need to attach the file."] = "請選擇您慣用的電子郵件服務。系統會自動填好收件人與主旨，您只需夾帶該檔案即可。",
        ["Click the green button to publish the report."] = "點擊綠色按鈕即可發布回報。",
        ["Click the green button to send."] = "點擊綠色按鈕即可送出。",
        ["Close and reopen it"] = "關閉並重新開啟程式",
        ["Components"] = "元件",
        ["Computer name"] = "電腦名稱",
        ["Connect and disconnect"] = "連線與中斷連線",
        ["Connected · Reading…"] = "已連線 · 讀取中…",
        ["Connected · no battery data"] = "已連線 · 無電量資料",
        ["Continue"] = "繼續",
        ["Continue without a device"] = "略過裝置偵測並繼續",
        ["Copy address"] = "複製電子郵件地址",
        ["Corsair (wireless)"] = "Corsair（無線）",
        ["Corsair Slipstream receiver"] = "Corsair Slipstream 接收器",
        ["Couldn’t check for updates. Details in the log."] = "無法檢查更新，詳細資訊請參閱紀錄檔。",
        ["Couldn’t listen. Close and try again."] = "無法進行監聽，請關閉視窗後再試一次。",
        ["Counted only on this PC. Nothing is sent."] = "僅在本機電腦統計，不會傳送任何資料。",
        ["Custom color"] = "自訂顏色",
        ["Device and battery when it connects or disconnects"] = "裝置連線或中斷連線時顯示名稱與電量",
        ["Device that doesn’t show up"] = "未顯示在清單中的裝置",
        ["Devices are plugged in, but none reported a battery. See each one’s reason below."] = "已偵測到連接的裝置，但均未回報電量。請參閱下方各裝置的詳細原因。",
        ["Devices found"] = "偵測到的裝置",
        ["Didn’t work; try again"] = "執行失敗，請重試",
        ["Disconnected"] = "已中斷連線",
        ["Display"] = "顯示設定",
        ["Don't type passwords while listening."] = "監聽期間請勿輸入密碼。",
        ["Don’t type passwords while listening."] = "監聽期間請勿輸入密碼。",
        ["Done"] = "完成",
        ["Done. The file includes:"] = "完成。此檔案包含以下資訊：",
        ["Drag from here"] = "從這裡拖曳",
        ["Drag the file below into the description box."] = "將下方的檔案拖曳至說明文字框中。",
        ["Drag the file below into the page’s text box."] = "將下方的檔案拖曳至網頁的文字輸入框中。",
        ["Drag the widget to any edge, on any screen"] = "可將小工具拖曳至任何螢幕的任一邊緣",
        ["Drag to any edge, on any screen"] = "拖曳至任何螢幕的任一邊緣",
        ["Edge widget"] = "螢幕邊緣小工具",
        ["Email"] = "電子郵件",
        ["Empty"] = "空白",
        ["End listening"] = "結束監聽",
        ["Exit"] = "結束",
        ["Finish in the browser"] = "在瀏覽器完成最後步驟",
        ["Finish now"] = "立即完成",
        ["Font for the Joule name"] = "Joule 名稱顯示字型",
        ["For some brands connected through a USB receiver (Logitech, Razer, SteelSeries, HyperX, Corsair and others), Joule asks the same battery question the brand’s own software asks. Only that question, once per reading. It never changes anything on the device."] = "針對透過 USB 接收器連接的部分品牌（Logitech、Razer、SteelSeries、HyperX、Corsair 等），Joule 會發送與原廠軟體相同的電量查詢指令。每次讀取僅查詢這項資訊，絕不會更動裝置的任何設定。",
        ["Found, but can’t read yet"] = "已偵測到，但尚無法讀取",
        ["Full"] = "完整",
        ["G HUB, Synapse, iCUE… Some devices only report their battery when that software asks."] = "G HUB、Synapse、iCUE… 部分裝置僅在原廠軟體主動查詢時才會回報電量。",
        ["General"] = "一般",
        ["Get started"] = "開始使用",
        ["Green"] = "綠色",
        ["HID device"] = "HID 裝置",
        ["Handle color"] = "拉柄顏色",
        ["Hide others"] = "隱藏其他裝置",
        ["How it reads the battery"] = "電量讀取原理",
        ["I found these devices"] = "已找到以下裝置",
        ["I haven’t found any device yet"] = "尚未找到任何裝置",
        ["Icon next to the clock"] = "系統時鐘旁的圖示",
        ["Idle devices usually send no data. During the countdown:"] = "閒置中的裝置通常不會傳送任何資料。倒數計時期間請嘗試：",
        ["If it still doesn’t show up"] = "如果裝置仍然沒有出現",
        ["If something looks off"] = "如果顯示狀態異常",
        ["If the brand’s software shows the battery, enter the value. It helps find the number in the data."] = "若原廠軟體有顯示目前電量，請輸入該數值，這能幫助我們從資料中精準定位電量欄位。",
        ["In the same place as notifications, once per device"] = "顯示於系統通知區域，每個裝置僅提醒一次",
        ["In this version:"] = "本版本更新內容：",
        ["Indigo"] = "靛藍色",
        ["Installer and updates"] = "安裝程式與更新",
        ["Is yours here? If not, you can send it anyway."] = "您的裝置在清單中嗎？如果沒有，您依然可以將資料回報給我們。",
        ["It may just be turned off. First of all:"] = "裝置可能只是尚未開啟電源。請先確認：",
        ["It sent data while listening. Great for us to study"] = "裝置在監聽期間有傳送資料，這對我們的分析非常有幫助",
        ["It stayed quiet. If it’s yours, listen again while using it"] = "裝置在期間內沒有傳送任何訊號。若這是您的裝置，請重新監聽並同時操作它",
        ["It’s the last saved reading, not a current one. Click Refresh to read again."] = "這是上次儲存的電量紀錄，並非即時數值。點擊「重新整理」即可重新讀取。",
        ["Joule (default)"] = "Joule（預設）",
        ["Joule doesn’t know that model yet. Send its details: it takes about two minutes and helps the next version read it."] = "Joule 尚未收錄此型號。回報裝置資訊只需約兩分鐘，即可協助我們在下一版本加入支援。",
        ["Joule just updated"] = "Joule 已完成更新",
        ["Joule listens to your devices for 30 seconds. You check everything before sending."] = "Joule 將監聽您的裝置 30 秒。送出前您可以完整檢視所有收集到的內容。",
        ["Joule needs permission to read this device’s battery. Click to open the panel."] = "Joule 需要權限才能讀取此裝置的電量。點擊以開啟面板。",
        ["Joule records the data your devices send for 30 seconds, to learn how to read their battery. You review the file before sending."] = "Joule 將記錄您的裝置在 30 秒內傳送的資料，以學習如何讀取其電量。送出前您可以完整檢視檔案內容。",
        ["Keep the brand’s software open"] = "請保持原廠控制軟體開啟",
        ["Keep the devices on and "] = "請保持裝置開啟並",
        ["Keep the devices on and connected"] = "請保持所有裝置開啟並維持連線狀態",
        ["Keep them all on and connected"] = "請保持所有裝置開啟並維持連線狀態",
        ["Language"] = "語言",
        ["Left"] = "左側",
        ["Light gray"] = "淺灰色",
        ["Listen again"] = "重新監聽",
        ["Listen only"] = "僅限被動監聽",
        ["Listening… use your devices"] = "正在監聽… 請操作您的裝置",
        ["Log and reading cache"] = "紀錄檔與讀取快取",
        ["Logitech receivers"] = "Logitech 接收器",
        ["Logitech, SteelSeries, HyperX and Corsair headsets"] = "Logitech、SteelSeries、HyperX 與 Corsair 耳機",
        ["Look at the corners of the screen: Joule opened everything for you to see."] = "請留意螢幕角落：Joule 已為您展開所有介面元素供您瀏覽。",
        ["Low"] = "低",
        ["Low battery"] = "低電量",
        ["Low battery threshold"] = "低電量警示門檻",
        ["MT760 dongle not present"] = "未偵測到 MT760 接收器",
        ["Mail app"] = "郵件應用程式",
        ["Many devices send nothing while idle. While the timer runs:"] = "許多裝置在閒置時不會傳送任何訊號。計時期間請嘗試：",
        ["Meanwhile, it kept an eye on everything:"] = "在此期間，Joule 持續為您守護裝置狀態：",
        ["Medium"] = "中",
        ["Missing one?"] = "漏掉某個裝置了嗎？",
        ["Model tables"] = "型號對照表",
        ["Move the mouse and scroll the wheel"] = "移動滑鼠並滾動滾輪",
        ["My device didn’t show up"] = "我的裝置沒有顯示",
        ["Names come from the device itself and may not match the box. If yours isn’t listed, continue: the file includes all the data."] = "顯示名稱讀取自裝置硬體本身，可能與外包裝標示不同。若清單中未看到您的裝置，仍可直接繼續：產生的檔案已包含所有偵測到的資料。",
        ["Needs permission to read the battery"] = "需要讀取電量的權限",
        ["Needs “Transparency effects” turned on in Windows"] = "需要在 Windows 中開啟「透明效果」",
        ["Neutral"] = "中性色",
        ["Next"] = "下一步",
        ["No GitHub account?"] = "沒有 GitHub 帳號？",
        ["No battery data."] = "無電量資料。",
        ["No battery path through this receiver: the keyboard only answers a command nobody has documented."] = "無法透過此接收器讀取電量：該鍵盤僅回應尚未公開通訊協定的指令。",
        ["No battery path through this receiver: the keyboard only answers after a command, and the app sends no commands."] = "無法透過此接收器讀取電量：該鍵盤需接收特定指令才會回傳，而目前程式設定為不發送指令。",
        ["No battery through the dongle (receiver firmware 0004); over Bluetooth, Windows reports it."] = "透過接收器（韌體版本 0004）無法取得電量；改用藍牙連線時，Windows 即可顯示電量。",
        ["No battery through the dongle; the reading comes over Bluetooth, in the list above."] = "無法透過接收器讀取電量；目前的電量數值來自藍牙連線（如上方清單所示）。",
        ["No data right now."] = "目前無資料。",
        ["No device connected"] = "未連接任何裝置",
        ["No device has sent data yet"] = "尚無任何裝置傳送資料",
        ["No device with battery"] = "沒有具備電池的裝置",
        ["No path through the dongle: XInput falsely reports \"wired\". Over Bluetooth, Windows reports it."] = "無法透過接收器讀取：XInput 誤判為「有線連接」。改用藍牙連線時，Windows 即可顯示電量。",
        ["No question is sent to devices. Brands that depend on a question show no battery."] = "不向裝置發送任何查詢指令。需要主動查詢的品牌將不會顯示電量。",
        ["No reading yet"] = "尚無讀取紀錄",
        ["Not now"] = "稍後再說",
        ["Not supported yet"] = "尚未支援",
        ["Notifications"] = "通知",
        ["Off"] = "關閉",
        ["On GitHub the report is public, and anyone with the same device can follow it."] = "在 GitHub 上回報為公開內容，擁有相同裝置的使用者都能追蹤進度。",
        ["On GitHub the report is public, and anyone with the same device can follow it. By email, only we see it."] = "在 GitHub 上回報為公開內容，擁有相同裝置的使用者都能追蹤進度；透過電子郵件則僅有開發團隊看得到。",
        ["On the widget"] = "在邊緣小工具上",
        ["One more step in the browser"] = "請在瀏覽器完成最後一步",
        ["Only in the installed app"] = "僅限已安裝版本使用",
        ["Only the Joule team sees it. The reply comes by email."] = "僅有 Joule 開發團隊看得到，後續將透過電子郵件回覆您。",
        ["Only when the battery is read, and on low battery"] = "僅在讀取電量及低電量警示時",
        ["Only when you ask"] = "僅在手動要求時",
        ["Open Windows color settings"] = "開啟 Windows 色彩設定",
        ["Open data folder"] = "開啟資料夾",
        ["Open panel"] = "開啟面板",
        ["Open source and the projects Joule relies on"] = "開放原始碼與 Joule 使用的第三方專案",
        ["Open source, AGPL-3.0 license"] = "開放原始碼，採用 AGPL-3.0 授權條款",
        ["Open the file in Notepad"] = "在記事本中開啟檔案",
        ["Open the page again"] = "重新開啟網頁",
        ["Opens the file installed with the app"] = "開啟隨程式一同安裝的本機檔案",
        ["Orange"] = "橘色",
        ["Others"] = "其他裝置",
        ["Phones, speakers and other Bluetooth devices that aren’t peripherals"] = "手機、喇叭及其他非電腦周邊的藍牙裝置",
        ["Pink"] = "粉紅色",
        ["Play sound"] = "播放音效",
        ["Plug in the dongle or connect over Bluetooth. Saved values come back when the device reconnects."] = "請插上 USB 接收器或透過藍牙連線。裝置重新連線後，先前儲存的電量數值將會恢復顯示。",
        ["Plus 1 it found but can’t read yet. It’s under “Show others” at the bottom of the panel."] = "另外偵測到 1 個尚無法讀取的裝置，位於面板底部的「顯示其他裝置」中。",
        ["Preparing…"] = "準備中…",
        ["Press keys and controller buttons"] = "按下鍵盤按鍵或控制器按鈕",
        ["Protocol references"] = "通訊協定參考來源",
        ["Public report. Anyone with the same device can follow it. Needs an account."] = "公開回報。擁有相同裝置的使用者都能追蹤進度（需登入 GitHub 帳號）。",
        ["Rapoo software closed"] = "Rapoo 官方軟體已關閉",
        ["Razer Nari headset"] = "Razer Nari 耳機",
        ["Razer keyboards"] = "Razer 鍵盤",
        ["Razer mice"] = "Razer 滑鼠",
        ["Read the full licenses"] = "閱讀完整授權條款",
        ["Reading"] = "讀取中",
        ["Reading…"] = "讀取中…",
        ["Reading… takes up to 3 s"] = "讀取中… 最多需要 3 秒",
        ["Receiving data from 1 device"] = "正在接收 1 個裝置的資料",
        ["Red"] = "紅色",
        ["Refresh"] = "重新整理",
        ["Refresh devices on demand"] = "手動重新整理裝置",
        ["Refresh now"] = "立即重新整理",
        ["Refreshing devices on demand"] = "正在手動重新整理裝置",
        ["Remove this device"] = "移除此裝置",
        ["Removed before sending"] = "送出前已自動移除",
        ["Removed from the file"] = "已從檔案中移除的隱私資訊",
        ["Reopen now"] = "立即重新啟動",
        ["Replay the introduction"] = "重新觀看功能介紹",
        ["Review the submission"] = "檢視回報內容",
        ["Right"] = "右側",
        ["Right-click the icon, choose Exit, and open Joule again. It breaks nothing and doesn’t touch your devices."] = "在系統匣圖示上按右鍵，選擇「結束」後再重新開啟 Joule。此操作不會影響系統或更動您的任何裝置。",
        ["Search again"] = "重新搜尋",
        ["Send by email"] = "透過電子郵件寄送",
        ["Send it by email"] = "透過電子郵件寄送",
        ["Send its details and we’ll try to teach Joule to read it."] = "請將裝置詳細資訊寄給我們，我們會嘗試讓 Joule 支援讀取此裝置。",
        ["Send my device"] = "回報我的裝置",
        ["Send via"] = "傳送方式",
        ["Send via GitHub"] = "透過 GitHub 回報",
        ["Serial number"] = "序號",
        ["Settings"] = "設定",
        ["Show in folder"] = "在資料夾中顯示",
        ["Show others"] = "顯示其他裝置",
        ["Show widget"] = "顯示邊緣小工具",
        ["Side"] = "顯示位置",
        ["Sign in to your GitHub account, if it asks."] = "若系統提示，請登入您的 GitHub 帳號。",
        ["Skip"] = "略過",
        ["Solid"] = "純色不透明",
        ["Some devices get asked a question"] = "部分裝置需主動發送查詢",
        ["Start listening"] = "開始監聽",
        ["Start with Windows"] = "隨 Windows 開機自動啟動",
        ["SteelSeries mice"] = "SteelSeries 滑鼠",
        ["Submit a device"] = "回報裝置資訊",
        ["Support Joule"] = "贊助支持 Joule",
        ["Supported"] = "已支援",
        ["System"] = "跟隨系統",
        ["Takes effect when Joule opens again."] = "將於下次重新開啟 Joule 時生效。",
        ["Teal"] = "藍綠色",
        ["The GitHub report page opened with the title and description filled in."] = "已在瀏覽器開啟 GitHub 回報頁面，並自動填好標題與說明內容。",
        ["The Windows and Joule versions"] = "Windows 與 Joule 的版本資訊",
        ["The app can’t read this device’s battery yet."] = "此應用程式目前尚無法讀取該裝置的電量。",
        ["The app’s foundation, installed with it"] = "程式執行基礎架構（隨軟體一併安裝）",
        ["The email still needs sending"] = "別忘了在郵件程式中按下傳送",
        ["The file includes:"] = "檔案包含以下內容：",
        ["The last value stays saved in the panel."] = "最後一次讀取的數值會保留在面板中。",
        ["The names are the ones each device gives Windows, so they don’t always match the box."] = "顯示名稱為各裝置向 Windows 註冊的名稱，因此不一定與外包裝完全相同。",
        ["The one with the yellow ring. Click it to open the panel. If it’s not there, look under the ^ arrow on the taskbar."] = "帶有黃色圓環的圖示。點擊即可開啟面板；若未看到，請點開工作列右側的「^」隱藏圖示箭頭。",
        ["The panel"] = "主面板",
        ["The welcome screens, showing the panel and the widget"] = "歡迎導覽畫面，為您介紹主面板與邊緣小工具",
        ["This is a beta version"] = "此為 Beta 測試版本",
        ["This is what Joule can already read on this computer."] = "以下是 Joule 目前已能在此電腦上讀取的裝置。",
        ["This one already works, no need to send it"] = "此裝置已可正常讀取，無需重複回報",
        ["Tint opacity"] = "著色不透明度",
        ["Tinted glass"] = "染色毛玻璃",
        ["Tinted glass works even with “Transparency effects” off; System needs them."] = "即使關閉 Windows「透明效果」，「染色毛玻璃」仍可正常運作；「跟隨系統」則需開啟透明效果。",
        ["To show the battery, Joule needs to send this device a question. This brand hasn’t been tested with Joule yet."] = "若要顯示電量，Joule 需要向此裝置發送查詢指令。此品牌尚未在 Joule 上完成測試。",
        ["Turn on and connect"] = "開啟電源並連線",
        ["USB receiver"] = "USB 接收器",
        ["USB receiver plugged in, or Bluetooth paired and connected."] = "已插上 USB 接收器，或已完成藍牙配對並連線。",
        ["USB receiver plugged in, or Bluetooth paired and connected. Then click Search again."] = "請插上 USB 接收器或完成藍牙配對並連線，然後點擊「重新搜尋」。",
        ["Update ready"] = "更新已就緒",
        ["Use the brand’s software? Keep it open"] = "有安裝原廠控制軟體？請保持開啟",
        ["Use the device now"] = "請立即操作該裝置",
        ["Use the devices now"] = "請立即操作這些裝置",
        ["User name"] = "使用者名稱",
        ["Usually it’s just a thin strip. Hover to open it like this; drag to move it."] = "平時它只是一條細邊條。將滑鼠游標移過去即可展開，按住拖曳可移動位置。",
        ["View the code on GitHub"] = "在 GitHub 上檢視原始碼",
        ["Violet"] = "紫羅蘭色",
        ["Warn on low battery"] = "低電量時發出警告",
        ["What I found"] = "偵測結果",
        ["What’s behind the panel shows blurred"] = "面板背後的畫面將呈現模糊效果",
        ["What’s new"] = "最新消息",
        ["When Joule opens, when the computer starts, and with the Refresh button, the one highlighted in the panel. It never keeps asking nonstop."] = "僅在開啟 Joule、電腦開機以及點擊面板中的「重新整理」按鈕時進行讀取，絕不會在背景無止盡地輪詢。",
        ["Where it lives"] = "檔案位置",
        ["Which devices don’t show up?"] = "哪些裝置不會顯示在清單中？",
        ["White"] = "白色",
        ["Widget on the screen edge"] = "螢幕邊緣小工具",
        ["Windows"] = "Windows",
        ["Windows already stores the battery of Bluetooth devices. Joule only reads that number."] = "Windows 系統本身已記錄藍牙裝置的電量，Joule 僅負責讀取該數值。",
        ["Windows didn’t say when it read it"] = "Windows 未提供電量讀取時間",
        ["Windows theme"] = "Windows 佈景主題",
        ["Wired"] = "有線連接",
        ["Wired keyboard, no battery."] = "有線鍵盤，無內建電池。",
        ["With blur you can lower the tint a lot without the text behind getting in the way."] = "開啟背景模糊後，您可以大幅降低著色不透明度，同時不會受後方文字干擾。",
        ["Without blur the glass only darkens the background. If it gets hard to read, raise the tint."] = "若不開啟模糊，毛玻璃僅會調暗背景。如果文字變得難以辨識，請提高著色不透明度。",
        ["Without opening each brand’s software."] = "無需逐一開啟各品牌的原廠控制軟體。",
        ["XInput doesn’t report the level when wired"] = "有線連接模式下 XInput 不會回報電量",
        ["Xbox Controller"] = "Xbox 控制器",
        ["Yellow"] = "黃色",
        ["You have the latest"] = "目前已是最新版本",
        ["Your user name"] = "您的 Windows 使用者名稱",
        ["an idle mouse doesn’t transmit; move it and refresh"] = "滑鼠閒置時不會傳送訊號；請移動滑鼠後再重新整理",
        ["asleep or off; move the device and refresh"] = "裝置休眠或已關機；請喚醒或開啟裝置後再重新整理",
        ["charging"] = "充電中",
        ["charging; the dongle is idle, so this is the cable"] = "充電中；接收器處於閒置狀態，目前為有線連接",
        ["charging; the headset doesn’t report its level on the charger"] = "充電中；耳機在充電座上時不會回報電量數值",
        ["charging; when wired the 2.4 GHz dongle doesn’t transmit"] = "充電中；使用有線連接時 2.4 GHz 接收器不會傳送訊號",
        ["collection 0xFF05 not found"] = "找不到 0xFF05 HID 集合",
        ["connected"] = "已連線",
        ["controller not present"] = "未偵測到控制器",
        ["couldn’t find the headset’s battery channel"] = "找不到此耳機的電量讀取通道",
        ["couldn’t find this device’s battery channel"] = "找不到此裝置的電量讀取通道",
        ["couldn’t find this headset’s battery channel"] = "找不到此耳機的電量讀取通道",
        ["couldn’t find this mouse’s battery channel"] = "找不到此滑鼠的電量讀取通道",
        ["couldn’t open collection 0x000A to listen"] = "無法開啟 0x000A 集合進行監聽",
        ["couldn’t open collection 0xFF00 to listen"] = "無法開啟 0xFF00 集合進行監聽",
        ["couldn’t open collection 0xFF05 to listen"] = "無法開啟 0xFF05 集合進行監聽",
        ["device tracked"] = "個已追蹤裝置",
        ["devices tracked"] = "個已追蹤裝置",
        ["didn’t answer; move the device and refresh"] = "無回應；請移動或操作裝置後再重新整理",
        ["didn’t answer; turn the device on and refresh"] = "無回應；請開啟裝置電源後再重新整理",
        ["didn’t answer; turn the headset on and refresh"] = "無回應；請開啟耳機電源後再重新整理",
        ["disconnected; Windows didn’t say when it read it"] = "已中斷連線；Windows 未提供上次讀取時間",
        ["disconnected; last known value"] = "已中斷連線；顯示最後已知電量",
        ["dongle collection 0x000A not found"] = "找不到接收器的 0x000A 集合",
        ["estimated from voltage"] = "依據電池電壓估算",
        ["fully charged"] = "已充滿電",
        ["headset off or far from the receiver; turn it on and refresh"] = "耳機已關機或超出接收器範圍；請開啟並靠近後再重新整理",
        ["just disconnected"] = "剛剛中斷連線",
        ["live"] = "即時",
        ["low battery"] = "低電量",
        ["low-battery warning"] = "次低電量警告",
        ["low-battery warnings"] = "次低電量警告",
        ["no battery report in 3 s (idle mouse?)"] = "3 秒內未收到電量回報（滑鼠是否處於閒置狀態？）",
        ["no device answered; move the device and refresh"] = "沒有裝置回應；請移動裝置後再重新整理",
        ["no device answered; turn the device on and refresh"] = "沒有裝置回應；請開啟裝置電源後再重新整理",
        ["no provider for this VID:PID"] = "尚未支援此 VID:PID 裝置識別碼",
        ["no valid report in 2 s"] = "2 秒內未收到有效的電量回報",
        ["now"] = "剛剛",
        ["off or far from the base; turn it on and refresh"] = "已關機或遠離底座；請開啟電源後再重新整理",
        ["older Logitech device (HID++ 1.0), not supported yet"] = "較舊款的 Logitech 裝置（HID++ 1.0），目前尚未支援",
        ["optional"] = "選填",
        ["over Bluetooth the controller doesn’t report battery; plug in the cable"] = "透過藍牙連線時此控制器不會回報電量；請改用傳輸線連接",
        ["passive listening off; this mouse only answers the maker’s software"] = "已關閉被動監聽；此滑鼠僅回應原廠軟體的查詢",
        ["previous reading still running"] = "上一次的讀取作業仍在進行中",
        ["range"] = "約略區間",
        ["reading…"] = "讀取中…",
        ["reply too short"] = "回傳資料過短",
        ["seconds"] = "秒",
        ["sent data"] = "已傳送資料",
        ["sent nothing"] = "無傳送資料",
        ["short reply"] = "簡短回傳",
        ["the battery channel didn’t open"] = "無法開啟電池通訊通道",
        ["the device didn’t report its level"] = "裝置未回報電量數值",
        ["the device doesn’t report battery over HID++"] = "此裝置未透過 HID++ 協定回報電量",
        ["the device sent an out-of-range value"] = "裝置傳送了超出合理範圍的數值",
        ["the dongle presents itself as a wired controller; XInput doesn’t report the real battery"] = "接收器將裝置模擬為有線控制器；XInput 無法讀取真實電量",
        ["the headset didn’t report its battery"] = "耳機未回報電量",
        ["the mouse didn’t answer; it may be asleep, move it and refresh"] = "滑鼠無回應；可能已進入休眠，請移動滑鼠後再重新整理",
        ["the mouse didn’t answer; move it and refresh"] = "滑鼠無回應；請移動滑鼠後再重新整理",
        ["the mouse didn’t report its battery"] = "滑鼠未回報電量",
        ["the mouse didn’t report its level"] = "滑鼠未回報電量數值",
        ["the receiver didn’t answer"] = "接收器無回應",
        ["the receiver says the mouse is off"] = "接收器回報滑鼠目前已關機",
        ["the value arrives when the Rapoo software queries the mouse (every ~90 s)"] = "當 Rapoo 官方軟體向滑鼠查詢電量時（約每 90 秒一次）才會更新數值",
        ["updates by itself"] = "自動更新",
        ["wired"] = "有線連接",
        ["“Transparency effects” are off in Windows, and System depends on them: using Solid."] = "Windows 的「透明效果」目前已關閉，而「跟隨系統」外觀依賴此功能，因此已自動切換為「純色不透明」。",

        // 「最新消息」畫面 (Core/Changes.cs)
        ["In English too"] = "支援多國語言介面",
        ["Joule follows the Windows language. To change it, go to Settings."] = "Joule 會自動跟隨 Windows 顯示語言。若需手動切換，請前往「設定」。",
        ["Updates from GitHub"] = "來自 GitHub 的官方更新",
        ["New versions come straight from Joule’s official page."] = "新版本皆直接從 Joule 官方專案頁面發布與取得。",
        ["Summary after updating"] = "更新後使用摘要",
        ["What Joule has done for you, counted only on this PC."] = "統計 Joule 在這台電腦上為您提供的電量守護紀錄。",
        ["Obrigado to everyone who came from Instagram and everywhere else. In a few days you sent dozens of reports, captures and the first code and translation contributions. This version was made with you."] = "感謝從 Instagram 與世界各地前來支持的朋友。短短幾天內我們收到了數十份回報、封包擷取紀錄，以及首批程式碼與翻譯貢獻。這個版本是由大家共同完成的。",
        ["Opening the panel reads again when the last reading is over an hour old."] = "當距離上次讀取已超過一小時，開啟主面板時會自動重新讀取最新電量。",

        // 贊助視窗隨機句子 (Ui/SupportWindow.xaml.cs)
        ["a dead mouse mid-match"] = "對戰打到一半滑鼠突然沒電",
        ["a silent headset mid-meeting"] = "開會開到一半耳機突然沒聲",
        ["a dead controller in the final round"] = "決勝局時手把突然斷電",
        ["a flat keyboard right before a deadline"] = "趕死線前夕鍵盤剛好沒電",
        ["a dead headset mid-class"] = "上課上到一半耳機沒電",
        ["a frozen mouse right at the clutch"] = "殘局關鍵時刻滑鼠突然卡死",
        ["a coffee helps keep it that way"] = "請我喝杯咖啡能讓這個專案持續運作下去",
        ["a coffee helps test more peripherals"] = "請我喝杯咖啡能幫助測試更多款周邊裝置",
        ["a coffee helps pay for the Claude that writes the code"] = "請我喝杯咖啡能幫忙分擔寫程式的 Claude API 費用",
        ["a coffee helps the next version ship"] = "請我喝杯咖啡能讓下一個版本更快推出",
        ["a coffee helps teach Joule more brands"] = "請我喝杯咖啡能讓 Joule 學會支援更多品牌",
        ["a coffee keeps development going"] = "請我喝杯咖啡能為開發工作注入滿滿動力",

        // Fork pedrocirinoo: textos do fork (traduzidos em 2026-12-17).
        [" and "] = " and ", // TODO
        [" and, if there is one, support it with 👍 instead of opening another."] = " and, if there is one, support it with 👍 instead of opening another.", // TODO
        ["A note about Windows Defender"] = "A note about Windows Defender", // TODO
        ["AULA F75 keyboard"] = "AULA F75 keyboard", // TODO
        ["Already in Joule; now someone checked them on their own PC."] = "Already in Joule; now someone checked them on their own PC.", // TODO
        ["Anyone can check it on GitHub. The published version was rebuilt from it and matches the code."] = "Anyone can check it on GitHub. The published version was rebuilt from it and matches the code.", // TODO
        ["Attack Shark mouse"] = "Attack Shark mouse", // TODO
        ["Attack Shark mouse (2.4 GHz receiver)"] = "Attack Shark mouse (2.4 GHz receiver)", // TODO
        ["BlackShark V3 dongle not present"] = "BlackShark V3 dongle not present", // TODO
        ["By email, only the Joule team sees the file. The reply comes when the device makes it into a version."] = "By email, only the Joule team sees the file. The reply comes when the device makes it into a version.", // TODO
        ["Check for updates automatically"] = "Check for updates automatically", // TODO
        ["Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Submit a device” in Settings."] = "Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Submit a device” in Settings.", // TODO
        ["Checks only Joule’s GitHub, when the app starts. When off, only when you ask in About."] = "Checks only Joule’s GitHub, when the app starts. When off, only when you ask in About.", // TODO
        ["Choose your email service. The message opens with the recipient and subject filled in; you only need to attach the file."] = "Choose your email service. The message opens with the recipient and subject filled in; you only need to attach the file.", // TODO
        ["Couldn’t listen to the devices."] = "Couldn’t listen to the devices.", // TODO
        ["Dongle"] = "Dongle", // TODO
        ["Finish in your email"] = "Finish in your email", // TODO
        ["Help Joule learn a device that doesn’t show up"] = "Help Joule learn a device that doesn’t show up", // TODO
        ["Improvements"] = "Improvements", // TODO
        ["Languages"] = "Languages", // TODO
        ["Learn more"] = "Learn more", // TODO
        ["MCHOSE V9 PRO (dongle)"] = "MCHOSE V9 PRO (dongle)", // TODO
        ["MCHOSE V9 PRO (headset)"] = "MCHOSE V9 PRO (headset)", // TODO
        ["No unsupported device showed up in the list."] = "No unsupported device showed up in the list.", // TODO
        ["OK"] = "OK", // TODO
        ["ROG Pelta receiver not present"] = "ROG Pelta receiver not present", // TODO
        ["See similar requests"] = "See similar requests", // TODO
        ["Sign in to your GitHub account, if asked."] = "Sign in to your GitHub account, if asked.", // TODO
        ["Some antivirus programs, including Windows Defender, are flagging Joule as a threat. It’s a false alarm, and we’ve found the cause."] = "Some antivirus programs, including Windows Defender, are flagging Joule as a threat. It’s a false alarm, and we’ve found the cause.", // TODO
        ["The alert hits the launcher that the installer tool (Velopack, open source) creates to open Joule, not the app’s code."] = "The alert hits the launcher that the installer tool (Velopack, open source) creates to open Joule, not the app’s code.", // TODO
        ["The cause"] = "The cause", // TODO
        ["The checked devices sent no data. Use “Listen again” while using them."] = "The checked devices sent no data. Use “Listen again” while using them.", // TODO
        ["The code is open"] = "The code is open", // TODO
        ["Try again"] = "Try again", // TODO
        ["Waiting for data… use your devices"] = "Waiting for data… use your devices", // TODO
        ["We sent the false alarm to Microsoft and the main antivirus vendors. We’re also working on a digital signature, which usually cuts down these alerts."] = "We sent the false alarm to Microsoft and the main antivirus vendors. We’re also working on a digital signature, which usually cuts down these alerts.", // TODO
        ["We’re still testing with many models. Some devices may not show up, or may show “no data”. That’s expected for now, and every test helps get there."] = "We’re still testing with many models. Some devices may not show up, or may show “no data”. That’s expected for now, and every test helps get there.", // TODO
        ["We’ve reported it"] = "We’ve reported it", // TODO
        ["XInput reports a disconnected battery"] = "XInput reports a disconnected battery", // TODO
        ["Xbox 360 Controller"] = "Xbox 360 Controller", // TODO
        ["Xbox Wireless Adapter"] = "Xbox Wireless Adapter", // TODO
        ["Xbox Wireless Controller"] = "Xbox Wireless Controller", // TODO
        ["Your device may already have an open request."] = "Your device may already have an open request.", // TODO
        ["alkaline"] = "alkaline", // TODO
        ["battery layout could not be verified"] = "battery layout could not be verified", // TODO
        ["battery level is out of range"] = "battery level is out of range", // TODO
        ["capacity missing or out of range"] = "capacity missing or out of range", // TODO
        ["couldn’t find the receiver’s 0xFF00 channel"] = "couldn’t find the receiver’s 0xFF00 channel", // TODO
        ["couldn’t find this revision’s 0xFF02 battery channel"] = "couldn’t find this revision’s 0xFF02 battery channel", // TODO
        ["couldn’t open collection 0xFF14 to listen"] = "couldn’t open collection 0xFF14 to listen", // TODO
        ["critical"] = "critical", // TODO
        ["headset did not respond or queries are disabled"] = "headset did not respond or queries are disabled", // TODO
        ["headset version differs from 0007"] = "headset version differs from 0007", // TODO
        ["invalid AULA reply"] = "invalid AULA reply", // TODO
        ["mouse battery channel unavailable"] = "mouse battery channel unavailable", // TODO
        ["mouse channel FF10/1 could not be identified"] = "mouse channel FF10/1 could not be identified", // TODO
        ["mouse did not respond or queries are disabled. Wake the mouse and refresh"] = "mouse did not respond or queries are disabled. Wake the mouse and refresh", // TODO
        ["over Bluetooth the controller only reports battery while another app (like Steam) is open; plug in the cable"] = "over Bluetooth the controller only reports battery while another app (like Steam) is open; plug in the cable", // TODO
        ["passive listening off"] = "passive listening off", // TODO
        ["requires one Mercury receiver 0005 with channel FF22/1"] = "requires one Mercury receiver 0005 with channel FF22/1", // TODO
        ["the controller only reports battery while another app (like Steam) is open"] = "the controller only reports battery while another app (like Steam) is open", // TODO
        ["the receiver didn’t answer; the request may not be permitted or the keyboard may be asleep"] = "the receiver didn’t answer; the request may not be permitted or the keyboard may be asleep", // TODO
        ["the receiver didn’t answer; the request may not be permitted, the headset may be off, or Armoury Crate may be holding the channel"] = "the receiver didn’t answer; the request may not be permitted, the headset may be off, or Armoury Crate may be holding the channel", // TODO
        ["the value arrives when the headset or Synapse reports battery; switch the headset on"] = "the value arrives when the headset or Synapse reports battery; switch the headset on", // TODO
        ["unknown power state"] = "unknown power state", // TODO
        ["wired; the receiver did not report a trustworthy percentage"] = "wired; the receiver did not report a trustworthy percentage", // TODO
        ["wired; this interface does not report a trustworthy percentage"] = "wired; this interface does not report a trustworthy percentage", // TODO
        ["✓ Copied"] = "✓ Copied", // TODO

        // New texts, still in English. Translate the right-hand side and delete "// TODO".
        ["Devices"] = "裝置",
        ["Each time the controller turns on, it vibrates and blinks. Needs GameSir Nexus installed."] = "每次控制器開機時都會震動並閃爍。需要安裝 GameSir Nexus。",
        ["Joule color"] = "Joule 顏色",
        ["Off in this fork"] = "此分支中已關閉",
        ["Pick a color"] = "選擇顏色",
        ["Pick a color from the screen"] = "從螢幕取色",
        ["Read the GameSir G7 Pro"] = "讀取 GameSir G7 Pro",
        ["Save"] = "儲存",
        ["Save color"] = "儲存顏色",
        ["active"] = "使用中",
        ["controller channel not open yet"] = "控制器通道尚未開啟",
        ["controller did not respond. Move it and refresh"] = "控制器沒有回應。請移動它後重新整理",
        ["inactive"] = "未使用",
        ["switching the receiver to the battery mode; the value shows up on its own"] = "正在將接收器切換到電池模式；數值會自動出現",
    };
}