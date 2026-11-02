# Assignment

## Google docs
[Google Docs (Assignment 2)](https://docs.google.com/document/d/1xJmKWf6LjhdCWltKvpNeTtcyBggJWGtpkXy9xYoUpFg/edit?usp=sharing)  
[Google Docs (Assignment 3)](https://docs.google.com/document/d/1QyjPm3H4ZKoYrZIkkMnSDG1d_tg1wvuppO8WFb21LMk/edit?usp=sharing)  

## Class diagram

### Programs
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
---
classDiagram
    class ProgramFactory {
        <<Static>>
        + CreateBasic() BasicProgram
        + CreateAdvanced() AdvancedProgram
        + CreateExpert() ExpertProgram
    }

    class Program {
        <<Abstract>>
        # Commands: LinkedList~Command~
        # AvailableCommands: List~Type~
        # Game: Game
        + Run() void
        + AddCommand(Command command) void
        + ImportCommands(LinkedList~Command~ commands) void
        + GetMetrics() ProgramMetrics
    }

    class BasicProgram
    class AdvancedProgram
    class ExpertProgram

    class ProgramMetrics {
        + NrCommands: int
        + MaxNesting: int
        + NrRepeats: int
        - CalculateCommands(IEnumerable~Command~ commands)$ int
        - CalculateNesting(IEnumerable~Command~ commands)$ int
        - CalculateRepeats(IEnumerable~Command~ commands)$ int
    }

    class Command
    class Game

    ProgramFactory ..> BasicProgram
    ProgramFactory ..> AdvancedProgram
    ProgramFactory ..> ExpertProgram

    BasicProgram --|> Program
    AdvancedProgram --|> Program
    ExpertProgram --|> Program

    Program ..> ProgramMetrics
    Program o-- Command
    Program o-- Game
```

### Commands
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
---
classDiagram
    class Direction {
        <<Enumeration>>
        + Left
        + Right
    }

    class Command {
        <<Abstract>>
        + Execute(Game game, Type programType)* void   
    }

    class CommandBody {
        <<Abstract>>
        + Body: LinkedList~Command~
        # ExecuteBody(Game game, Type programType) void
        + AddChild(Command command, Type programType) void
    }

    class Move {
        + Steps: int
        + Move(int steps)
    }

    class Turn {
        + Direction: Direction
        + Turn(Direction direction)
    }

    class Repeat {
        + NrRepeats: int
        + Repeat(int nrRepeats)
    }

    class RepeatUntil {
        + Condition: Condition
        + RepeatUntil(Condition condition)
    }

    class Condition {
        <<Abstract>>
        + Evaluate(Game game)* bool
    }

    class Game

    CommandBody --|> Command
    CommandBody ..> Game
    Command ..> Game

    Move --|> Command
    Turn --|> Command
    Turn --> Direction
    Repeat --|> CommandBody
    RepeatUntil --|> CommandBody

    RepeatUntil --> Condition
    Condition ..> Game
```

### Model
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
---
classDiagram
    class Facing {
        <<Enumeration>>
        + North
        + East
        + South
        + West
    }

    class TileType {
        <<Enumeration>>
        + Empty
        + Obstacle
    }

    class Player {
        + X: int
        + Y: int
        + Facing: Facing
        + Move(int steps) void
    }

    class Level {
        + Width: int
        + Height: int
        + Grid: TileType[,]
    }

    class Game {
        + Player: Player
        + Level: Level
    }

    Player --> Facing
    Game *-- Player
    Game *-- Level
    Level --> TileType
```