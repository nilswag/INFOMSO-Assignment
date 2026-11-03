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
        # GameState: GameState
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
    class GameState
    class IProgramIO { <<Interface>> }

    ProgramFactory ..> BasicProgram
    ProgramFactory ..> AdvancedProgram
    ProgramFactory ..> ExpertProgram

    BasicProgram --|> Program
    AdvancedProgram --|> Program
    ExpertProgram --|> Program

    Program ..> ProgramMetrics
    Program ..> IProgramIO
    Program o-- Command
    Program o-- GameState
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
        + Execute(GameState gameState, Type programType)* void   
    }

    class CommandBody {
        <<Abstract>>
        + Body: LinkedList~Command~
        # ExecuteBody(GameState gameState, Type programType) void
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
        + Evaluate(GameState gameState)* bool
    }

    class And {
        + Left: Condition
        + Right: Condition
    }

    class Or {
        + Left: Condition
        + Right: Condition
    }

    class Not {
        + Condition: Condition
    }

    class ObstacleAhead

    class GameState

    CommandBody --|> Command
    CommandBody ..> GameState
    Command ..> GameState

    Move --|> Command
    Turn --|> Command
    Turn --> Direction
    Repeat --|> CommandBody
    RepeatUntil --|> CommandBody

    RepeatUntil --> Condition
    And --|> Condition
    Or --|> Condition
    ObstacleAhead --|> Condition
    Not --|> Condition
    And o-- Condition
    Or o-- Condition
    Condition ..> GameState
```

### Game
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
id: 408148b1-427a-4635-8d70-05085f3523d7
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

    class GameState {
        + Player: Player
        + Level: Level
    }

    Player --> Facing
    GameState *-- Player
    GameState *-- Level
    Level --> TileType
```

### IO
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
id: b1bc181c-b2d7-43bf-b25c-d3e172f0130c
---
classDiagram
    class IProgramIO {
        <<Interface>>
        + Parse(string path) LinkedList~Command~
        + Export(LinkedList~Command~ commands) void
    }

    class TextFileIO

    class Command

    TextFileIO ..|> IProgramIO
    IProgramIO ..> Command
```