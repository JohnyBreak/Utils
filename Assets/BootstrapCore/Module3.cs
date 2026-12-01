using System.Collections;
using Bootstrap;
using UnityEngine;
using Zenject;

namespace Summer
{
    [SummerSettings(typeof(SecondStage), 3)]
    public class Module3 : MonoBehaviour, IExecutableModule
    {
        [Inject] private Module1 _module1;

        public Promise PreExecute()
        {
            return Promise.Success();
        }

        public Promise Execute()
        {
            Debug.Log("3");
            
            var promise = new Promise();
            StartCoroutine(Delay(promise));
            //return Promise.Success();
            return promise;
        }

        public Promise PostExecute()
        {
            return Promise.Success();
        }

        private IEnumerator Delay(Promise promise)
        {
            yield return new WaitForSeconds(5);
            
            Debug.Log("3 complete");
            promise.Complete(SummerStatus.Success);
        }
    }
}