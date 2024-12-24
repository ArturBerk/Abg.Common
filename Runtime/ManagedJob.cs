using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;

namespace Abg
{
    public interface IManagedJob
    {
        void Execute();
    }

    public class ActionJob : IManagedJob
    {
        private readonly Action action;

        public ActionJob(Action action)
        {
            this.action = action;
        }

        public void Execute()
        {
            action();
        }
    }

    public class FuncJob<T> : IManagedJob
    {
        private readonly Func<T> action;
        public T Result;
        public Exception Exception;

        public FuncJob(Func<T> action)
        {
            this.action = action;
        }

        public void Execute()
        {
            try
            {
                Result = action();
            }
            catch (Exception e)
            {
                Exception = e;
            }
        }
    }
    
    public static class ManagedJob {
        
        public static async ValueTask<T> Schedule<T>(this Func<T> action)
        {
            var job = new FuncJob<T>(action);
            await Schedule(job).Await();
            if (job.Exception != null)
                throw job.Exception;
            return job.Result;
        }
        
        public static JobHandle Schedule(this Action action, JobHandle dependsOn = default)
        {
            return Schedule(new ActionJob(action), dependsOn);
        }
        
        /// <inheritdoc cref="IJobExtensions.Schedule{T}(T, JobHandle)"/>
        public static JobHandle Schedule<T>(this T job, JobHandle dependsOn = default)
            where T : class, IManagedJob
        {
            return new JobWithHandle(GCHandle.Alloc(job, GCHandleType.Pinned)).Schedule(dependsOn);
        }

        private readonly struct JobWithHandle : IJob
        {
            private readonly GCHandle handle;

            public JobWithHandle(GCHandle handle) => this.handle = handle;

            public void Execute()
            {
                object target = handle.Target;
                Debug.Assert(target is IManagedJob);
                IManagedJob job = (IManagedJob)target;
                handle.Free();
                job.Execute();
            }
        }
    
    }
}