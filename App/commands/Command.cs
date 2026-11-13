using System.Runtime;
using App.game;

namespace App.commands;

public abstract class Command
{
    public abstract void Execute(GameState gameState, Type programType);
    public abstract override string ToString();
    
}