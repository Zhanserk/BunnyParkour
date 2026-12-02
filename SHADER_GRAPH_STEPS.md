# SHADER_GRAPH_STEPS - как собрать Lit Shader Graph "BunnyFlash" (около 15 минут)

Зачем: скрипт `HitFlash.cs` уже меняет число `_FlashAmount` (1 -> 0 за 0.13 с). Но у обычного материала URP/Lit
такого свойства нет, поэтому вспышки пока не видно. Нужен свой шейдер, который умеет «подмешивать белый».
Файл `.shadergraph` я не создавал: его надо собрать руками, это и есть часть задания.

Что получится: цвет зайца как был (текстура x цвет), а при `_FlashAmount = 1` весь заяц белый, при 0 - обычный.

---

## Шаг 1. Создать граф (1 мин)

1. В окне Project открой папку `Assets/Materials`.
2. ПКМ -> **Create -> Shader Graph -> URP -> Lit Shader Graph**.
3. Назови файл **BunnyFlash**. Двойной клик - откроется редактор Shader Graph.

## Шаг 2. Настройки графа (1 мин)

1. В редакторе нажми кнопку **Graph Inspector** (сверху справа), вкладка **Graph Settings**.
2. **Active Targets**: Universal. **Surface Type**: Opaque. **Workflow Mode**: Metallic (как есть).
3. Остальное не трогай.

## Шаг 3. Три свойства (5 мин)

В окне **Blackboard** (слева) нажми **+** и добавь по очереди. Поле **Reference** важно писать точно, с подчёркиванием.
Reference виден в Graph Inspector -> вкладка Node Settings, когда свойство выбрано в Blackboard. Если поле серое,
сначала поставь галочку **Override Reference Name** (она есть не во всех версиях).

| Что добавить | Name (как угодно) | Reference (ТОЧНО) | Остальное |
|---|---|---|---|
| **Texture2D** | Base Map | `_BaseMap` | Exposed = включено, Mode = White, **Main Texture** = включено |
| **Color** | Base Color | `_BaseColor` | Exposed = включено, Default = белый (1,1,1,1), **Main Color** = включено |
| **Float** | Flash Amount | `_FlashAmount` | Exposed = включено, **Mode = Slider**, Min 0, Max 1, **Default 0** |

Именно из-за Reference `_BaseMap` и `_BaseColor` старая текстура и цвета частей зайца сохранятся, когда ты поменяешь шейдер.
Reference `_FlashAmount` должен совпадать с тем, что написано в `HitFlash.cs` (`"_FlashAmount"`), иначе вспышки не будет.

## Шаг 4. Узлы (5 мин)

Перетащи три свойства из Blackboard на пустое место графа (получатся три узла). Потом ПКМ -> **Create Node** (или пробел):

1. **Sample Texture 2D**. Вход **Texture** <- узел `Base Map`. **UV** и **Sampler** не трогай (по умолчанию UV0).
2. **Multiply**. **A** <- выход **RGBA** узла Sample Texture 2D. **B** <- узел `Base Color`.
3. **Lerp**. **A** <- выход узла Multiply (обычный цвет). **B** = белый (создай узел **Color** с белым цветом и соедини).
   **T** <- узел `Flash Amount`.
4. Выход **Out** узла Lerp соедини со входом **Base Color** в блоке **Fragment** (справа, большой блок «Fragment»).

Схема:

```
[Base Map] -> Sample Texture 2D -> RGBA --\
                                           Multiply -> Lerp(A) -> Base Color (Fragment)
[Base Color] -----------------------------/             ^  ^
                                       белый -> Lerp(B) -+  |
                                [Flash Amount] -> Lerp(T) --+
```

Остальные входы блока Fragment (Smoothness, Metallic, Normal) оставь как есть. Smoothness по умолчанию 0.5 - это как у URP/Lit.

## Шаг 5. Сохранить (10 сек)

В верхнем левом углу редактора нажми **Save Asset**. Если есть красные ошибки у узлов, проверь, что B в Lerp не пустой.

## Шаг 6. Поменять шейдер у материала зайца (1 мин)

У зайца все 5 частей (body, leg-back-left, leg-back-right, leg-front-left, leg-front-right) используют **один** материал:

- **`Assets/Materials/PetChar.mat`** - это единственный материал, который надо поменять.

Как: выбери `PetChar` -> в Inspector вверху **Shader** -> выбери **Shader Graphs / BunnyFlash**.
Текстура и цвет остаются на месте (одинаковые Reference). Этот же материал стоит и на зайце в сценах MainMenu и Win - там он будет выглядеть так же.

Остальные материалы (Wolf, FoodChar и так далее) менять НЕ надо: вспышка нужна только зайцу.

## Шаг 7. Проверка (2 мин)

1. В материале `PetChar` подвигай слайдер **Flash Amount**: 0 - заяц как раньше, 1 - весь белый. Верни на 0.
2. Нажми Play, дай лисе или иголке попасть в зайца - заяц должен коротко вспыхнуть белым (около 0.13 с).
3. Нажми кнопку **FX OFF** внизу - вспышки быть не должно. **FX ON** - снова есть.
4. Если вспышки нет: проверь Reference у `_FlashAmount` (опечатка?) и что у PetChar правда стоит BunnyFlash.

Если заяц остаётся белым и не гаснет: в Inspector материала `Flash Amount` должен быть 0 (значение по умолчанию).

## Почему так (коротко)

- `MaterialPropertyBlock` меняет число только для одного Renderer и не создаёт копию материала (поэтому нет `new Material`).
- Если материал ещё URP/Lit, у него нет `_FlashAmount`, `HitFlash` это замечает в `Awake` и ничего не делает: игра не ломается.
