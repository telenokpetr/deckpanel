# DeckPanel

Панель управления ПК по образцу Hercules Stream 200 XLR: микшер по приложениям, мониторы, показатели системы,
кнопки действий. Агент работает на Windows, панель открывается на планшете или на самом ПК.

План: [PLAN.md](PLAN.md). Протокол: [protocol/PROTOCOL.md](protocol/PROTOCOL.md).

## Структура

```
agent/   .NET 8: DeckPanel.Core (модели, конфиг, сопряжение, состояние), DeckPanel.Agent (трей, WebSocket, раздача панели), DeckPanel.Tests
panel/   веб-панель на Vite + Svelte 5, собирается в agent/DeckPanel.Agent/wwwroot
protocol/ описание сообщений
```

## Сборка и запуск

Требуется .NET 8 SDK и Node 20+.

```bash
cd panel && npm install && npm run build
```

```bash
cd agent && dotnet build && dotnet run --project DeckPanel.Agent -- --console
```

Агент поднимает `http://localhost:4780/`, в трее появляется иконка. Пункт «Подключить планшет» показывает
адрес в локальной сети и 6-значный PIN. На планшете откройте этот адрес в браузере и введите PIN.

Разработка панели с горячей перезагрузкой: `cd panel && npm run dev` (запросы `/ws` и `/api` проксируются на агент).

Тесты: `cd agent && dotnet test`.

Конфиг: `%AppData%\DeckPanel\config.json`.
