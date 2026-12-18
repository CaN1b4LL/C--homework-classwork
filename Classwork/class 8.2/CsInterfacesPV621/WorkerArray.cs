using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CsInterfacesPV621
{
    internal class WorkerArray:IEnumerable
    {

        private IWork[] _workers = new IWork[0];
        public int Length=>_workers.Length;
        public IWork this[int pos]
        {
            get=>_workers[pos];
            set=>_workers[pos] = value;
        }
        public void AddWorker(IWork worker)
        {
            Array.Resize(ref _workers, _workers.Length+1);
            _workers[^1] = worker;
        }
        public void StartWorking()
        {
            foreach (IWork worker in _workers)
            {
                worker.Work();
            }
        }
        public void SortByAge()
        {
            _workers.Sort();
        }
        public IEnumerator GetEnumerator()
        {
            return _workers.GetEnumerator();
        }
    }
}
