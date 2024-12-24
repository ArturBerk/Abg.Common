using Unity.Jobs;
using UnityEngine;

namespace Abg
{
    public static class JobHelper
    {
        public static Awaitable.Awaiter GetAwaiter(this JobHandle jobHandle)
        {
            return Await(jobHandle).GetAwaiter();
        }

        public static async Awaitable Await(this JobHandle jobHandle)
        {
            while (!jobHandle.IsCompleted)
            {
                await Awaitable.NextFrameAsync();
            }
            jobHandle.Complete();
        }
    }
}