# Assignment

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
        + GameState: GameState
        + LoadProgram(string path)* void
        + Run()* void
        + AddCommand(Command command) void
        + ImportCommands(LinkedList~Command~ commands) void
        + GetMetrics() ProgramMetrics
    }

    class BasicProgram {
        + Run() void
        + LoadProgram(string path) void
    }

    class AdvancedProgram {
        + Run() void
        + LoadProgram(string path) void
    }

    class ExpertProgram {
        + Run() void
        + LoadProgram(string path) void
    }

    class ExamplePrograms {
        <<Static>>
        + RandomBasic() string
        + RandomAdvanced() string
        + RandomExpert() string
    }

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

    ProgramFactory ..> BasicProgram
    ProgramFactory ..> AdvancedProgram
    ProgramFactory ..> ExpertProgram

    BasicProgram --|> Program
    AdvancedProgram --|> Program
    ExpertProgram --|> Program

    Program o-- Command
    Program --> GameState
    Program ..> ProgramMetrics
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
        + ToString()* string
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

    CommandBody o-- Command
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
        + ToString()* string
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
    IsFacing --> Facing
```

### Game state and exercises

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
        + Path: IReadOnlyList~(int X, int Y)~
        + Move(int steps) void
    }

    class Level {
        + Width: int
        + Height: int
        + this[int x, int y]: TileType
    }

    class GameState {
        + Player: Player
        + Level: Level
        + Trace: List~string~
    }

    class Exercise {
        + Name: string
        + level: Level
        + Path: IReadOnlyList~(int, int)~
        + Goal: (int, int)
        + FromFile(string file) Exercise
        + IsOnPath(int x, int y) bool
    }

    Player --> Facing
    GameState *-- Player
    GameState *-- Level
    Level --> TileType
    Exercise *-- Level
```

### Parsing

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
        + Leaf(Type programType, string name, string[] args) Node
        + Branch(Type programType, string name, Node[] children) Node
    }

    class IBuildable~T~ {
        <<Interface>>
        + FromNode(Node node) static abstract T
    }

    class NodeFactory~T~ {
        + this[string name] set
        + Build(Node node) T
        + BuildAll(IEnumerable~Node~ nodes) List~T~
    }

    class CommandFactory {
        <<Static>>
        + Build(Node node) Command
        + BuildAll(IEnumerable~Node~ nodes) LinkedList~Command~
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

    class Command
    class Condition

    NodeFactory~T~ --> Node
    CommandFactory ..> Node
    CommandFactory ..> Command
    ConditionFactory ..> Node
    ConditionFactory ..> Condition
    ConditionParser ..> Node
    ConditionParser ..> Condition
    IBuildable~T~ ..> Node
```

### IO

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
    }

    class IProgramIO {
        <<Interface>>
        + Read(Type programType, string path) List~Node~
        + Write(Type programType, string path, List~Node~ nodes) void
    }

    class TextFileParser

    TextFileParser ..|> IProgramIO
    TextFileParser ..> Node
    IProgramIO ..> Node
```
