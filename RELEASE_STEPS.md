# RELEASE STEPS - Assignment 14-15 (что сделать руками в Unity)

Код уже в ветке `release/sprint`. Ниже - только то, что делается мышкой в Unity.

## 0. Плагин рекламы (1 раз)
1. Переключись на Unity: Package Manager сам скачает **Google Mobile Ads 11.7.0** (из manifest.json). Подожди.
2. Console: 0 красных ошибок. (Если `GoogleMobileAds` не найден -> Window > Package Manager > обнови.)
3. **Assets > Google Mobile Ads > Settings** -> Android App ID: `ca-app-pub-3940256099942544~3347511713`
   (тестовый App ID Google; iOS: `ca-app-pub-3940256099942544~1458002511`).

## 1. Шрифт с казахскими буквами
1. Assets/Fonts -> правый клик по **NotoSans-Black.ttf** -> Create > TextMeshPro > **Font Asset > SDF**.
2. Выдели **LilitaOne SDF** -> Inspector -> **Fallback Font Assets** -> `+` -> перетащи **NotoSans-Black SDF**.
   Теперь все тексты: латиница LilitaOne, кириллица и ә ғ қ ң ө ұ ү һ і - Noto.

## 2. MainMenu: кнопки языка и privacy
1. Скопируй кнопку QUIT (Ctrl+D) -> назови `LanguageButton`, текст `ҚАЗ`.
   Add Component **LanguageButton** -> Label = её текст. Button On Click -> LanguageButton.Next.
2. Ещё копия -> `PrivacyButton`, текст `PRIVACY`. On Click -> объект с **MenuButtons** -> OpenPrivacyPolicy.
3. Play: жми язык - меню на ҚАЗ / РУС / ENG. Нигде нет квадратиков □.

## 3. Экран смерти (+1 life) в Level1, потом префаб
1. Canvas -> правый клик -> UI > Panel -> `DeathPanel` (тёмный, на весь экран).
2. Внутри: Text `YOU FELL!`, Button `+1 life (ad)`, Button `Restart`.
3. На Canvas: Add Component **DeathScreen**: Panel = DeathPanel, Life Button = кнопка +1, Health = Hero.
4. Кнопки: +1 -> DeathScreen.OnLifeButton, Restart -> DeathScreen.OnRestart.
5. Hero -> Health -> **Death Screen** = этот Canvas (DeathScreen).
6. Перетащи DeathPanel в Prefabs, поставь в Level2 и Level3, повтори шаги 3-5 там.
7. Play: упади -> панель. +1 -> тестовая реклама -> досмотри -> жизнь. Закрой рано -> жизни нет.

## 4. Player Settings (Edit > Project Settings > Player > Android)
| Поле | Значение |
|---|---|
| Company Name | Qoyan Studio |
| Product Name | Bunny Parkour |
| Override Default Package Name ✓ | com.qoyanstudio.bunnyparkour |
| Version | 1.0.0 |
| Bundle Version Code | 1 (каждая новая загрузка +1) |
| Minimum API Level | 24 или выше (сейчас 26 - ок) |
| Target API Level | Automatic (highest installed) / 36 |
| Scripting Backend | **IL2CPP** |
| Target Architectures | **ARM64** ✓ (ARMv7 можно снять) |
| Icon | docs/store/icon_512.png -> перетащи в Assets/Art, поставь в Default Icon |

## 5. Keystore (НЕ в папке проекта!)
Publishing Settings -> Keystore Manager -> Create New -> **In Dedicated Location** ->
`C:\Users\Nurda\Documents\keys\bunnyparkour.keystore`. Пароль + Alias `bunny`, Validity 50.
Custom Keystore ✓. Копия на Google Drive + флешка. В git его нет (.gitignore).

## 6. Сборки
- **AAB** (для стора): Build Profiles > Android > Development Build OFF, Build App Bundle ✓ -> `Builds/BunnyParkour-1.0.0.aab`
- **APK** (тест): Build App Bundle OFF -> `Builds/BunnyParkour-1.0.0.apk` -> на свой телефон и телефон друга.

## 7. Profiler до/после пула (Part B)
1. Открой Level3, Window > Analysis > Profiler (Ctrl+7), Play.
2. Hedgehog -> **Use Pool OFF**. Стой перед ежом 30 с. CPU Usage > Hierarchy > сортировка по **GC Alloc** ->
   найди Hedgehog.Update -> скриншот (есть KB).
3. **Use Pool ON** -> то же -> скриншот (0 B). (Лучше на телефоне: Development Build + Autoconnect Profiler.)

## 8. Proof для Canvas
- Видео экрана: баннер в меню, межстраничная после уровня (3+ мин игры), rewarded на экране смерти.
- Ссылка privacy: https://zhanserk.github.io/BunnyParkour/privacy.html
  (GitHub > Settings > Pages > Deploy from branch > release/sprint, folder /docs).
- 4 скриншота игры 16:9 -> `docs/screenshots/1.png..4.png` -> открой `docs/store.html` в Chrome -> Ctrl+P -> Save as PDF.
- Игра на kk/ru/en (скрин или видео).
- Видео 2-3 мин на английском: игра на телефоне + script map (SCRIPT_MAP.md, раздел Release).
