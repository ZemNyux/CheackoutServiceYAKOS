# YAKOS — Checkout Service

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=flat-square&logo=csharp&logoColor=white)
![Web API](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=flat-square&logo=.net&logoColor=white)

Сервис оформления заказа (checkout) на **ASP.NET Core Web API** с разделением на слои BLL / WebApi.

## Структура решения

| Проект | Назначение |
| --- | --- |
| `YAKOS.BLL` | Бизнес-логика: обработка заказа, правила оформления |
| `YAKOS.WebApi` | REST-контроллеры, точка входа |

## Что демонстрирует

- Вынос бизнес-логики из контроллеров в отдельный слой (BLL)
- Работу Web API как тонкого слоя над логикой

## Запуск

```bash
git clone https://github.com/ZemNyux/CheackoutServiceYAKOS.git
cd CheackoutServiceYAKOS
dotnet run --project YAKOS.WebApi
```

## Связанные проекты

- [Store](https://github.com/ZemNyux/Store) — командный проект со слоистой архитектурой
- [FavoriteFilmsWebAPI](https://github.com/ZemNyux/FavoriteFilmsWebAPI) — REST API с Swagger
