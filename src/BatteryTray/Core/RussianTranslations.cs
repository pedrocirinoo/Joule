using System.Text.RegularExpressions;

namespace BatteryTray.Core;

/// <summary>
/// Русский каталог поверх английской строки. Такой слой сохраняет совместимость
/// с существующими вызовами L.T и XAML-разметкой Tr, не дублируя сотни мест.
/// Неизвестная новая строка безопасно остаётся английской до перевода.
/// </summary>
internal static partial class RussianTranslations
{
    private static readonly Dictionary<string, string> Exact = new(StringComparer.Ordinal)
    {
        ["About"] = "О программе",
        ["About and licenses"] = "О программе и лицензии",
        ["Advanced"] = "Дополнительно",
        ["Allow"] = "Разрешить",
        ["Always"] = "Всегда",
        ["Appearance"] = "Внешний вид",
        ["Auto-hide"] = "Скрывать автоматически",
        ["Back"] = "Назад",
        ["Blue"] = "Синий",
        ["Blur the background"] = "Размывать фон",
        ["By email"] = "По электронной почте",
        ["Cancel"] = "Отмена",
        ["Can read"] = "Поддерживается",
        ["Check for updates"] = "Проверить обновления",
        ["Checking…"] = "Проверка…",
        ["Close and reopen it"] = "Закройте и откройте снова",
        ["Components"] = "Компоненты",
        ["Connect and disconnect"] = "Подключение и отключение",
        ["Copy address"] = "Копировать адрес",
        ["Custom color"] = "Свой цвет",
        ["Disconnected"] = "Отключено",
        ["Done"] = "Готово",
        ["Drag from here"] = "Перетащите отсюда",
        ["Edge widget"] = "Виджет у края экрана",
        ["Empty"] = "Пусто",
        ["Exit"] = "Выход",
        ["Finish now"] = "Завершить сейчас",
        ["Full"] = "Полный",
        ["General"] = "Общие",
        ["Get started"] = "Начать",
        ["Green"] = "Зелёный",
        ["Handle color"] = "Цвет ручки",
        ["Hide others"] = "Скрыть остальные",
        ["I found these devices"] = "Найдены эти устройства",
        ["I haven’t found any device yet"] = "Устройства пока не найдены",
        ["Indigo"] = "Индиго",
        ["Language"] = "Язык",
        ["Left"] = "Слева",
        ["Light gray"] = "Светло-серый",
        ["Listen again"] = "Слушать снова",
        ["Listen only"] = "Только слушать",
        ["Listening… use your devices"] = "Прослушивание… используйте устройства",
        ["live"] = "в реальном времени",
        ["Low"] = "Низкий",
        ["Low battery threshold"] = "Порог низкого заряда",
        ["Mail app"] = "Почтовое приложение",
        ["Medium"] = "Средний",
        ["Missing one?"] = "Не хватает устройства?",
        ["Model tables"] = "Таблицы моделей",
        ["Needs permission to read the battery"] = "Нужно разрешение на чтение батареи",
        ["Neutral"] = "Нейтральный",
        ["Next"] = "Далее",
        ["No battery data."] = "Нет данных о батарее.",
        ["No data right now."] = "Сейчас нет данных.",
        ["No device connected"] = "Нет подключённых устройств",
        ["No device has sent data yet"] = "Ни одно устройство пока не отправило данные",
        ["No device with battery"] = "Нет устройств с данными о батарее",
        ["No GitHub account?"] = "Нет аккаунта GitHub?",
        ["No question is sent to devices. Brands that depend on a question show no battery."] = "Устройствам ничего не отправляется. Модели, которым нужен запрос, не покажут заряд.",
        ["No reading yet"] = "Показаний пока нет",
        ["Not now"] = "Не сейчас",
        ["Notifications"] = "Уведомления",
        ["Off"] = "Выключено",
        ["On the widget"] = "В виджете",
        ["Only when you ask"] = "Только по запросу",
        ["Open data folder"] = "Открыть папку данных",
        ["Open panel"] = "Открыть панель",
        ["Open the file in Notepad"] = "Открыть файл в Блокноте",
        ["Open Windows color settings"] = "Открыть настройки цвета Windows",
        ["Orange"] = "Оранжевый",
        ["Others"] = "Остальные",
        ["Pink"] = "Розовый",
        ["Play sound"] = "Воспроизводить звук",
        ["Preparing…"] = "Подготовка…",
        ["Protocol references"] = "Источники протоколов",
        ["Read the full licenses"] = "Открыть полный текст лицензий",
        ["Reading"] = "Чтение",
        ["reading…"] = "чтение…",
        ["Red"] = "Красный",
        ["Refresh"] = "Обновить",
        ["Refresh now"] = "Обновить сейчас",
        ["Refresh devices on demand"] = "Обновлять устройства по запросу",
        ["Refreshing devices on demand"] = "Обновление устройств по запросу",
        ["Remove this device"] = "Удалить это устройство",
        ["Reopen now"] = "Перезапустить сейчас",
        ["Replay the introduction"] = "Показать введение снова",
        ["Right"] = "Справа",
        ["Search again"] = "Искать снова",
        ["Send it by email"] = "Отправить по электронной почте",
        ["Send my device"] = "Отправить данные устройства",
        ["Submit a device"] = "Отправить данные устройства", // 2026-11-16: nome novo do botao, mesma traducao do autor para o nome antigo
        ["Send via GitHub"] = "Отправить через GitHub",
        ["Settings"] = "Настройки",
        ["Show in folder"] = "Показать в папке",
        ["Show others"] = "Показать остальные",
        ["Show widget"] = "Показывать виджет",
        ["Side"] = "Сторона",
        ["Skip"] = "Пропустить",
        ["Solid"] = "Сплошной",
        ["Start listening"] = "Начать прослушивание",
        ["Start with Windows"] = "Запускать вместе с Windows",
        ["Support Joule"] = "Поддержать Joule",
        ["System"] = "Системный",
        ["Teal"] = "Бирюзовый",
        ["The panel"] = "Панель",
        ["Tint opacity"] = "Непрозрачность тонировки",
        ["Tinted glass"] = "Тонированное стекло",
        ["Update ready"] = "Обновление готово",
        ["Use the device now"] = "Используйте устройство сейчас",
        ["View the code on GitHub"] = "Посмотреть код на GitHub",
        ["Violet"] = "Фиолетовый",
        ["Warn on low battery"] = "Предупреждать о низком заряде",
        ["What I found"] = "Что найдено",
        ["What’s new"] = "Что нового",
        ["Where it lives"] = "Где находится",
        ["White"] = "Белый",
        ["Windows"] = "Windows",
        ["Windows theme"] = "Тема Windows",
        ["wired"] = "по кабелю",
        ["Yellow"] = "Жёлтый",

        ["A device is missing? Send its details"] = "Не хватает устройства? Отправьте его данные",
        ["A device that doesn’t show up"] = "Устройство, которого нет в списке",
        ["A number with a little clock"] = "Значение с маленькими часами",
        ["Add another device"] = "Добавить ещё устройство",
        ["Almost everything is fixed like this:"] = "Почти всё исправляется так:",
        ["By email, only we see it. We’ll reply there when the device makes it into a version."] = "Письмо увидим только мы. Ответим, когда поддержка устройства войдёт в новую версию.",
        ["Carefully, so it never gets in your devices’ way."] = "Аккуратно, чтобы не мешать работе устройств.",
        ["Change the headset volume"] = "Измените громкость гарнитуры",
        ["Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Send my device” in Settings."] = "Откройте «Показать остальные» внизу панели: там находятся обнаруженные, но пока не поддерживаемые устройства. Если его нет и там, выберите «Отправить данные устройства» в настройках.",
        ["Check what’s included"] = "Проверьте содержимое",
        ["Choose where you use email. It opens with the address and subject filled in; you only need to attach the file."] = "Выберите почтовую программу. Адрес и тема будут заполнены — останется прикрепить файл.",
        ["Display"] = "Отображение",
        ["Done. The file includes:"] = "Готово. В файл входят:",
        ["Drag to any edge, on any screen"] = "Перетащите к любому краю любого экрана",
        ["For some brands connected through a USB receiver (Logitech, Razer, SteelSeries, HyperX, Corsair and others), Joule asks the same battery question the brand’s own software asks. Only that question, once per reading. It never changes anything on the device."] = "Некоторым устройствам с USB-ресивером Joule отправляет тот же запрос батареи, что и фирменная программа. Только этот запрос, один раз за чтение; настройки устройства не меняются.",
        ["Found, but can’t read yet"] = "Найдено, но пока не поддерживается",
        ["G HUB, Synapse, iCUE… Some devices only report their battery when that software asks."] = "G HUB, Synapse, iCUE… Некоторые устройства сообщают заряд только по запросу фирменной программы.",
        ["How it reads the battery"] = "Как читается заряд",
        ["Icon next to the clock"] = "Значок рядом с часами",
        ["If it still doesn’t show up"] = "Если устройство всё ещё не появилось",
        ["If something looks off"] = "Если что-то выглядит неправильно",
        ["In this version:"] = "В этой версии:",
        ["Is yours here? If not, you can send it anyway."] = "Ваше устройство здесь? Если нет, его данные всё равно можно отправить.",
        ["Joule doesn’t know that model yet. Send its details: it takes about two minutes and helps the next version read it."] = "Joule пока не знает эту модель. Отправка данных займёт около двух минут и поможет добавить поддержку.",
        ["Joule just updated"] = "Joule только что обновился",
        ["Joule listens to your devices for 30 seconds. You check everything before sending."] = "Joule слушает устройства 30 секунд. Перед отправкой вы сможете всё проверить.",
        ["Keep them all on and connected"] = "Оставьте все устройства включёнными и подключёнными",
        ["Log and reading cache"] = "Журнал и кэш показаний",
        ["Look at the corners of the screen: Joule opened everything for you to see."] = "Посмотрите на углы экрана: Joule открыл все элементы интерфейса для знакомства.",
        ["Many devices send nothing while idle. While the timer runs:"] = "Многие устройства ничего не передают в покое. Пока идёт таймер:",
        ["Meanwhile, it kept an eye on everything:"] = "Тем временем приложение следило за устройствами:",
        ["Move the mouse and scroll the wheel"] = "Подвигайте мышью и прокрутите колесо",
        ["My device didn’t show up"] = "Моё устройство не появилось",
        ["One more step in the browser"] = "Ещё один шаг в браузере",
        ["Open source and the projects Joule relies on"] = "Открытый исходный код и проекты, используемые Joule",
        ["Open source, AGPL-3.0 license"] = "Открытый исходный код, лицензия AGPL-3.0",
        ["Opens the file installed with the app"] = "Открывает файл, установленный вместе с приложением",
        ["Press keys and controller buttons"] = "Нажимайте клавиши и кнопки контроллера",
        ["Removed before sending"] = "Удаляется перед отправкой",
        ["seconds"] = "секунд",
        ["Send its details and we’ll try to teach Joule to read it."] = "Отправьте данные, и мы постараемся научить Joule читать устройство.",
        ["Some devices get asked a question"] = "Некоторым устройствам отправляется запрос",
        ["The email still needs sending"] = "Письмо ещё нужно отправить",
        ["The names are the ones each device gives Windows, so they don’t always match the box."] = "Имена получены от Windows и могут не совпадать с надписью на коробке.",
        ["The one with the yellow ring. Click it to open the panel. If it’s not there, look under the ^ arrow on the taskbar."] = "Значок с жёлтым кольцом. Нажмите его для открытия панели; если значка нет, откройте стрелку ^ на панели задач.",
        ["The welcome screens, showing the panel and the widget"] = "Вводные экраны с панелью и виджетом",
        ["This is a beta version"] = "Это бета-версия",
        ["Turn on and connect"] = "Включите и подключите",
        ["updates by itself"] = "обновляется автоматически",
        ["USB receiver plugged in, or Bluetooth paired and connected. Then click Search again."] = "Подключите USB-ресивер либо сопрягите и подключите Bluetooth, затем нажмите «Искать снова».",
        ["Use the brand’s software? Keep it open"] = "Используете фирменную программу? Оставьте её открытой",
        ["Usually it’s just a thin strip. Hover to open it like this; drag to move it."] = "Обычно это тонкая полоска. Наведите курсор, чтобы раскрыть её; перетаскивайте для перемещения.",
        ["We opened a new report on Joule’s GitHub, with the title and text already filled in."] = "Открыта новая заявка в GitHub Joule с уже заполненными заголовком и текстом.",
        ["We’re still testing with many models. Some devices may not show up, or may show “no data”. That’s expected for now, and every test helps get there."] = "Поддержка многих моделей ещё проверяется. Некоторые устройства могут не появиться или показать «нет данных» — пока это ожидаемо, и каждая проверка помогает.",
        ["When Joule opens, when the computer starts, and with the Refresh button, the one highlighted in the panel. It never keeps asking nonstop."] = "При запуске Joule и компьютера, а также по кнопке «Обновить». Непрерывных запросов нет.",
        ["Which devices don’t show up?"] = "Какие устройства не появились?",
        ["Widget on the screen edge"] = "Виджет у края экрана",
        ["Without opening each brand’s software."] = "Без запуска программы каждого производителя.",

        ["All your devices, each with its battery."] = "Все ваши устройства и заряд каждого из них.",
        ["Battery for your wireless mouse, headset, controller and keyboard, all in one place."] = "Заряд беспроводной мыши, гарнитуры, геймпада и клавиатуры в одном месте.",
        ["Below this, the row turns to the alert color"] = "Ниже этого значения строка станет предупреждающего цвета",
        ["Connected · no battery data"] = "Подключено · нет данных о батарее",
        ["Connected · Reading…"] = "Подключено · чтение…",
        ["Counted only on this PC. Nothing is sent."] = "Считается только на этом компьютере. Ничего не отправляется.",
        ["Device and battery when it connects or disconnects"] = "Устройство и заряд при подключении или отключении",
        ["Devices are plugged in, but none reported a battery. See each one’s reason below."] = "Устройства подключены, но ни одно не сообщило заряд. Причины указаны ниже.",
        ["Drag the widget to any edge, on any screen"] = "Перетащите виджет к любому краю любого экрана",
        ["In the same place as notifications, once per device"] = "Там же, где остальные уведомления, один раз для каждого устройства",
        ["It may just be turned off. First of all:"] = "Возможно, устройство просто выключено. Сначала:",
        ["It’s the last saved reading, not a current one. Click Refresh to read again."] = "Это последнее сохранённое значение, а не текущее. Нажмите «Обновить».",
        ["Joule (default)"] = "Joule (по умолчанию)",
        ["Joule needs permission to read this device’s battery. Click to open the panel."] = "Joule нужно разрешение на чтение батареи этого устройства. Нажмите, чтобы открыть панель.",
        ["Needs “Transparency effects” turned on in Windows"] = "Нужно включить «Эффекты прозрачности» в Windows",
        ["Only when the battery is read, and on low battery"] = "Только при чтении батареи и низком заряде",
        ["Plug in the dongle or connect over Bluetooth. Saved values come back when the device reconnects."] = "Подключите ресивер или Bluetooth. Сохранённые значения вернутся после подключения устройства.",
        ["Right-click the icon, choose Exit, and open Joule again. It breaks nothing and doesn’t touch your devices."] = "Нажмите значок правой кнопкой, выберите «Выход» и снова откройте Joule. Это не затронет устройства.",
        ["Takes effect when Joule opens again."] = "Применится после перезапуска Joule.",
        ["The app can’t read this device’s battery yet."] = "Приложение пока не умеет читать батарею этого устройства.",
        ["The last value stays saved in the panel."] = "Последнее значение останется сохранённым в панели.",
        ["This is what Joule can already read on this computer."] = "Эти устройства Joule уже умеет читать на этом компьютере.",
        ["USB receiver plugged in, or Bluetooth paired and connected."] = "USB-ресивер подключён либо Bluetooth сопряжён и подключён.",
        ["What’s behind the panel shows blurred"] = "Содержимое за панелью будет размыто",
        ["Windows already stores the battery of Bluetooth devices. Joule only reads that number."] = "Windows уже хранит заряд Bluetooth-устройств. Joule только читает это значение.",

        ["Adapter"] = "Адаптер",
        ["Dongle"] = "Ресивер",
        ["Wired"] = "По кабелю",
        ["asleep or off; move the device and refresh"] = "устройство спит или выключено; разбудите его и обновите",
        ["battery level is out of range"] = "уровень заряда вне допустимого диапазона",
        ["cable connected; the device reports an unreliable 100% while wired"] = "подключён кабель; в этом режиме устройство сообщает недостоверные 100%",
        ["charging"] = "заряжается",
        ["connected, but Windows did not publish DEVPKEY_Bluetooth_Battery"] = "подключено, но Windows не опубликовала DEVPKEY_Bluetooth_Battery",
        ["controller not present"] = "контроллер не подключён",
        ["disconnected; last known value"] = "отключено; последнее известное значение",
        ["disconnected; Windows didn’t say when it read it"] = "отключено; Windows не сообщила время чтения",
        ["fully charged"] = "заряжено полностью",
        ["HID device"] = "HID-устройство",
        ["invalid AULA reply"] = "некорректный ответ AULA",
        ["just disconnected"] = "только что отключено",
        ["low battery"] = "низкий заряд",
        ["no provider for this VID:PID"] = "нет провайдера для этого VID:PID",
        ["now"] = "сейчас",
        ["previous reading still running"] = "предыдущее чтение ещё выполняется",
        ["range"] = "диапазон",
        ["Reading… takes up to 3 s"] = "Чтение… занимает до 3 с",
        ["reply too short"] = "слишком короткий ответ",
        ["short reply"] = "короткий ответ",
        ["the battery channel didn’t open"] = "не удалось открыть канал батареи",
        ["the device didn’t report its level"] = "устройство не сообщило уровень заряда",
        ["the device sent an out-of-range value"] = "устройство прислало значение вне диапазона",
        ["the mouse didn’t answer; it may be asleep, move it and refresh"] = "мышь не ответила; возможно, она спит — пошевелите её и обновите",
        ["the mouse didn’t report its battery"] = "мышь не сообщила заряд",
        ["the receiver didn’t answer"] = "ресивер не ответил",
        ["the receiver didn’t answer; the request may not be permitted or the keyboard may be asleep"] = "ресивер не ответил; запрос может быть не разрешён или клавиатура спит",
        ["unknown power state"] = "неизвестное состояние питания",
        ["Windows didn’t say when it read it"] = "Windows не сообщила время чтения",
        ["wired; battery reading on this interface has not been confirmed"] = "подключено по кабелю; этот интерфейс не сообщает достоверный процент",
        ["wired; this interface does not report a trustworthy percentage"] = "подключено по кабелю; этот интерфейс не сообщает достоверный процент",
        ["wired; the receiver did not report a trustworthy percentage"] = "подключено по кабелю; ресивер не сообщил достоверный процент",
        ["XInput doesn’t report the level when wired"] = "XInput не сообщает уровень при подключении кабелем",

        // Fork pedrocirinoo: textos do fork (traduzidos em 2026-12-17).
        [" and "] = " and ", // TODO
        [" and, if there is one, support it with 👍 instead of opening another."] = " and, if there is one, support it with 👍 instead of opening another.", // TODO
        ["1 time you knew before a device died."] = "1 time you knew before a device died.", // TODO
        ["8BitDo Ultimate 2C (idle dongle)"] = "8BitDo Ultimate 2C (idle dongle)", // TODO
        ["A note about Windows Defender"] = "A note about Windows Defender", // TODO
        ["AULA F75 keyboard"] = "AULA F75 keyboard", // TODO
        ["Already in Joule; now someone checked them on their own PC."] = "Already in Joule; now someone checked them on their own PC.", // TODO
        ["Anyone can check it on GitHub. The published version was rebuilt from it and matches the code."] = "Anyone can check it on GitHub. The published version was rebuilt from it and matches the code.", // TODO
        ["Attach this file, or drag from here"] = "Attach this file, or drag from here", // TODO
        ["Attack Shark mouse"] = "Attack Shark mouse", // TODO
        ["Attack Shark mouse (2.4 GHz receiver)"] = "Attack Shark mouse (2.4 GHz receiver)", // TODO
        ["Attack Shark mouse (wired)"] = "Attack Shark mouse (wired)", // TODO
        ["Attack Shark, ATK, Keychron and other brands"] = "Attack Shark, ATK, Keychron and other brands", // TODO
        ["Battery %"] = "Battery %", // TODO
        ["BlackShark V3 dongle not present"] = "BlackShark V3 dongle not present", // TODO
        ["Bluetooth address"] = "Bluetooth address", // TODO
        ["Brand and model, as on the box"] = "Brand and model, as on the box", // TODO
        ["By email, only the Joule team sees the file. The reply comes when the device makes it into a version."] = "By email, only the Joule team sees the file. The reply comes when the device makes it into a version.", // TODO
        ["Check for updates automatically"] = "Check for updates automatically", // TODO
        ["Check the device Joule should learn to read."] = "Check the device Joule should learn to read.", // TODO
        ["Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Submit a device” in Settings."] = "Check “Show others” at the bottom of the panel: that’s where devices Joule found but can’t read yet go. If it’s not there either, use “Submit a device” in Settings.", // TODO
        ["Checks only Joule’s GitHub, when the app starts. When off, only when you ask in About."] = "Checks only Joule’s GitHub, when the app starts. When off, only when you ask in About.", // TODO
        ["Choose your email service. The message opens with the recipient and subject filled in; you only need to attach the file."] = "Choose your email service. The message opens with the recipient and subject filled in; you only need to attach the file.", // TODO
        ["Click the green button to publish the report."] = "Click the green button to publish the report.", // TODO
        ["Computer name"] = "Computer name", // TODO
        ["Continue"] = "Continue", // TODO
        ["Continue without a device"] = "Continue without a device", // TODO
        ["Corsair (wireless)"] = "Corsair (wireless)", // TODO
        ["Corsair Slipstream receiver"] = "Corsair Slipstream receiver", // TODO
        ["Couldn’t check for updates. Details in the log."] = "Couldn’t check for updates. Details in the log.", // TODO
        ["Couldn’t listen to the devices."] = "Couldn’t listen to the devices.", // TODO
        ["Device that doesn’t show up"] = "Device that doesn’t show up", // TODO
        ["Devices found"] = "Devices found", // TODO
        ["Didn’t work; try again"] = "Didn’t work; try again", // TODO
        ["Don’t type passwords while listening."] = "Don’t type passwords while listening.", // TODO
        ["Drag the file below into the description box."] = "Drag the file below into the description box.", // TODO
        ["Email"] = "Email", // TODO
        ["End listening"] = "End listening", // TODO
        ["Finish in the browser"] = "Finish in the browser", // TODO
        ["Finish in your email"] = "Finish in your email", // TODO
        ["Font for the Joule name"] = "Font for the Joule name", // TODO
        ["Help Joule learn a device that doesn’t show up"] = "Help Joule learn a device that doesn’t show up", // TODO
        ["Idle devices usually send no data. During the countdown:"] = "Idle devices usually send no data. During the countdown:", // TODO
        ["If the brand’s software shows the battery, enter the value. It helps find the number in the data."] = "If the brand’s software shows the battery, enter the value. It helps find the number in the data.", // TODO
        ["Improvements"] = "Improvements", // TODO
        ["Installer and updates"] = "Installer and updates", // TODO
        ["Joule records the data your devices send for 30 seconds, to learn how to read their battery. You review the file before sending."] = "Joule records the data your devices send for 30 seconds, to learn how to read their battery. You review the file before sending.", // TODO
        ["Keep the brand’s software open"] = "Keep the brand’s software open", // TODO
        ["Keep the devices on and connected"] = "Keep the devices on and connected", // TODO
        ["Languages"] = "Languages", // TODO
        ["Learn more"] = "Learn more", // TODO
        ["Logitech receivers"] = "Logitech receivers", // TODO
        ["Logitech, SteelSeries, HyperX and Corsair headsets"] = "Logitech, SteelSeries, HyperX and Corsair headsets", // TODO
        ["Low battery"] = "Low battery", // TODO
        ["MCHOSE V9 PRO (dongle)"] = "MCHOSE V9 PRO (dongle)", // TODO
        ["MCHOSE V9 PRO (headset)"] = "MCHOSE V9 PRO (headset)", // TODO
        ["MT760 dongle not present"] = "MT760 dongle not present", // TODO
        ["Names come from the device itself and may not match the box. If yours isn’t listed, continue: the file includes all the data."] = "Names come from the device itself and may not match the box. If yours isn’t listed, continue: the file includes all the data.", // TODO
        ["No battery path through this receiver: the keyboard only answers a command nobody has documented."] = "No battery path through this receiver: the keyboard only answers a command nobody has documented.", // TODO
        ["No battery path through this receiver: the keyboard only answers after a command, and the app sends no commands."] = "No battery path through this receiver: the keyboard only answers after a command, and the app sends no commands.", // TODO
        ["No battery through the dongle (receiver firmware 0004); over Bluetooth, Windows reports it."] = "No battery through the dongle (receiver firmware 0004); over Bluetooth, Windows reports it.", // TODO
        ["No battery through the dongle; the reading comes over Bluetooth, in the list above."] = "No battery through the dongle; the reading comes over Bluetooth, in the list above.", // TODO
        ["No path through the dongle: XInput falsely reports \"wired\". Over Bluetooth, Windows reports it."] = "No path through the dongle: XInput falsely reports \"wired\". Over Bluetooth, Windows reports it.", // TODO
        ["No unsupported device showed up in the list."] = "No unsupported device showed up in the list.", // TODO
        ["Not supported yet"] = "Not supported yet", // TODO
        ["OK"] = "OK", // TODO
        ["Only in the installed app"] = "Only in the installed app", // TODO
        ["Only the Joule team sees it. The reply comes by email."] = "Only the Joule team sees it. The reply comes by email.", // TODO
        ["Open the page again"] = "Open the page again", // TODO
        ["Phones, speakers and other Bluetooth devices that aren’t peripherals"] = "Phones, speakers and other Bluetooth devices that aren’t peripherals", // TODO
        ["Plus 1 it found but can’t read yet. It’s under “Show others” at the bottom of the panel."] = "Plus 1 it found but can’t read yet. It’s under “Show others” at the bottom of the panel.", // TODO
        ["Public report. Anyone with the same device can follow it. Needs an account."] = "Public report. Anyone with the same device can follow it. Needs an account.", // TODO
        ["ROG Pelta receiver not present"] = "ROG Pelta receiver not present", // TODO
        ["Rapoo software closed"] = "Rapoo software closed", // TODO
        ["Razer Nari headset"] = "Razer Nari headset", // TODO
        ["Razer keyboards"] = "Razer keyboards", // TODO
        ["Razer mice"] = "Razer mice", // TODO
        ["Reading…"] = "Reading…", // TODO
        ["Receiving data from 1 device"] = "Receiving data from 1 device", // TODO
        ["Removed from the file"] = "Removed from the file", // TODO
        ["Review the submission"] = "Review the submission", // TODO
        ["See similar requests"] = "See similar requests", // TODO
        ["Send by email"] = "Send by email", // TODO
        ["Send via"] = "Send via", // TODO
        ["Serial number"] = "Serial number", // TODO
        ["Sign in to your GitHub account, if asked."] = "Sign in to your GitHub account, if asked.", // TODO
        ["Some antivirus programs, including Windows Defender, are flagging Joule as a threat. It’s a false alarm, and we’ve found the cause."] = "Some antivirus programs, including Windows Defender, are flagging Joule as a threat. It’s a false alarm, and we’ve found the cause.", // TODO
        ["SteelSeries mice"] = "SteelSeries mice", // TODO
        ["Supported"] = "Supported", // TODO
        ["The GitHub report page opened with the title and description filled in."] = "The GitHub report page opened with the title and description filled in.", // TODO
        ["The Windows and Joule versions"] = "The Windows and Joule versions", // TODO
        ["The alert hits the launcher that the installer tool (Velopack, open source) creates to open Joule, not the app’s code."] = "The alert hits the launcher that the installer tool (Velopack, open source) creates to open Joule, not the app’s code.", // TODO
        ["The app’s foundation, installed with it"] = "The app’s foundation, installed with it", // TODO
        ["The cause"] = "The cause", // TODO
        ["The checked devices sent no data. Use “Listen again” while using them."] = "The checked devices sent no data. Use “Listen again” while using them.", // TODO
        ["The code is open"] = "The code is open", // TODO
        ["The file includes:"] = "The file includes:", // TODO
        ["Tinted glass works even with “Transparency effects” off; System needs them."] = "Tinted glass works even with “Transparency effects” off; System needs them.", // TODO
        ["To show the battery, Joule needs to send this device a question. This brand hasn’t been tested with Joule yet."] = "To show the battery, Joule needs to send this device a question. This brand hasn’t been tested with Joule yet.", // TODO
        ["Try again"] = "Try again", // TODO
        ["Use the devices now"] = "Use the devices now", // TODO
        ["User name"] = "User name", // TODO
        ["Waiting for data… use your devices"] = "Waiting for data… use your devices", // TODO
        ["We sent the false alarm to Microsoft and the main antivirus vendors. We’re also working on a digital signature, which usually cuts down these alerts."] = "We sent the false alarm to Microsoft and the main antivirus vendors. We’re also working on a digital signature, which usually cuts down these alerts.", // TODO
        ["We’ve reported it"] = "We’ve reported it", // TODO
        ["Wired keyboard, no battery."] = "Wired keyboard, no battery.", // TODO
        ["With blur you can lower the tint a lot without the text behind getting in the way."] = "With blur you can lower the tint a lot without the text behind getting in the way.", // TODO
        ["Without blur the glass only darkens the background. If it gets hard to read, raise the tint."] = "Without blur the glass only darkens the background. If it gets hard to read, raise the tint.", // TODO
        ["XInput reports a disconnected battery"] = "XInput reports a disconnected battery", // TODO
        ["Xbox 360 Controller"] = "Xbox 360 Controller", // TODO
        ["Xbox Controller"] = "Xbox Controller", // TODO
        ["Xbox Wireless Adapter"] = "Xbox Wireless Adapter", // TODO
        ["Xbox Wireless Controller"] = "Xbox Wireless Controller", // TODO
        ["You have the latest"] = "You have the latest", // TODO
        ["Your device may already have an open request."] = "Your device may already have an open request.", // TODO
        ["alkaline"] = "alkaline", // TODO
        ["an idle mouse doesn’t transmit; move it and refresh"] = "an idle mouse doesn’t transmit; move it and refresh", // TODO
        ["battery layout could not be verified"] = "battery layout could not be verified", // TODO
        ["capacity missing or out of range"] = "capacity missing or out of range", // TODO
        ["charging; the dongle is idle, so this is the cable"] = "charging; the dongle is idle, so this is the cable", // TODO
        ["charging; the headset doesn’t report its level on the charger"] = "charging; the headset doesn’t report its level on the charger", // TODO
        ["charging; when wired the 2.4 GHz dongle doesn’t transmit"] = "charging; when wired the 2.4 GHz dongle doesn’t transmit", // TODO
        ["collection 0xFF05 not found"] = "collection 0xFF05 not found", // TODO
        ["couldn’t find the headset’s battery channel"] = "couldn’t find the headset’s battery channel", // TODO
        ["couldn’t find the receiver’s 0xFF00 channel"] = "couldn’t find the receiver’s 0xFF00 channel", // TODO
        ["couldn’t find this device’s battery channel"] = "couldn’t find this device’s battery channel", // TODO
        ["couldn’t find this headset’s battery channel"] = "couldn’t find this headset’s battery channel", // TODO
        ["couldn’t find this mouse’s battery channel"] = "couldn’t find this mouse’s battery channel", // TODO
        ["couldn’t find this revision’s 0xFF02 battery channel"] = "couldn’t find this revision’s 0xFF02 battery channel", // TODO
        ["couldn’t open collection 0x000A to listen"] = "couldn’t open collection 0x000A to listen", // TODO
        ["couldn’t open collection 0xFF00 to listen"] = "couldn’t open collection 0xFF00 to listen", // TODO
        ["couldn’t open collection 0xFF05 to listen"] = "couldn’t open collection 0xFF05 to listen", // TODO
        ["couldn’t open collection 0xFF14 to listen"] = "couldn’t open collection 0xFF14 to listen", // TODO
        ["critical"] = "critical", // TODO
        ["didn’t answer; move the device and refresh"] = "didn’t answer; move the device and refresh", // TODO
        ["didn’t answer; turn the device on and refresh"] = "didn’t answer; turn the device on and refresh", // TODO
        ["didn’t answer; turn the headset on and refresh"] = "didn’t answer; turn the headset on and refresh", // TODO
        ["dongle collection 0x000A not found"] = "dongle collection 0x000A not found", // TODO
        ["estimated from voltage"] = "estimated from voltage", // TODO
        ["headset did not respond or queries are disabled"] = "headset did not respond or queries are disabled", // TODO
        ["headset off or far from the receiver; turn it on and refresh"] = "headset off or far from the receiver; turn it on and refresh", // TODO
        ["headset version differs from 0007"] = "headset version differs from 0007", // TODO
        ["mouse battery channel unavailable"] = "mouse battery channel unavailable", // TODO
        ["mouse channel FF10/1 could not be identified"] = "mouse channel FF10/1 could not be identified", // TODO
        ["mouse did not respond or queries are disabled. Wake the mouse and refresh"] = "mouse did not respond or queries are disabled. Wake the mouse and refresh", // TODO
        ["no battery report in 3 s (idle mouse?)"] = "no battery report in 3 s (idle mouse?)", // TODO
        ["no device answered; move the device and refresh"] = "no device answered; move the device and refresh", // TODO
        ["no device answered; turn the device on and refresh"] = "no device answered; turn the device on and refresh", // TODO
        ["no valid report in 2 s"] = "no valid report in 2 s", // TODO
        ["off or far from the base; turn it on and refresh"] = "off or far from the base; turn it on and refresh", // TODO
        ["older Logitech device (HID++ 1.0), not supported yet"] = "older Logitech device (HID++ 1.0), not supported yet", // TODO
        ["optional"] = "optional", // TODO
        ["over Bluetooth the controller only reports battery while another app (like Steam) is open; plug in the cable"] = "over Bluetooth the controller only reports battery while another app (like Steam) is open; plug in the cable", // TODO
        ["passive listening off"] = "passive listening off", // TODO
        ["passive listening off; this mouse only answers the maker’s software"] = "passive listening off; this mouse only answers the maker’s software", // TODO
        ["requires one Mercury receiver 0005 with channel FF22/1"] = "requires one Mercury receiver 0005 with channel FF22/1", // TODO
        ["sent data"] = "sent data", // TODO
        ["sent nothing"] = "sent nothing", // TODO
        ["the controller only reports battery while another app (like Steam) is open"] = "the controller only reports battery while another app (like Steam) is open", // TODO
        ["the device doesn’t report battery over HID++"] = "the device doesn’t report battery over HID++", // TODO
        ["the dongle presents itself as a wired controller; XInput doesn’t report the real battery"] = "the dongle presents itself as a wired controller; XInput doesn’t report the real battery", // TODO
        ["the headset didn’t report its battery"] = "the headset didn’t report its battery", // TODO
        ["the mouse didn’t answer; move it and refresh"] = "the mouse didn’t answer; move it and refresh", // TODO
        ["the mouse didn’t report its level"] = "the mouse didn’t report its level", // TODO
        ["the receiver didn’t answer; the request may not be permitted, the headset may be off, or Armoury Crate may be holding the channel"] = "the receiver didn’t answer; the request may not be permitted, the headset may be off, or Armoury Crate may be holding the channel", // TODO
        ["the receiver says the mouse is off"] = "the receiver says the mouse is off", // TODO
        ["the value arrives when the Rapoo software queries the mouse (every ~90 s)"] = "the value arrives when the Rapoo software queries the mouse (every ~90 s)", // TODO
        ["the value arrives when the headset or Synapse reports battery; switch the headset on"] = "the value arrives when the headset or Synapse reports battery; switch the headset on", // TODO
        ["“Transparency effects” are off in Windows, and System depends on them: using Solid."] = "“Transparency effects” are off in Windows, and System depends on them: using Solid.", // TODO
        ["✓ Copied"] = "✓ Copied", // TODO

        // New texts, still in English. Translate the right-hand side and delete "// TODO".
        ["Devices"] = "Устройства",
        ["Each time the controller turns on, it vibrates and blinks. Needs GameSir Nexus installed."] = "При каждом включении геймпад вибрирует и мигает. Нужен установленный GameSir Nexus.",
        ["Joule color"] = "Цвет Joule",
        ["Off in this fork"] = "Отключено в этом форке",
        ["Pick a color"] = "Выбрать цвет",
        ["Pick a color from the screen"] = "Взять цвет с экрана",
        ["Read the GameSir G7 Pro"] = "Читать GameSir G7 Pro",
        ["Save"] = "Сохранить",
        ["Save color"] = "Сохранить цвет",
        ["active"] = "активно",
        ["controller channel not open yet"] = "канал геймпада ещё не открыт",
        ["controller did not respond. Move it and refresh"] = "геймпад не ответил. Пошевелите его и обновите",
        ["inactive"] = "неактивно",
        ["switching the receiver to the battery mode; the value shows up on its own"] = "приёмник переключается в режим батареи; значение появится само",
    };

    public static string Translate(string english)
    {
        if (Exact.TryGetValue(english, out string? translated)) return translated;

        var match = MinutesAgo().Match(english);
        if (match.Success) return $"{match.Groups[1].Value} мин назад";
        match = HoursAgo().Match(english);
        if (match.Success) return $"{match.Groups[1].Value} ч назад";
        match = DaysAgo().Match(english);
        if (match.Success) return $"{match.Groups[1].Value} дн. назад";
        match = LastReading().Match(english);
        if (match.Success) return $"Последнее чтение в {match.Groups[1].Value}";
        match = Below().Match(english);
        if (match.Success) return $"ниже {match.Groups[1].Value}%";
        match = NoDataDetail().Match(english);
        if (match.Success) return $"Сейчас нет данных: {Translate(match.Groups[1].Value)}";
        match = ErrorDetail().Match(english);
        if (match.Success) return $"Ошибка чтения: {Translate(match.Groups[1].Value)}";

        return english;
    }

    [GeneratedRegex(@"^(\d+) min ago$")]
    private static partial Regex MinutesAgo();
    [GeneratedRegex(@"^(\d+) h ago$")]
    private static partial Regex HoursAgo();
    [GeneratedRegex(@"^(\d+) d ago$")]
    private static partial Regex DaysAgo();
    [GeneratedRegex(@"^Last reading at (.+)$")]
    private static partial Regex LastReading();
    [GeneratedRegex(@"^below (\d+)%$", RegexOptions.IgnoreCase)]
    private static partial Regex Below();
    [GeneratedRegex(@"^no data right now: (.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex NoDataDetail();
    [GeneratedRegex(@"^error reading: (.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex ErrorDetail();
}
