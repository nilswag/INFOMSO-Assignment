# Assignment

## Google docs
[Google Docs (Assignment 2)](https://docs.google.com/document/d/1xJmKWf6LjhdCWltKvpNeTtcyBggJWGtpkXy9xYoUpFg/edit?usp=sharing)  
[Google Docs (Assignment 3)](https://docs.google.com/document/d/1QyjPm3H4ZKoYrZIkkMnSDG1d_tg1wvuppO8WFb21LMk/edit?usp=sharing)  

## Class diagram

The project is organized into a few focused areas. To keep the diagram readable, the model is split by responsibility instead of showing one large, tangled hierarchy.

### Programs and runtime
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
        + LoadProgram(string path)* void
        + Run()* void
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
        - CalculateCommands(IEnumerable~Command~ commands) int
        - CalculateNesting(IEnumerable~Command~ commands) int
        - CalculateRepeats(IEnumerable~Command~ commands) int
    }

    class Command
    class GameState
    class IProgramIO { <<Interface>> }
    class TextFileParser

    ProgramFactory ..> BasicProgram
    ProgramFactory ..> AdvancedProgram
    ProgramFactory ..> ExpertProgram

    BasicProgram --|> Program
    AdvancedProgram --|> Program
    ExpertProgram --|> Program

    Program ..> ProgramMetrics
    Program ..> IProgramIO
    Program --> GameState
    Program o-- Command
    TextFileParser ..|> IProgramIO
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
        + AddChild(Command command, Type programType) void
        # ExecuteBody(GameState gameState, Type programType) void
    }

    class Move
    class Turn
    class Repeat
    class RepeatUntil
    class If

    class Condition
    class GameState

    CommandBody --|> Command
    Command ..> GameState

    Move --|> Command
    Turn --|> Command
    Turn --> Direction

    Repeat --|> CommandBody
    RepeatUntil --|> CommandBody
    If --|> CommandBody

    RepeatUntil --> Condition
    If --> Condition
```

### Conditions
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
---
classDiagram
    class Condition {
        <<Abstract>>
        + Evaluate(GameState gameState)* bool
    }

    class And
    class Or
    class Not
    class ObstacleAhead
    class IsFacing

    class GameState

    And --|> Condition
    Or --|> Condition
    Not --|> Condition
    ObstacleAhead --|> Condition
    IsFacing --|> Condition

    Condition ..> GameState
    And o-- Condition
    Or o-- Condition
    Not o-- Condition
```

### Game state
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
        + this[int x, int y] : TileType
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

### Parsing and IO
```mermaid
---
config:
  theme: redux-color
  class:
    hideEmptyMembersBox: true
---
classDiagram
    class Node {
        + ProgramType: Type
        + Name: string
        + Args: string[]
        + Children: List~Node~
        + ExpectArgs(int count) void
        + ExpectChildren(int count) void
        + IntArg(int index) int
    }

    class IBuildable~T~ {
        <<Interface>>
        + FromNode(Node node) static abstract
    }

    class NodeFactory~T~ {
        + this[string name] set
        + Build(Node node) T
        + BuildAll(IEnumerable~Node~) List~T~
    }

    class CommandFactory {
        <<Static>>
        + Build(Node node) Command
        + BuildAll(IEnumerable~Node~) LinkedList~Command~
    }

    class ConditionFactory {
        <<Static>>
        + Build(Node node) Condition
    }

    class ConditionParser {
        <<Static>>
        + Parse(string condition) Node
        + Parse(string[] tokens) Node
        + ParseCondition(string condition) Condition
        + ParseCondition(string[] tokens) Condition
    }

    class IProgramIO {
        <<Interface>>
        + Read(Type programType, string path) List~Node~
        + Write(Type programType, string path, List~Node~ nodes) void
    }

    class TextFileParser
    class Command
    class Condition

    NodeFactory~T~ --> Node
    CommandFactory ..> Node
    CommandFactory ..> Command
    ConditionFactory ..> Node
    ConditionFactory ..> Condition
    ConditionParser ..> Node
    ConditionParser ..> Condition
    TextFileParser ..|> IProgramIO
    TextFileParser ..> Node
    IBuildable~T~ ..> Node
```