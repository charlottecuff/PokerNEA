# Joker: Multiplayer Texas Hold'em Poker (C#)

**My first ever software project.** I built it at 17 for my A-level Computer Science NEA (Non-Exam Assessment) between December 2020 and March 2021, years before AI coding tools. The commit history shows how it grew, one feature at a time.

I've kept it as it was, because it shows where I started. My later projects are linked at the bottom.

---

## What it does

A desktop poker game where several players can join the same table over a network.

- **Client–server networking:** a multithreaded TCP server (`JokerSeverConsoleApp`) accepts connections from multiple game clients, gives each player a user ID, and relays game messages between them.
- **Game engine:** classes for `Card`, `Deck`, `Dealer`, `Table`, `Seat`, `Player` and `Game`, with the dealer handling the cut, the burn card, dealing, and the blinds.
- **Hand evaluation:** `HandRankings` finds each player's best five-card hand from their cards and the community cards, ranks it from high card upwards, and picks the winner.
- **User accounts:** players register and log in through a WPF login screen, with accounts and chip balances stored in a **SQL Server** database.
- **Testing and logging:** a test harness checks the hand-ranking logic at start-up, and a file logger records game events.
- **WPF interface:** login, casino lobby and game table windows with card artwork.

## Tech

C# · .NET Framework · WPF (XAML) · TCP sockets and threads · SQL Server (ADO.NET) · Visual Studio

## Project structure

```
197167JokerNEA/
├── 197167JokerNEA/        # WPF game client: windows, game engine, accounts, logging, tests
├── JokerSeverConsoleApp/  # TCP game server, user database, hand rankings
└── ClientInfo/            # small console client used for testing connections
```

---

## Looking back: what I'd do differently now

I now work towards a career in cyber security, so these are the things I notice first when I reread my 17-year-old code:

- **Passwords are stored in plain text** in the database. Today I would hash them with a slow, salted algorithm such as bcrypt or Argon2.
- **Good instinct, not applied everywhere:** account creation uses parameterised SQL queries, which prevents SQL injection, but I'd now make sure every query does.
- **Unencrypted network traffic:** messages between client and server are sent over plain TCP. I would add TLS and validate every message the server receives, rather than trusting clients.
- **Hardcoded connection strings** point at my old home PC. I would move them into configuration.

## Later projects

- [SOC Detection Lab](https://github.com/charlottecuff/soc-detection-lab): Wazuh SIEM, attack simulations and MITRE ATT&CK
- [Cloud load balancer & distributed file storage](https://github.com/charlottecuff/distributed-file-storage-load-balancer): Java, Docker
- [Portfolio](https://charlottecuff.github.io)

---

**Charlotte Cuff**, BSc Mathematics and Computer Science (2:1), Nottingham Trent University
