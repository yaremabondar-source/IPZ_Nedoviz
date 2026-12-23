# Лабораторна робота №3 — API серверної частини (TCP)
Консольний сервер (`dotnet run --project lab3/lab3_15/lab3_15`), порт 5055, SQLite (`app.db`). Протокол: одне з'єднання = один JSON-запит (завершений `\n`) і одна JSON-відповідь; відповідь `{"success":bool,"code":"…","message":"…","data":{…}}`, `message` – українською. Без облікових записів: діаграми лаби 1 не містять сценарію входу.

| Команда (`command`) | Поля запиту | Що робить у БД | `data` у відповіді | Сценарій (діаграма) |
|---|---|---|---|---|
| `addflight` | `departure`, `arrival`, `date`, `flightTime` | додає `Flights` | авіарейс | Додавання авіарейсу |
| `addticketclass` | `flightId`, `className`, `quantity`, `price` | додає `TicketClasses` | клас квитків | Додавання квитків до авіарейсу |
| `searchflights` | `departure`, `arrival`, `date` (необов'язково) | читає `Flights` | `total`, `flights[]` | Пошук авіарейсу |
| `flightdetails` | `flightId` | читає `Flights` + `TicketClasses` (знімає прострочені бронювання) | авіарейс, `ticketClasses[]` | Перегляд інформації про авіарейс |
| `updateflight` | `flightId`, `departure`, `arrival`, `date`, `flightTime` | оновлює `Flights` | авіарейс | Оновлення інформації про авіарейс |
| `buyticket` | `flightId`, `ticketClassId`, `passengerName` | додає `Tickets` (статус Purchased), зменшує вільні місця | квиток | Купівля авіаквитків |
| `reserveticket` | `flightId`, `ticketClassId`, `passengerName` | додає `Tickets` (статус Reserved, на 10 хв), зменшує вільні місця | квиток | Бронювання авіаквитків |
| `findroutes` | `departure`, `arrival`, `date` | читає `Flights`; прямий рейс або маршрут з однією пересадкою | `direct`, `routes[]` (за зростанням часу польоту) | Пошук найефективнішого маршруту |
| `ping` | – | – | `time` | службова |

Прострочені бронювання (10 хв) автоматично знімаються при наступному перегляді авіарейсу (`flightdetails`) чи спробі купівлі/бронювання — місце повертається в продаж.
Коди помилок: `BAD_JSON`, `TOO_LARGE`, `TIMEOUT`, `BUSY`, `UNKNOWN_COMMAND`, `MISSING_FIELD`, `INVALID_FIELD`, `VALIDATION`, `CONFLICT`, `NOT_FOUND`, `DB_ERROR`, `INTERNAL`.
Таблиці БД: `Flights`, `TicketClasses`, `Tickets` (по ≥ 15 рядків; наповнення – `scripts/seed_flights.py`).
Перевірка: `python3 scripts/run_e2e.py lab3/lab3_15/lab3_15`.
