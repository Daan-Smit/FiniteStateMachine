using Fsm.Model.States;
using Fsm.Model.Transitions;

namespace Fsm.Model;

public interface IFsmVisitor
{
    void Visit(SimpleState s);
    void Visit(InitialState s);
    void Visit(FinalState s);
    void Visit(CompoundState s);
    void Visit(Transition t);
}
