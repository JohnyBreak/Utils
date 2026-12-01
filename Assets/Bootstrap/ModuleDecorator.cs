using System;

namespace Bootstrap
{
    public class ModuleDecorator : IExecutableModule, IInitialized
    {
        private readonly IExecutableModule _original;
        private Promise _preExecutedPromise;
        private Promise _executedPromise;
        private Promise _postExecutedPromise;
        
        public ModuleDecorator(IExecutableModule original)
        {
            _original = original;
        }

        public Promise PreExecute()
        {
            _preExecutedPromise = _original.PreExecute();
            return _preExecutedPromise;
        }

        public Promise Execute()
        {
            _executedPromise = _original.Execute();
            return _executedPromise;
        }

        public Promise PostExecute()
        {
            _postExecutedPromise = _original.PostExecute();
            return _postExecutedPromise;
        }

        public bool IsPreExecuted()
        {
            return _preExecutedPromise.GetStatus() == SummerStatus.Success;
        }

        public bool IsExecuted()
        {
            return _executedPromise.GetStatus() == SummerStatus.Success;
        }

        public bool IsPostExecuted()
        {
            return _postExecutedPromise.GetStatus() == SummerStatus.Success;
        }
        
        public Type GetOriginalType()// TODO в декоратор перенести дефинишн
        {
            return _original.GetType();
        }
    }
}