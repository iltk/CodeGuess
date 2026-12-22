# CodeGuess

**Project name:** CodeGuess  
**Made by:** Illia Tkach

A Kahoot-style quiz for programmers. The host picks a deck and opens a game. Players join from their phones with a 4-character code, and each round they see a code snippet and pick the right answer before the 20-second timer runs out. Faster correct answers score more.

## Screenshots

### Joining and hosting

| Join a game | Host a game |
|---|---|
| ![Join page](docs/screenshots/join-desktop.png) | ![Host page with deck picker](docs/screenshots/host.png) |

| Host profile | Host lobby |
|---|---|
| ![Host profile](docs/screenshots/profile.png) | ![Host lobby with join code and players](docs/screenshots/host-lobby.png) |

### A round on the big screen

| Question with timer | Correct answer revealed |
|---|---|
| ![Host round](docs/screenshots/host-round.png) | ![Host reveal](docs/screenshots/host-reveal.png) |

| Leaderboard | Final results |
|---|---|
| ![Leaderboard](docs/screenshots/host-leaderboard.png) | ![Final podium](docs/screenshots/host-final.png) |

### On the player's phone

<table>
  <tr>
    <th>Lobby</th>
    <th>Answering</th>
    <th>Locked in</th>
  </tr>
  <tr>
    <td><img src="docs/screenshots/player-lobby.png" alt="Player lobby" width="240"></td>
    <td><img src="docs/screenshots/player-answering.png" alt="Answer buttons" width="240"></td>
    <td><img src="docs/screenshots/player-locked-in.png" alt="Answer locked in" width="240"></td>
  </tr>
  <tr>
    <th>Correct</th>
    <th>Incorrect</th>
    <th>Final place</th>
  </tr>
  <tr>
    <td><img src="docs/screenshots/player-correct.png" alt="Correct answer screen" width="240"></td>
    <td><img src="docs/screenshots/player-incorrect.png" alt="Incorrect answer screen" width="240"></td>
    <td><img src="docs/screenshots/player-final.png" alt="Player final results" width="240"></td>
  </tr>
</table>

### Managing decks

| Deck list | Deck details and new question form |
|---|---|
| ![Deck list](docs/screenshots/decks.png) | ![Deck details](docs/screenshots/deck-details.png) |

## How a game works

1. **Host** logs in, picks a deck on the host page and creates a game. The API generates a unique join code.
2. **Players** enter the code and a nickname. Nicknames must be unique within a game.
3. The host's lobby updates live as players join (SignalR `PlayerJoined`).
4. The host starts the game. Each round:
   - the server starts a 20-second timer and pushes it to everyone in the game (`QuestionStarted`, `TimerStarted`, `TimerStopped`)
   - players pick an answer and get a correct, incorrect or "time's up" screen
   - the correct answer is revealed for 5 seconds, then a leaderboard
5. After the last question, the host sees the final results and each player sees their score and place.

Reloading the page mid-game puts a player back where they were, because the player screen renders from server state.

### Scoring

Based on Kahoot's formula, with a maximum of 1000 points per question:

```
points = (1 − (responseTime / 20) × 0.5) × 1000
```

Answering within 0.5 s gives full points, and a correct answer always gives at least 500. Wrong answers score 0.

## Managing decks

Logged-in hosts open **Profile → Manage decks** (`/Deck`) to:

- create a deck
- delete a deck (this also deletes its questions and any games played with it)
- add a question: a code snippet, 1 correct answer and 3 wrong answers. The answers are saved in random order, so the right one isn't always A.

A deck with no questions can't be used to start a game. In Development, the API adds sample decks on startup (`DbSeeder`).

## Architecture

One solution, two ASP.NET Core 8 projects:

```
CodeGuess.sln
├── CodeGuess.Api   Web API + SignalR hub + EF Core (SQLite)
│   ├── Controllers/   DeckController, GameController
│   ├── Hubs/          GameHub (/hubs/game)
│   ├── Services/      GameService, AnswerService, LeaderboardService,
│   │                  GameTimerService, ScoreCalculator, DeckService
│   ├── Models/        Deck → Question → AnswerOption, GameSession, Player
│   ├── Data/          AppDbContext, DbSeeder
│   └── Migrations/
├── CodeGuess.Mvc   MVC front end (Razor views + Bootstrap + ES modules)
│   ├── Controllers/   HomeController, HostController, PlayController,
│   │                  DeckController, ProfileController
│   ├── Services/      typed HttpClients that call the API
│   ├── ViewModels/
│   └── Views/         Host/* (lobby, round, leaderboard, final)
│                      Play/* (join, game + partials per screen)
│                      Deck/* (deck list, deck details)
├── CodeGuess.API.Tests   MSTest + Moq: GameController, DeckController, ScoreCalculator
└── CodeGuess.Mvc.Tests   MSTest + Moq: HostController, PlayController
```

- The **MVC app never touches the database**. It calls the API over HTTP (`ApiBaseUrl` in `appsettings.json`).
- The **browser connects straight to the API's SignalR hub** for real-time events. The API allows the MVC origin through CORS.
- **Host accounts** use ASP.NET Core Identity in the MVC app (its own `identity.db`). Only logged-in users can host or manage decks.
- **Game state** (`Lobby`, `InProgress`, `Finished`) lives on the `GameSession` in the database, so any page can be rebuilt from it.

### API endpoints

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/deck` | list decks |
| GET | `/api/deck/{deckId}` | a deck with its questions |
| POST | `/api/deck` | create a deck |
| DELETE | `/api/deck/{deckId}` | delete a deck |
| POST | `/api/deck/{deckId}/questions` | add a question to a deck |
| POST | `/api/game` | create a game from a deck |
| POST | `/api/game/{joinCode}/join` | join with a nickname, returns the player id |
| POST | `/api/game/{joinCode}/start` | start the game |
| GET | `/api/game/{joinCode}` | current game state and question |
| POST | `/api/game/{joinCode}/answer` | submit an answer |
| GET | `/api/game/{joinCode}/correct-answer` | reveal the correct answer |
| GET | `/api/game/{joinCode}/leaderboard` | scores so far |
| POST | `/api/game/{joinCode}/advance` | next question or finish |
| GET | `/api/game/{joinCode}/players/{playerId}/stat` | a player's score, place and last-round points |
| GET | `/api/game/{joinCode}/players/{playerId}/game` | a player's view of the game |

Swagger UI is at `/swagger` when the API runs in Development.

## Running locally

1. First run only: create the database with `cd CodeGuess.Api && dotnet ef database update`.
2. Start **CodeGuess.Api** (http://localhost:5129). In Development it seeds the sample decks.
3. Start **CodeGuess.Mvc** (http://localhost:5166) and open it in the browser.

Run the tests with `dotnet test` from the solution folder.

## Tech

- ASP.NET Core 8 (Web API + MVC)
- Entity Framework Core 8 with SQLite
- SignalR for live lobby updates, round timers and state changes
- Bootstrap with custom design tokens, vanilla JS (ES modules)
- ASP.NET Core Identity for host accounts
- Swagger / Swashbuckle
- MSTest + Moq for unit tests

## Work tracking

Features and bugs are tracked as GitHub issues on the project board, and each one is closed by a PR.
