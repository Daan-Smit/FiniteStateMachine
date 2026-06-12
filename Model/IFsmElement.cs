namespace Fsm.Model;

public interface IFsmElement
{
    void Accept(IFsmVisitor visitor);
}
