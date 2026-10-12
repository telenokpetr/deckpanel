# Протокол панель ↔ агент (v1, этап 0)

Транспорт: WebSocket `ws://<host>:4780/ws`, текстовые кадры, каждый кадр — один JSON-объект с полем `type`.
Запросы могут нести поле `id` (строка); ошибка на такой запрос вернётся с `replyTo = id`.

Служебный HTTP: `GET /api/info` → `{ product, name, version, port }`.
Обнаружение в LAN: UDP-broadcast строки `DECKPANEL_DISCOVER_V1` на порт 4781, ответ JSON `{ product, name, port, version }`.

## Сопряжение

1. Панель шлёт `hello`. Соединения с loopback доверенные автоматически.
2. Если в `welcome` пришло `paired: false`, панель запрашивает у пользователя PIN (его показывает трей агента) и шлёт `pair`.
3. В ответ приходит `paired` с токеном. Панель хранит токен и передаёт его в следующих `hello`.
4. PIN одноразовый, живёт 5 минут, после 5 неверных попыток сбрасывается.

## Панель → агент

| type | поля | назначение |
|---|---|---|
| `hello` | `clientName`, `token?` | представиться; в ответ `welcome`, при успехе ещё и `snapshot` |
| `pair` | `pin`, `clientName` | сопряжение по PIN; ответ `paired` + `snapshot` или `error` |
| `ping` | — | ответ `pong` |
| `get_snapshot` | — | полный снимок конфига и состояния |
| `set_page` | `pageId` | переключить активную страницу активного профиля |
| `set_profile` | `profileId` | переключить активный профиль |

## Агент → панель

| type | поля |
|---|---|
| `welcome` | `agent {name, version, port}`, `paired`, `deviceId?` |
| `paired` | `token`, `deviceId` |
| `pong` | `t` (unix ms) |
| `snapshot` | `agent`, `profiles[]`, `channels[]`, `activeProfileId`, `activePageId` |
| `state` | `activeProfileId`, `activePageId` — рассылается всем при изменении |
| `error` | `code`, `message`, `replyTo?` |

Коды ошибок: `bad_json`, `unauthorized`, `pin_expired`, `pin_invalid`, `pin_locked`, `not_found`, `unknown_type`.

## Модель данных в `snapshot`

```
profiles[]: { id, name, activePageId, pages[] }
pages[]:    { id, name, tracks[], actions[] }
tracks[]:   { index, channel?, name, icon, color }
actions[]:  { index, actionType?, name, icon, params{} }
channels[]: { id, name, kind: "playback" | "input" }
```

## Что добавится дальше

- Этап 1: `set_volume`, `set_mute`, подписка `subscribe {streams:["vu"]}` и поток `vu` 25 Гц, `mix` (creator/audience), `link`.
- Этап 2: поток `metrics` 1 Гц.
- Этап 3: `set_brightness`, `set_display_profile`, `monitor_input`.
- Этап 4: `run_action`, события `action_state`.
