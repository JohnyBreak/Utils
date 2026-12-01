
namespace Bootstrap
{
    public interface IExecutableModule
    {
        Promise PreExecute(); //TODO: вынести в отдельный, и сделать void
        Promise Execute();
        Promise PostExecute(); //TODO: вынести в отдельный, и сделать void
    }
}