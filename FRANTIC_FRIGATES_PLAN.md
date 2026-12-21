# План соответствия оригиналу Frantic Frigates

Документ составлен строго по оригинальной **Frantic Frigates** (Berzerk Studio, 2011) и референсам из `Assets/Core/Reference/`, без выдуманных фич.

**Легенда статусов:**
- ✅ **Есть** — реализовано и соответствует оригиналу
- 🟡 **Частично** — база есть, но есть расхождение по логике/поведению/настройке
- ❌ **Нет** — отсутствует в проекте
- 🎨 **Арт / UI** — логика готова, не хватает спрайтов, префабов или привязки UI в сцене

---

## A. Управление и камера

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| A1 | Движение корабля за курсором мыши (красный крестик `X`) | ✅ | В `MoveSystem.cs` добавлено следование за курсором мыши в `DirectMoveState`, плюс защита `Time.timeScale <= 0f` / `isTempDisabled` и сброс `mouseTrackingActive` + обновление `lastMousePos` в `TempDisable` (при паузе/магазине `X` не прыгает). | Проверить тактильно скорость в живом забеге на ПК и таче. |
| A2 | Пунктирная линия от корабля к `X` + маркер `X` | ✅ | `Assets/Core/GamePlay/Features/View/Scripts/PlayerDirectionLine.cs` + `DirectionDashedLine.shader` + `endOfLine`. | Проверить визуальное сходство с референсом (`msedge_k61Er8ynOG.png`, `msedge_UUKBPWVjQf.png`). |
| A3 | Ограничение движения границами арены | ✅ | `Assets/Core/GamePlay/Features/Field/Scipts/GameBounds.cs` и `bounds.ClosestPoint(...)` в `DirectMoveState`. | — |
| A4 | Камера следует за игроком и отъезжает к боссу / при смерти | ✅ | `DirectCameraMovement`, `JoysticCameraMovement`, `BossSpawnAndArriveState`, `DeadState` (zoom-out при смерти). | — |
| A5 | Открытие/закрытие магазина клавишей `Space` | ✅ | Добавлено в `IsMenuTogglePressed()` (`GameStateMachine.cs`) с защитой от `TMP_InputField` и сбросом UI-фокуса (`EventSystem.current.SetSelectedGameObject(null)`) в `GameStateMachine` и `MenuState`, чтобы `Space` не нажимал повторно последнюю кнопку. | — |
| A6 | Визуальный курсор `X` вместо системного курсора в меню/игре | ✅ | Добавлен `Assets/Core/GamePlay/Features/Inputs/Scripts/FranticCursor.cs` — процедурный красный курсор `X` (32×32, авто-пропуск на мобильных, возврат системного курсора при выключении). | При желании позже заменить на рисованный PNG-спрайт под стиль арт-прохода. |

---

## B. Боевая система и стрельба

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| B1 | Автострельба по ближайшему видимому врагу (или сундуку) | ✅ | `Assets/Core/GamePlay/Features/Buttle/Shoot/Scripts/PlayerShootingSystem.cs` (приоритет: босс → ближайший живой враг → золотой сундук; опрос каждые `0.05s` вместо `2s`). | — |
| B2 | Упреждение по движущимся целям | ✅ | `PredictEnemyPosition(...)` в `PlayerShootingSystem.cs`. | — |
| B3 | Снаряды летят дугой (эффект навесной пушки) | ✅ | `BallMovement.cs` + `PlayerBallsSpawner.cs`. | — |
| B4 | Эскалация залпов по уровню оружия (1→8 ур.) | ✅ | `PlayerCanonLevelsSystem.cs` + `Design.txt` (от 1 малого ядра до 3 больших + 2 средних). | Проверить баланс урона вживую. |
| B5 | Перезарядка / скорострельность от стата `Fire Rate` | ✅ | `ShipUpgradeSystem.cs` (`FireRateUpgradeApplier`: `(level - 1) * 0.2f`). | — |
| B6 | Урон по игроку, хит-стоп, шейк и красная вспышка экрана | ✅ | `PlayerHealth.cs` (slow-mo hit-stop) + `PlayerDamageRedScreenEffect.cs` + `CameraShake`. | — |
| B7 | Временная неуязвимость (i-frames) после получения урона | ✅ | В `PlayerHealth.cs` добавлены i-frames (`0.85s`) с миганием `SpriteRenderer` и восстановлением альфы. | Проверить ощущения длительности в Play Mode. |

---

## C. Враги, волны и сундуки

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| C1 | Акулы (самый частый враг, плавают и дропают золото) | ✅ | `Enemy Shark.prefab` (`20 HP`, лут `6`) + `EnemySharkMovement.cs` с авто-деспавном за экраном (`1.5s` / `18s`). | — |
| C2 | Вражеские пиратские корабли (обычные и усиленные) | ✅ | `Enemy.prefab` (`35 HP`, лут `10`), `Enemy Medium.prefab` (`65 HP`, лут `18`). | Проверить визуальное различие и баланс скорости/HP. |
| C3 | Нарастание сложности волн по мере приближения босса | ✅ | `DifficultySystem.cs` + `EnemySpawner.cs` (акулы `1.8s`, враг `2.8s`, медиум `4.5s`; общий лимит живых врагов растёт с циклом: `10 + (loop - 1) * 5` до `30`, per-type кап также растёт на NG+). | — |
| C4 | Зачистка обычных врагов перед появлением босса | ✅ | `EnemyClearingBeforeBossState.cs` ждёт `enemyCollection.Count == 0`. | — |
| C5 | Плавающие золотые сундуки (можно расстрелять за крупный лут) | ✅ | `GoldChest.prefab` + `GoldChestSpawnSystem.cs` (`10%` старт, `+5%` за секунду без спавна). | — |
| C6 | Индикатор-стрелка за экраном на золотой сундук | ✅ | `GoldChestNavigationUI.cs` (аналог пузыря с сундуком из `msedge_mzTVDN6rbq.png`). | 🎨 Подтянуть спрайт пузыря с сундуком под стиль референса (при желании). |
| C7 | Бывшие боссы как обычные усиленные враги на Loop 2+ | ✅ | Создан `Enemy Boss1 Mini.prefab` (на базе `Enemy Medium`, спрайт `Boss 1`, `180 HP`, `40` лут, веер 5 выстрелов) и подключён в `DifficultySystem` (`Scripts`) через `EnemySpawner` с `minLoop = 2`. | — |

---

## D. Боссы и бесконечный цикл (New Game+)

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| D1 | Индикатор приближения босса (`Boss Arrival`) | ✅ | `BossTimerTracker.cs` переведён на **таймер** (`45s` старт, `×0.85` за цикл, мин. `20s`, паузится в меню/модалках и во время боя с боссом). | — |
| D2 | Сценка прибытия босса с наездом камеры | ✅ | `BossSpawnAndArriveState.cs`. | — |
| D3 | 3 босса с фазами: Корабль → Подлодка с кольцами → Призрак | ✅ | `Boss 1.prefab` (`600 HP`, лут `75`), `Boss 2.prefab` (`1100 HP`, лут `125`), `Boss 3.prefab` (`1200 HP`). | — |
| D4 | Секретная финальная фаза (воскрешение `Boss 3` → bullet-hell `Boss 3.1`) | ✅ | `Boss 3.prefab` вызывает `Event.BossFakeOutEnding` в `SpawnBossOnDead.cs`, `Boss 3.1.prefab` (`900 HP`, лут `250`), добавлено NG+ масштабирование HP для `Boss 3.1` (`1 + 0.25 * (CurrentLoop - 1)`), `BossMilestoneBanner` подключён в `GamePlay.unity`. | — |
| D5 | Бесконечные циклы (NG+) с ускорением боссов и усилением врагов | ✅ | `BossSpawner` + `SpawnBossOnDead` (`+25%` HP всех боссов, включая `Boss 3.1`), `BossTimerTracker` (`×0.85` киллов за цикл, мин. `15`), `EnemySpawner` (быстрее спавн и `+20%` HP врагов через `ApplyMaxHealthMultiplier`). | — |
| D6 | Экран/сообщение при прохождении круга: «AWESOME ! You did it ! Endless waves…» | ✅ | `BossMilestoneBanner.cs` на Loop 1 открывает **блокирующую модалку** с паузой и кнопкой `Ok` (`Space`/`Enter`/`Esc`, точный текст из `msedge_VRZ6tGA8vZ.png`); на Loop 2+ и фейк-концовке `Boss 3` — неблокирующий баннер. | — |
| D7 | Надпись «New Stock in Shop !!!» после убийства босса | ✅ | `WinBossBattleState.cs` открывает ровно 1 новый ряд магазина **5×4** за каждого босса (`Start → row 1`, `B1 → row 2`, `B2 → row 3`, `B3 → row 4`, `clamp 0..3`); `ShopNewStockNotification` привязан в `GamePlay.unity`. | — |

---

## E. Лут, экономика и здоровье

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| E1 | Выпадение монет/золота из врагов и сундуков | ✅ | `CoinDropOnDeath`, `CoinDropSource`, `CoinDropConfig`, префабы `Coin Silver`, `Coin Gold`, `Gold Bar` (`CoinsDebug` выключен). | — |
| E2 | Магнит монет (радиус и сила от стата `Magnet`) | ✅ | `CoinMagnet.cs` + `MagnetUpgradeApplier` (`Radius = 4 + (lvl-1)*2`, `force = 2.5 + (lvl-1)*3`). | — |
| E3 | Увеличение ценности лута от стата `Loot` | ✅ | `LootingUpgradeApplier` (`extraCoins = lvl - 1`, `lootMultiplier = 1 + 0.25 * (lvl - 1)`). | — |
| E4 | Лечилки (сердечки/якоря), падающие с врагов | ✅ | `Heal.cs` + `DropPoolableWithChanceOnDeath.cs` + `MovingInUiHeart.cs`. | — |
| E5 | Здоровье: 3 якоря на старте, +1 за каждый апгрейд корабля | ✅ | В `GamePlay.unity` выставлено `maxHealth: 3`, 9 уникальных слотов в `PlayerHealthUi`, в `ShipUpgradeLevelsSystem` добавлен `IncreaseMaxHealth(1, true)`. Проверено в Play Mode: рост `3 → 4 → 5 → 6 → 7`. | 🎨 При желании заменить спрайт сердец на якоря. |
| E6 | Начисление `Starting Gold` из прошлых забегов (10% от всего заработанного + бонусы медалей) | ✅ | `UserData.cs` + `InitState.cs` (`GrantEditorBonusCoins = false`, сброс `BossProgressionLevel = 0`, `ShipLevel = 1`). | — |
| E7 | Счётчик `Cash: $X` вверху экрана во время боя | ✅ | `MoneyUi.cs` + `_moneyText` в `UILinker`. | — |

---

## F. Магазин, инвентарь и прокачка корабля

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| F1 | 3 вкладки в меню паузы: `Inventory` / `Shop` / `Ship` | ✅ | `GamePlayMenu.prefab` + `PagesButtonSwitcher.cs` (как на `msedge_IRFAvotWD2.png`, `msedge_leQUAwbgQH.png`, `msedge_FTjHFgXC0I.png`). | — |
| F2 | **Inventory**: корабль со слотами + drag&drop предметов + swap + полоски 5 статов (`Weapon/Damage`, `Fire Rate`, `Speed`, `Loot`, `Magnet`) | ✅ | `InventorySystem.cs`, `Slots.cs`, `DragAndDropLogic.cs`, `InventoryStatsUI.cs`, `SelectedItemStatsVisualizer.cs`. | — |
| F3 | **Shop**: 5 колонок × 4 ряда (20 предметов), мульти-стат комбинации, открытие рядов после боссов, покупка/продажа (75%) | ✅ | Пересобраны 20 предметов в `Shop Inventory.asset` + `Item.tsv` (5×4 row-major Horizontal, `Skull Flag` = `$100` с `+1 Fire Rate / Ship's Speed / Loot / Magnet` по `msedge_leQUAwbgQH.png`, `Item.cs` не затирает данные в `OnValidate()`, добавлен `DisplayName`, статы клампятся `1..8`, восстановлено подтверждение продажи в `ItemSellSystem.cs`, `ItemStatsUi` показывает `- Upgrade bonus -`). | 🎨 При желании — уникальные иконки по тирам и отдельные модули для `Looting`/`Magnet`. |
| F4 | **Ship**: повышение уровня корабля (слоты + HP/защита), слайдер уровня и кнопка `Upgrade` | 🟡 | `ShipUpgradeLevelsSystem.cs` + `ShipUpgradeLevelsUi.cs` (цены `100/500/1000/2000`, `ShipMaxLevel = 5`, `+1` слот и `+1` HP). | 🎨 В `ShipViewUpgrader.cs` есть только префабы уровней 1–3 (`ShipView_1..3.prefab`), уровни 4–5 переиспользуют `level3View`. |

---

## G. Медали (ачивки) и бонусы

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| G1 | Система медалей, сохранение в `achievements.json`, бонус к `Starting Gold` | ✅ | `AchievementManager.cs` + **24 `.asset`** подключены в `Init.unity` и `GamePlay.unity` (плюс `ResetAll()`). | — |
| G2 | Набор медалей, как в оригинале (в оригинале сетка 8×3 = 24 медали, `msedge_V3G2VoejNi.png`) | ✅ | Ровно **24 медали** (сетка 8×3): 25/100/250/500 врагов, Boss 1/2/3 + все 3 No Damage, 5/10 боссов всего, Loop 1/2/3, 10/20 покупок, $500/$1500/$3000/$5000 за забег, Ship Max Level, Launch 20x, Play 10 Min. | — |
| G3 | Вкладка/экран `Medals` с деталями медали (описание + `Bonus: $X`) | ✅ | Доступен и из меню паузы (`GamePlayMenu.prefab`), и из главного меню: в `Lobby.unity` добавлены кнопка `MedalsButton` и прокручиваемая панель `MedalsPanel` с `AchievementsList` (`Achivment.prefab`). | — |
| G4 | Живая плашка внизу слева во время боя при получении медали (`Bonus: $50 — Defeat first boss without getting hit`) | ✅ | `LiveAchievementToast` создан и привязан на `Canvas ============` в `GamePlay.unity` (подключён к `Event.AchievementUnlocked`, очередь, неблокирующий). | — |

---

## H. Экран Game Over и мета-прогрессия

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| H1 | `Score: $X` с анимацией накрутки и пропуском по тапу/клавише | ✅ | `DeadScreen.cs` + `UserData.runCoinsEarned` (`EarnUserMoney` в `Coin.cs`): траты в магазине больше не режут `Score`, `High Score`, опыт, `Starting Gold` и `RunCashAchievement`. | — |
| H2 | `Level N + ранг` (`Navigator` и т. д.) + полоска опыта до следующего уровня | ✅ | Звания `Cabin Boy` → `Admiral` в `DeadScreen.cs`; `levelReachPoints = { 100, 250, 500, 1000, 3000, 6000, 10000, 16000, 999999 }` (`Level 4 Navigator` кап `3000`, как на `msedge_uaF1y4YfAX.png`). | — |
| H3 | `New Highscore!` + рекорд | ✅ | Реализовано в `DeadScreen.cs` + `GameProgressStorage.cs`. | — |
| H4 | Полоса прогресса по боссам (`skull — ship — skull — %`) | ✅ | `ProgressCalculator.cs` + `progressSlider` в `DeadScreen.cs`. | — |
| H5 | Анимация добавления к `Starting Gold` (забег + медали) | ✅ | `AddStartingGold(...)` в `DeadScreen.cs`. | — |
| H6 | Показ открытых за забег медалей | ✅ | `ShowAchievements(...)` в `DeadScreen.cs`. | — |
| H7 | Кнопки `Retry` и `Main Menu` | ✅ | `DeadScreenState` в `DeadState.cs`. | — |

---

## I. Главное меню, пауза, туториал и настройки

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| I1 | Обучающий экран при первом запуске (3 шага: мышь → автоатака → `Space`) | ✅ | `GuideText` в `GamePlay.unity` обновлён на 3 шага (мышь/палец, автоогонь, `Space` для магазина) с авторазмером внутри `BG`; пропуск работает по клику, тапу, `Space` и `Enter`. | — |
| I2 | Короткий отсчёт перед снятием паузы | ✅ | `CountDownBattleState.cs`. | — |
| I3 | Настройки: громкость `SFX` / `Music`, `Quality` | ✅ | `MixerSettings.cs` + `GraphicsSettings.cs`. | — |
| I4 | Главное меню (`Start`, `Medals`, `Options`, сводка рекорда/стартового золота) | ✅ | `LobbySummaryPanel` (`LobbySummaryUI`) создан и привязан в `Lobby.unity`. | — |
| I5 | Кнопка `Erase All` (сброс сохранений с подтверждением) | ✅ | `GameProgressStorage.ResetProgress()`, `AchievementManager.ResetAll()` и кнопка `EraseAllButton` в `Lobby.unity`, привязанная к `LobbySummaryUI.EraseAllProgress`. | — |
| I6 | Локальное автосохранение прогресса | ✅ | `progress.json` + `achievements.json` (атомарная запись через `.tmp`). | — |

---

## J. Визуал, эффекты (juice) и звук

| # | Фича оригинала | Статус | Что у нас сейчас | Что нужно доделать |
|---|---|---|---|---|
| J1 | Всплывающий урон / белая вспышка попадания | ✅ | `AnimateTakeDamage` в `AnimateAndDestroyOnDead.cs`. | — |
| J2 | Следы волн/пены и дым/взрывы при стрельбе и гибели | ✅ | Добавлен `FranticWaterVfx.cs` (процедурная пена под игроком, акулами и вражескими кораблями + облачка дыма при залпе из `PlayerShootingSystem.cs`), плюс `DestroyFX.prefab` и анимации модулей (`Assets/G51/`). | 🎨 При желании доработать силуэт комиксных брызг под стиль референса. |
| J3 | Анимация перелёта подобранных монет/сердец в HUD | ✅ | `MovingInUiCoin.cs`, `MovingInUiHeart.cs`, `CoinMoveUi Gold.prefab`. | — |
| J4 | Музыка и звуки (фон, босс, победа, смерть, выстрелы, магазин) | 🟡 | `SoundFromEvents.cs` + `Sounds/SoundCollection/` (возврат фоновой музыки после босса реализован). | Проверить в Play Mode, что фоновая музыка стабильно возвращается после `BossKilled`, и подобрать более лёгкий фоновый трек, если текущий надоедает. |
| J5 | Единый стиль UI (кнопки, иконки, шрифт, контраст пуль на воде) | 🎨 | Черновые элементы UI (вертикальная полоса `BOSS`, вертикальные сердца, 3 повторяющиеся иконки в магазине). | Финальный арт-проход по HUD, иконкам магазина, кораблям 4–5 ур. и читаемости пуль в фазе `Boss 3.1`. |

---

## K. Инструментарий QA (Editor-only)

| # | Инструмент | Статус | Файл |
|---|---|---|---|
| K1 | Ядро QA (пресеты, боссы, волны, снимки сейвов, Project Audit, Live Smoke Tests) | ✅ | `Assets/Core/Editor/FranticQA/FranticQACore.cs` |
| K2 | Докируемое окно `Tools → Frantic Frigates → QA Control Center` (`Ctrl+Shift+Q`) | ✅ | `Assets/Core/Editor/FranticQA/FranticQAControlWindow.cs` |
| K3 | Плавающее uGUI-окно с кнопками прямо в Game View / Device Simulator (кнопка `QA` справа внизу) | ✅ | `Assets/Core/GamePlay/Features/Tools/Scripts/FranticQAOverlay.cs` |

---

## Что осталось доделать

### Остаток по проверкам в Play Mode
1. **E5, J4**: Живой сквозной забег — рост якорей `3 → 7`, полный цикл `Boss 3 → Boss 3.1 → Loop 2` (включая `Enemy Boss1 Mini`), стабильный возврат фоновой музыки после `BossKilled`, и визуальная проверка `MedalsPanel` в `Lobby.unity` (переход `Init → Lobby → Medals`).

### Арт и визуальная полировка
1. **F3**: Уникальные иконки и префабы для 20–25 предметов магазина (пушки, фитили/порох, паруса, сундуки, флаги — по референсу `msedge_leQUAwbgQH.png`).
2. **F4**: Модели/спрайты корабля для уровней 4 и 5 (`ShipView_4`, `ShipView_5`).
3. **J5**: Переложить HUD (горизонтальный `BOSS` справа сверху, горизонтальный ряд якорей слева сверху, единый стиль кнопок `Menu` / `Joystick`).
4. **A6, C6, E5, J2**: Кастомный курсор `X`, иконки якорей для HP, пузырь-стрелка для сундука, пена/дым, читаемость пуль в bullet-hell фазе `Boss 3.1`.
